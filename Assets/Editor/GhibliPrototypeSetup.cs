using GhibliRPG.Player;
using UnityEditor;
using UnityEngine;

namespace GhibliRPG.EditorTools
{
    /// <summary>
    /// One-click menu tool to create a playable third-person starter scene.
    /// </summary>
    public static class GhibliPrototypeSetup
    {
        [MenuItem("GhibliRPG/Setup Starter Scene")]
        public static void SetupStarterScene()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            // 1. Ground
            GameObject ground = GameObject.Find("Ground");
            if (ground == null)
            {
                ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = "Ground";
                ground.transform.position = Vector3.zero;
                ground.transform.localScale = new Vector3(6f, 1f, 6f);

                if (urpLit != null)
                {
                    Material grassMat = new Material(urpLit) { color = new Color(0.42f, 0.68f, 0.38f) };
                    ground.GetComponent<Renderer>().sharedMaterial = grassMat;
                }
            }

            // 2. Test obstacles
            if (GameObject.Find("TestObstacles") == null)
            {
                GameObject parent = new GameObject("TestObstacles");
                Vector3[] positions =
                {
                    new Vector3(4f, 0.5f, 4f),
                    new Vector3(-5f, 1f, 6f),
                    new Vector3(0f, 1.5f, 10f)
                };
                Vector3[] scales =
                {
                    new Vector3(2f, 1f, 2f),
                    new Vector3(3f, 2f, 3f),
                    new Vector3(4f, 3f, 2f)
                };

                for (int i = 0; i < positions.Length; i++)
                {
                    GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    box.name = $"Platform_{i + 1}";
                    box.transform.SetParent(parent.transform);
                    box.transform.position = positions[i];
                    box.transform.localScale = scales[i];
                }
            }

            // 3. Player
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                player = new GameObject("Player");
                player.transform.position = new Vector3(0f, 1f, 0f);

                CharacterController cc = player.AddComponent<CharacterController>();
                cc.height = 1.8f;
                cc.radius = 0.35f;
                cc.center = new Vector3(0f, 0.9f, 0f);

                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                visual.name = "PlaceholderVisual";
                Object.DestroyImmediate(visual.GetComponent<Collider>());
                visual.transform.SetParent(player.transform);
                visual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
                visual.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);

                GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                visor.name = "FacingIndicator";
                Object.DestroyImmediate(visor.GetComponent<Collider>());
                visor.transform.SetParent(visual.transform);
                visor.transform.localPosition = new Vector3(0f, 0.45f, 0.4f);
                visor.transform.localScale = new Vector3(0.5f, 0.2f, 0.3f);

                player.AddComponent<ThirdPersonController>();
            }

            // 4. Camera
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                ThirdPersonCamera camScript = mainCam.GetComponent<ThirdPersonCamera>();
                if (camScript == null)
                {
                    camScript = mainCam.gameObject.AddComponent<ThirdPersonCamera>();
                }
                SerializedObject so = new SerializedObject(camScript);
                so.FindProperty("target").objectReferenceValue = player.transform;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(camScript);
            }

            Selection.activeGameObject = player;
            Debug.Log("[GhibliRPG] Starter scene setup complete! Press Play to test (WASD + Shift + Space + Mouse).");
        }
    }
}
