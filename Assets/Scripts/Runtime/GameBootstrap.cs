using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SimpleGame
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindAnyObjectByType<MobileWalker>() != null)
            {
                return;
            }

            new GameObject("Game Bootstrap").AddComponent<GameBootstrap>().Build();
        }

        private void Build()
        {
            CreateTerrain();
            var player = CreatePlayer();
            var cameraTransform = CreateCamera(player.transform);
            var controls = CreateMobileControls();

            var walker = player.GetComponent<MobileWalker>();
            walker.Configure(controls.joystick, controls.jumpButton, cameraTransform);
        }

        private static void CreateTerrain()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Walkable Terrain";
            ground.transform.localScale = new Vector3(8f, 1f, 8f);
            ground.GetComponent<Renderer>().material = new Material(Shader.Find("Unlit/Color")) { color = new Color(0.29f, 0.46f, 0.31f) };

            for (var i = 0; i < 18; i++)
            {
                var rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rock.name = "Terrain Block";
                rock.transform.position = new Vector3(Mathf.Sin(i * 2.1f) * 18f, 0.35f, Mathf.Cos(i * 1.7f) * 18f);
                rock.transform.localScale = new Vector3(2.5f, 0.7f, 2.5f);
                rock.GetComponent<Renderer>().material = new Material(Shader.Find("Unlit/Color")) { color = new Color(0.43f, 0.42f, 0.37f) };
            }

            var light = new GameObject("Sun").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }

        private static GameObject CreatePlayer()
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1.2f, 0f);
            player.GetComponent<Renderer>().material = new Material(Shader.Find("Unlit/Color")) { color = new Color(0.16f, 0.38f, 0.74f) };
            var primitiveCollider = player.GetComponent<Collider>();
            primitiveCollider.enabled = false;
            Destroy(primitiveCollider);
            player.AddComponent<CharacterController>();
            player.AddComponent<MobileWalker>();
            return player;
        }

        private static Transform CreateCamera(Transform target)
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                mainCamera = new GameObject("Main Camera").AddComponent<Camera>();
                mainCamera.tag = "MainCamera";
                mainCamera.gameObject.AddComponent<AudioListener>();
            }

            var orbit = mainCamera.gameObject.AddComponent<TouchOrbitCamera>();
            orbit.Configure(target);
            return mainCamera.transform;
        }

        private static (MobileJoystick joystick, TouchButton jumpButton) CreateMobileControls()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<StandaloneInputModule>();
            }

            var canvas = new GameObject("Mobile Controls", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvasComponent = canvas.GetComponent<Canvas>();
            canvasComponent.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(2400f, 1080f);

            var joystick = CreateJoystick(canvas.transform);
            var jumpButton = CreateJumpButton(canvas.transform);
            return (joystick, jumpButton);
        }

        private static MobileJoystick CreateJoystick(Transform parent)
        {
            var root = CreateImage("Joystick", parent, new Color(1f, 1f, 1f, 0.18f));
            var rect = (RectTransform)root.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0f);
            rect.anchoredPosition = new Vector2(180f, 170f);
            rect.sizeDelta = new Vector2(170f, 170f);

            var knob = CreateImage("Knob", root.transform, new Color(1f, 1f, 1f, 0.42f));
            var knobRect = (RectTransform)knob.transform;
            knobRect.anchorMin = knobRect.anchorMax = new Vector2(0.5f, 0.5f);
            knobRect.sizeDelta = new Vector2(76f, 76f);
            knobRect.anchoredPosition = Vector2.zero;

            var joystick = root.AddComponent<MobileJoystick>();
            joystick.Configure(knobRect);
            return joystick;
        }

        private static TouchButton CreateJumpButton(Transform parent)
        {
            var button = CreateImage("Jump Button", parent, new Color(0.95f, 0.95f, 1f, 0.28f));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
            rect.anchoredPosition = new Vector2(-180f, 170f);
            rect.sizeDelta = new Vector2(150f, 150f);
            button.AddComponent<TouchButton>();

            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(button.transform, false);
            var label = labelObject.GetComponent<Text>();
            label.text = "JUMP";
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 28;
            ((RectTransform)labelObject.transform).anchorMin = Vector2.zero;
            ((RectTransform)labelObject.transform).anchorMax = Vector2.one;
            ((RectTransform)labelObject.transform).sizeDelta = Vector2.zero;
            return button.GetComponent<TouchButton>();
        }

        private static GameObject CreateImage(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            return go;
        }

    }
}
