using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace FastMesh_Example
{
    [ExecuteInEditMode]
    public class SceneViewText : MonoBehaviour
    {
#if UNITY_EDITOR
        [Header("Toggle display of the button in Scene View")]
        public bool isShow = true;

        // Text and colors
        private string text2 = "These 3D models, all created with \"Fast Mesh - 3D Asset Creation Tool\" (click)";
        private Color backgroundColor = Color.white;
        private Color textColor = Color.black;

        private void OnEnable()
        {
            // Subscribe to the SceneView GUI callback
            SceneView.duringSceneGui += OnSceneGUI;
        }

        private void OnDisable()
        {
            // Unsubscribe when disabled or destroyed
            SceneView.duringSceneGui -= OnSceneGUI;
        }

        private void OnSceneGUI(SceneView sceneView)
        {
            if (!isShow) return;

            Handles.BeginGUI();

            // Configure label style
            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 20,
                wordWrap = true,
                normal = { textColor = textColor }
            };

            // Button rect
            float width  = 420f;
            float height = 50f;
            float x = (sceneView.position.width - width) * 0.5f;
            float y = 10f;

            // Draw background box
            GUI.color = backgroundColor;
            GUI.DrawTexture(new Rect(x - 10, y - 10, width + 20, height + 20), Texture2D.whiteTexture);

            // Draw button
            GUI.color = Color.white;
            if (GUI.Button(new Rect(x, y, width, height), text2, style))
            {
                Application.OpenURL("https://assetstore.unity.com/packages/slug/288711");
            }

            Handles.EndGUI();
        }
#endif
    }
}
