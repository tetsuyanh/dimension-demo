using UnityEngine;

/// <summary>
/// 再生時にデモステージを自動生成する。シーン編集不要で、どのシーンを再生してもデモが立ち上がる。
/// 配置: Z+がステージ進行方向。道はX幅6。木(近景)は道の左(-X)、建物(中景)はさらに左。
/// 2Dモードでは+X側から見るため、プレイヤー → 木 → 建物 の順に奥のレイヤーになる。
/// </summary>
public static class DemoBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Build()
    {
        // 既存シーンのカメラは使わないので無効化(AudioListenerの重複も防ぐ)
        foreach (var c in Object.FindObjectsByType<Camera>())
            c.gameObject.SetActive(false);

        Shader lit = Shader.Find("Universal Render Pipeline/Lit");

        GameObject Cube(string name, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = scale;
            var mat = new Material(lit);
            mat.SetColor("_BaseColor", color);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        // 地面と道(Z 0〜60、道幅はX -3〜3)
        Cube("Ground", new Vector3(0f, -0.3f, 28f), new Vector3(60f, 0.2f, 70f), new Color(0.30f, 0.38f, 0.28f));
        Cube("Road", new Vector3(0f, -0.1f, 28f), new Vector3(6f, 0.2f, 64f), new Color(0.65f, 0.65f, 0.62f));

        // プレイヤー(青)
        var player = Cube("Player", new Vector3(0f, 0.5f, 0f), Vector3.one, new Color(0.2f, 0.45f, 1f));

        // ステージ上のオブジェクト: 敵(赤)とアイテム(黄)
        Cube("Enemy", new Vector3(1.5f, 0.5f, 10f), Vector3.one, new Color(0.9f, 0.2f, 0.2f));
        Cube("Item", new Vector3(-1.2f, 0.5f, 18f), new Vector3(0.7f, 0.7f, 0.7f), new Color(1f, 0.85f, 0.1f));

        // 近景: 木5本(緑) — 道の左側(-X)。2Dではプレイヤーのすぐ奥のレイヤー
        float[] treeZ = { 4f, 14f, 24f, 34f, 44f };
        foreach (float z in treeZ)
            Cube($"Tree_z{z}", new Vector3(-4.5f, 1.5f, z), new Vector3(0.9f, 3f, 0.9f), new Color(0.15f, 0.55f, 0.2f));

        // 中景: 建物・壁(紫がかったグレー) — 木よりさらに左。2Dでは一番奥のレイヤー
        Cube("Building_A", new Vector3(-10f, 3f, 8f), new Vector3(4f, 6f, 6f), new Color(0.45f, 0.42f, 0.55f));
        Cube("Building_B", new Vector3(-12f, 4.5f, 22f), new Vector3(5f, 9f, 5f), new Color(0.50f, 0.45f, 0.58f));
        Cube("Wall", new Vector3(-11f, 2f, 36f), new Vector3(2f, 4f, 14f), new Color(0.42f, 0.40f, 0.50f));
        Cube("Building_C", new Vector3(-13f, 3.5f, 50f), new Vector3(6f, 7f, 7f), new Color(0.47f, 0.43f, 0.52f));

        // カメラ
        var camGo = new GameObject("DemoCamera");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        camGo.AddComponent<AudioListener>();
        var dimension = camGo.AddComponent<DimensionCameraController>();
        dimension.player = player.transform;

        player.AddComponent<PlayerController>().dimension = dimension;

        // ライトが無ければ作る(SampleSceneには既にDirectional Lightがある想定)
        if (Object.FindObjectsByType<Light>().Length == 0)
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }
    }
}
