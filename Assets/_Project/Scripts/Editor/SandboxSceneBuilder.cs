using Game.Core.Damage;
using Game.GameFlow;
using Game.Player;
using Game.Sandbox;
using Game.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Editor
{
    /// <summary>
    /// Builds the grey-box test scene through the Editor API. The layout lives in code, so it is reproducible
    /// and reviewable in a diff, and Unity writes the scene file itself with valid script and asset references.
    /// </summary>
    public static class SandboxSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";
        private const string PlayerConfigPath = "Assets/_Project/Data/PlayerConfig.asset";
        private const string DashConfigPath = "Assets/_Project/Data/DashConfig.asset";
        private const string ControlsPath = "Assets/_Project/Input/GameControls.inputactions";
        private const string PlaceholderArtFolder = "Assets/_Project/Art/Placeholder";
        private const string DamageVolumeMaterialPath = PlaceholderArtFolder + "/DamageVolume.mat";
        private const string LitShaderName = "Universal Render Pipeline/Lit";

        private const float ArenaHalfSize = 25f;
        private const float WallHeight = 4f;
        private const float WallThickness = 1f;

        [MenuItem("Tools/Game/Create Sandbox Scene")]
        public static void CreateSandboxScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            bool sceneExists = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null;
            if (sceneExists && !EditorUtility.DisplayDialog(
                    "Create Sandbox Scene", ScenePath + " already exists. Overwrite it?", "Overwrite", "Cancel"))
            {
                return;
            }

            if (!AssetDatabase.AssetPathExists(ControlsPath))
            {
                Debug.LogError("Sandbox scene not created: input actions not found at " + ControlsPath);
                return;
            }

            // DefaultGameObjects gives a camera and a directional light already set up for URP.
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Assets are loaded only after NewScene, because opening a scene in Single mode unloads
            // assets nothing references, which would leave these references destroyed.
            // Controls are loaded as a plain Object so this assembly does not need a reference to the Input System.
            Object controls = AssetDatabase.LoadAssetAtPath<Object>(ControlsPath);
            var playerConfig = LoadOrCreateConfig<PlayerConfig>(PlayerConfigPath);
            var dashConfig = LoadOrCreateConfig<DashConfig>(DashConfigPath);
            Material damageVolumeMaterial = LoadOrCreateMaterial(DamageVolumeMaterialPath, Color.red);

            BuildArena();
            var match = new GameObject("MatchContext").AddComponent<MatchContext>();
            GameObject player = BuildPlayer(FindCamera(scene), playerConfig, dashConfig, controls, match);
            BuildHud(player.GetComponent<PlayerDash>(), player.GetComponent<Health>());
            BuildDamageVolume(damageVolumeMaterial);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildScenes(ScenePath);
            Debug.Log("Sandbox scene created at " + ScenePath);
        }

        // An existing config is kept, so values tuned in Play Mode are never overwritten.
        private static T LoadOrCreateConfig<T>(string path) where T : ScriptableObject
        {
            var config = AssetDatabase.LoadAssetAtPath<T>(path);
            if (config != null) return config;

            config = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(config, path);
            AssetDatabase.SaveAssets();
            return config;
        }

        // A material only survives in the scene if it is saved as an asset; an in-memory one would be lost on save.
        private static Material LoadOrCreateMaterial(string path, Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            if (!AssetDatabase.IsValidFolder(PlaceholderArtFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/Art", "Placeholder");
            }
            material = new Material(Shader.Find(LitShaderName)) { color = color };
            AssetDatabase.CreateAsset(material, path);
            AssetDatabase.SaveAssets();
            return material;
        }

        private static void BuildArena()
        {
            Transform arena = new GameObject("Arena").transform;

            // A Unity plane is 10 x 10 units at scale 1.
            CreateBlock(PrimitiveType.Plane, "Floor", arena,
                Vector3.zero, Vector3.zero, new Vector3(ArenaHalfSize * 2f / 10f, 1f, ArenaHalfSize * 2f / 10f));

            float wallY = WallHeight / 2f;
            float wallLength = ArenaHalfSize * 2f;
            CreateBlock(PrimitiveType.Cube, "Wall_North", arena,
                new Vector3(0f, wallY, ArenaHalfSize), Vector3.zero, new Vector3(wallLength, WallHeight, WallThickness));
            CreateBlock(PrimitiveType.Cube, "Wall_South", arena,
                new Vector3(0f, wallY, -ArenaHalfSize), Vector3.zero, new Vector3(wallLength, WallHeight, WallThickness));
            CreateBlock(PrimitiveType.Cube, "Wall_East", arena,
                new Vector3(ArenaHalfSize, wallY, 0f), Vector3.zero, new Vector3(WallThickness, WallHeight, wallLength));
            CreateBlock(PrimitiveType.Cube, "Wall_West", arena,
                new Vector3(-ArenaHalfSize, wallY, 0f), Vector3.zero, new Vector3(WallThickness, WallHeight, wallLength));

            // A raised platform reached by a 15° ramp: walking off its edge tests gravity.
            CreateBlock(PrimitiveType.Cube, "Platform", arena,
                new Vector3(10f, 0.75f, 10f), Vector3.zero, new Vector3(6f, 1.5f, 6f));
            CreateBlock(PrimitiveType.Cube, "Ramp", arena,
                new Vector3(10f, 0.7f, 4.6f), new Vector3(-15f, 0f, 0f), new Vector3(3f, 0.2f, 6f));
        }

        private static GameObject BuildPlayer(
            Camera camera, PlayerConfig config, DashConfig dashConfig, Object controls, MatchContext match)
        {
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.05f, 0f);

            var controller = player.AddComponent<CharacterController>();
            controller.center = new Vector3(0f, 1f, 0f);
            controller.radius = 0.4f;
            controller.height = 2f;

            player.AddComponent<Health>();
            player.AddComponent<PlayerStateMachine>();
            var input = player.AddComponent<PlayerInputReader>();
            var motor = player.AddComponent<PlayerMotor>();
            var look = player.AddComponent<PlayerLook>();
            var dash = player.AddComponent<PlayerDash>();
            var health = player.AddComponent<PlayerHealth>();

            // The CharacterController is the player's only collider; a second one would collide with it.
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(player.transform, false);
            body.transform.localPosition = new Vector3(0f, 1f, 0f);
            Object.DestroyImmediate(body.GetComponent<Collider>());

            Transform head = new GameObject("Head").transform;
            head.SetParent(player.transform, false);
            head.localPosition = new Vector3(0f, 1.7f, 0f);

            camera.transform.SetParent(head, false);
            camera.transform.localPosition = Vector3.zero;
            camera.transform.localRotation = Quaternion.identity;
            // Close enough that the future first-person weapon is never clipped.
            camera.nearClipPlane = 0.05f;

            SetReference(input, "actions", controls);
            SetReference(motor, "config", config);
            SetReference(look, "config", config);
            SetReference(look, "head", head);
            SetReference(dash, "config", dashConfig);
            SetReference(health, "config", config);
            SetReference(health, "match", match);
            return player;
        }

        private static void BuildHud(PlayerDash dash, Health health)
        {
            Sprite barSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

            var hud = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler));
            hud.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = hud.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var chargesView = CreateHudElement<DashChargesView>("DashCharges", hud.transform, 80f);
            SetReference(chargesView, "dash", dash);
            SetReference(chargesView, "barSprite", barSprite);

            var healthView = CreateHudElement<HealthBarView>("HealthBar", hud.transform, 110f);
            SetReference(healthView, "health", health);
            SetReference(healthView, "barSprite", barSprite);
        }

        // Anchored to the bottom center of the screen, offsetY pixels up (at the 1080p reference resolution).
        private static T CreateHudElement<T>(string name, Transform hud, float offsetY) where T : Component
        {
            var element = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)element.transform;
            rect.SetParent(hud, false);
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, offsetY);
            return element.AddComponent<T>();
        }

        private static void BuildDamageVolume(Material material)
        {
            GameObject volume = GameObject.CreatePrimitive(PrimitiveType.Cube);
            volume.name = "DamageVolume";
            volume.transform.SetPositionAndRotation(new Vector3(-8f, 1f, 0f), Quaternion.identity);
            volume.transform.localScale = new Vector3(4f, 2f, 4f);
            volume.GetComponent<Collider>().isTrigger = true;
            volume.GetComponent<Renderer>().sharedMaterial = material;
            volume.AddComponent<DamageVolume>();
        }

        private static void CreateBlock(
            PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 euler, Vector3 scale)
        {
            GameObject block = GameObject.CreatePrimitive(type);
            block.name = name;
            block.transform.SetParent(parent, false);
            block.transform.SetPositionAndRotation(position, Quaternion.Euler(euler));
            block.transform.localScale = scale;
        }

        private static Camera FindCamera(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.TryGetComponent(out Camera camera)) return camera;
            }
            return new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" }
                .GetComponent<Camera>();
        }

        // Private [SerializeField] fields can only be set from outside through SerializedObject,
        // which is also what the Inspector uses.
        private static void SetReference(Object target, string fieldName, Object value)
        {
            var serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(fieldName);
            if (property == null)
            {
                Debug.LogError($"Field '{fieldName}' not found on {target.GetType().Name}. Was it renamed?");
                return;
            }
            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddToBuildScenes(string path)
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            foreach (EditorBuildSettingsScene existing in scenes)
            {
                if (existing.path == path) return;
            }
            var updated = new EditorBuildSettingsScene[scenes.Length + 1];
            scenes.CopyTo(updated, 0);
            updated[scenes.Length] = new EditorBuildSettingsScene(path, true);
            EditorBuildSettings.scenes = updated;
        }
    }
}
