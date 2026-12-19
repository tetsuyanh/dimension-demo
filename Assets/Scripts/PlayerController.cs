using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// プレイヤー操作。3Dモードでは左右(X)+前後(Z)、2Dモードでは左右入力がZ(進行方向)に対応。
/// Spaceでジャンプ(簡易重力)。
/// </summary>
public class PlayerController : MonoBehaviour
{
    public DimensionCameraController dimension;
    public float moveSpeed = 5f;
    public float jumpSpeed = 8f;
    public float gravity = 20f;
    public Vector2 xRange = new Vector2(-2.5f, 2.5f); // 道の幅
    public Vector2 zRange = new Vector2(0f, 56f);     // ステージの長さ
    public float groundY = 0.5f;

    float velocityY;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float h = Axis(kb.dKey, kb.rightArrowKey) - Axis(kb.aKey, kb.leftArrowKey);
        float v = Axis(kb.wKey, kb.upArrowKey) - Axis(kb.sKey, kb.downArrowKey);

        Vector3 pos = transform.position;

        if (dimension != null && dimension.Is2D)
        {
            // 横スクロール: 画面右(+Z)が進行方向
            pos.z += h * moveSpeed * Time.deltaTime;
        }
        else
        {
            pos.x += h * moveSpeed * Time.deltaTime;
            pos.z += v * moveSpeed * Time.deltaTime;
        }

        bool grounded = pos.y <= groundY + 0.001f && velocityY <= 0f;
        if (grounded && kb.spaceKey.wasPressedThisFrame)
            velocityY = jumpSpeed;

        velocityY -= gravity * Time.deltaTime;
        pos.y += velocityY * Time.deltaTime;
        if (pos.y <= groundY)
        {
            pos.y = groundY;
            velocityY = 0f;
        }

        pos.x = Mathf.Clamp(pos.x, xRange.x, xRange.y);
        pos.z = Mathf.Clamp(pos.z, zRange.x, zRange.y);
        transform.position = pos;
    }

    static float Axis(KeyControl a, KeyControl b) => (a.isPressed || b.isPressed) ? 1f : 0f;
}
