using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ShamlyFC.Gameplay;

namespace ShamlyFC.EditorTools
{
    public static class StarterSceneGenerator
    {
        [MenuItem("Tools/SHAMLY FC/Generate Starter Scene")]
        public static void Generate()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.56f);

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Pitch";
            ground.transform.localScale = new Vector3(8f, 1f, 12f);
            ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f, 0.34f, 0.17f));

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Career Player";
            player.transform.position = new Vector3(0f, 1f, 0f);
            player.GetComponent<Collider>().enabled = false;
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = 0.38f;
            character.center = new Vector3(0f, 0f, 0f);
            player.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.1f, 0.28f, 0.85f));

            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Football";
            ball.transform.position = new Vector3(0f, 0.25f, 1.2f);
            ball.transform.localScale = Vector3.one * 0.42f;
            ball.GetComponent<Renderer>().sharedMaterial = MakeMaterial(Color.white);
            Rigidbody rb = ball.AddComponent<Rigidbody>();
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            ball.AddComponent<BallController>();

            GameObject cameraObject = new GameObject("Career Camera");
            Camera cam = cameraObject.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.fieldOfView = 62f;
            cameraObject.AddComponent<AudioListener>();
            FollowCamera follow = cameraObject.AddComponent<FollowCamera>();
            follow.target = player.transform;
            cameraObject.transform.position = new Vector3(0f, 5.2f, -7.5f);

            GameObject sun = new GameObject("Sun");
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            Canvas canvas = CreateCanvas();
            VirtualJoystick joystick = CreateJoystick(canvas.transform);
            VirtualActionButton shoot = CreateButton(canvas.transform, "SHOOT", "Shoot", new Vector2(0.84f, 0.18f), new Color(0.8f, 0.18f, 0.12f));
            VirtualActionButton pass = CreateButton(canvas.transform, "PASS", "Pass", new Vector2(0.72f, 0.12f), new Color(0.12f, 0.38f, 0.8f));
            VirtualActionButton sprint = CreateButton(canvas.transform, "SPRINT", "Sprint", new Vector2(0.88f, 0.36f), new Color(0.18f, 0.58f, 0.25f));

            FootballerController controller = player.AddComponent<FootballerController>();
            controller.joystick = joystick;
            controller.shootButton = shoot;
            controller.passButton = pass;
            controller.sprintButton = sprint;
            controller.ball = ball.transform;
            controller.cameraTransform = cameraObject.transform;

            string path = "Assets/Scenes";
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets", "Scenes");
            EditorSceneManager.SaveScene(scene, path + "/CareerPrototype.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path + "/CareerPrototype.unity", true) };
            AssetDatabase.SaveAssets();
            Debug.Log("SHAMLY FC starter scene generated. Open Assets/Scenes/CareerPrototype.unity and press Play.");
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private static Canvas CreateCanvas()
        {
            GameObject go = new GameObject("Touch HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            return canvas;
        }

        private static VirtualJoystick CreateJoystick(Transform parent)
        {
            GameObject baseObject = new GameObject("Move Joystick", typeof(RectTransform), typeof(Image), typeof(VirtualJoystick));
            baseObject.transform.SetParent(parent, false);
            RectTransform rect = baseObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.15f, 0.18f);
            rect.sizeDelta = new Vector2(190, 190);
            Image image = baseObject.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.22f);
            GameObject knob = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            knob.transform.SetParent(baseObject.transform, false);
            RectTransform knobRect = knob.GetComponent<RectTransform>();
            knobRect.sizeDelta = new Vector2(76, 76);
            knob.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.7f);
            VirtualJoystick joystick = baseObject.GetComponent<VirtualJoystick>();
            joystick.handle = knobRect;
            return joystick;
        }

        private static VirtualActionButton CreateButton(Transform parent, string label, string action, Vector2 anchor, Color color)
        {
            GameObject go = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(VirtualActionButton));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(142, 142);
            Image image = go.GetComponent<Image>();
            image.color = new Color(color.r, color.g, color.b, 0.78f);
            VirtualActionButton button = go.GetComponent<VirtualActionButton>();
            button.action = action;
            GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(go.transform, false);
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 24;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            return button;
        }
    }
}
