using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Tabキーで3D(透視投影・背後見下ろし)と2D(並行投影・横スクロール)を切り替えるカメラ。
/// 遷移中はフォーカス点を注視したままカメラが90度回り込み、
/// FOVを狭めながら距離を伸ばす(ドリーズーム)ことで、極限で並行投影に自然に接続する。
/// </summary>
[RequireComponent(typeof(Camera))]
public class DimensionCameraController : MonoBehaviour
{
    public Transform player;

    [Header("3D (透視投影)")]
    public float fov3D = 60f;
    public float distance3D = 7f;   // プレイヤー後方(-Z)距離
    public float height3D = 4f;     // プレイヤーからの高さ
    public Vector3 focusOffset3D = new Vector3(0f, 0.5f, 2.5f); // 注視点はプレイヤーの少し先

    [Header("2D (並行投影)")]
    public float orthoSize = 4.5f;
    public float cameraX2D = 25f;                 // +X側からYZ平面を見る
    public Vector2 playerViewport2D = new Vector2(0.22f, 0.3f); // プレイヤーの画面内位置(左下)
    public float groundFocusY = 0.5f;             // ジャンプで画面が揺れないよう地面基準で追従

    [Header("遷移")]
    public float duration = 1.4f;
    public float minFov = 2f;       // この画角まで絞ってから並行投影へスイッチ

    Camera cam;
    float t;        // 0 = 3D, 1 = 2D
    bool to2D;

    public bool Is2D => to2D;
    public bool IsTransitioning => to2D ? t < 1f : t > 0f;

    void Awake()
    {
        cam = GetComponent<Camera>();
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;   // 遷移終端は距離~260まで引くため大きめに
        cam.fieldOfView = fov3D;
    }

    void LateUpdate()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.tabKey.wasPressedThisFrame)
            to2D = !to2D;

        t = Mathf.Clamp01(t + (to2D ? 1f : -1f) * Time.deltaTime / duration);
        float s = Mathf.SmoothStep(0f, 1f, t);

        Vector3 p = player.position;

        // 3Dの注視点と、2Dでプレイヤーが画面左下に来るような画面中心点
        Vector3 focus3 = p + focusOffset3D;
        float halfW = orthoSize * cam.aspect;
        Vector3 focus2 = new Vector3(
            p.x,
            groundFocusY + orthoSize * (0.5f - playerViewport2D.y) * 2f,
            p.z + halfW * (0.5f - playerViewport2D.x) * 2f);

        if (t >= 1f)
        {
            // 完全な2D: 並行投影に切り替え
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            transform.position = new Vector3(cameraX2D, focus2.y, focus2.z);
            transform.rotation = Quaternion.LookRotation(Vector3.left, Vector3.up);
            return;
        }

        cam.orthographic = false;

        // 3D時のカメラ位置と、そこから見た注視点方向
        Vector3 camPos3 = p + new Vector3(0f, height3D, -distance3D);
        Vector3 toCam3 = camPos3 - focus3;
        float dist3 = toCam3.magnitude;
        Vector3 dir3 = toCam3 / dist3;
        Vector3 dir2 = Vector3.right; // 2DはX+側から

        // ドリーズーム: 注視点での見かけの高さ(半分)を保ちながらFOVを絞り距離を伸ばす
        float halfH3 = dist3 * Mathf.Tan(fov3D * 0.5f * Mathf.Deg2Rad);
        float fov = Mathf.Lerp(fov3D, minFov, s);
        float halfH = Mathf.Lerp(halfH3, orthoSize, s);
        float dist = halfH / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);

        Vector3 focus = Vector3.Lerp(focus3, focus2, s);
        Vector3 dir = Vector3.Slerp(dir3, dir2, s);

        cam.fieldOfView = fov;
        transform.position = focus + dir * dist;
        transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);
    }

    void OnGUI()
    {
        string mode = IsTransitioning ? "遷移中..." : (to2D ? "2D (並行投影)" : "3D (透視投影)");
        GUI.Label(new Rect(10, 10, 500, 60),
            $"モード: {mode}\nTab: 2D/3D切替  WASD/矢印: 移動  Space: ジャンプ");
    }
}
