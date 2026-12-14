#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using MetroPulse;
using System.IO;

public static class MetroPulseSceneBuilder
{
    [MenuItem("Tools/Metro Pulse/Create Starter Scene")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject manager = new GameObject("Game Manager");
        GameManager gameManager = manager.AddComponent<GameManager>();
        manager.AddComponent<GameHUD>();

        GameObject runner = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        runner.name = "Kai - Prototype Runner";
        runner.transform.position = new Vector3(0f, 1.05f, 2f);
        runner.GetComponent<Renderer>().material.color = new Color(0.05f, 0.8f, 0.95f);
        Object.DestroyImmediate(runner.GetComponent<CapsuleCollider>());
        CharacterController cc = runner.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.42f;
        cc.center = new Vector3(0f, 1f, 0f);
        runner.AddComponent<RunnerController>();
        gameManager.SetPlayer(runner.transform);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 65f;
        cameraObject.AddComponent<AudioListener>();
        FollowCamera follow = cameraObject.AddComponent<FollowCamera>();
        follow.SetTarget(runner.transform);
        cameraObject.transform.position = new Vector3(0f, 6f, -7f);

        GameObject lightObject = new GameObject("Sun Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        RenderSettings.ambientLight = new Color(0.42f, 0.48f, 0.58f);
        Camera.main.backgroundColor = new Color(0.035f, 0.12f, 0.2f);

        GameObject spawnerObject = new GameObject("Procedural Track");
        TrackSpawner spawner = spawnerObject.AddComponent<TrackSpawner>();
        spawner.Initialize(runner.transform);

        string folder = "Assets/MetroPulse/Scenes";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/MetroPulse", "Scenes");

        string path = folder + "/MetroPulse_Prototype.unity";
        EditorSceneManager.SaveScene(scene, path);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Metro Pulse", "Starter scene created at " + path, "OK");
    }
}
#endif
