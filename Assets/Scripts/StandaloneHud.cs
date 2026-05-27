using System.Globalization;
using UnityEngine;

public class StandaloneHud : MonoBehaviour
{
    public static Rect CurrentPanelRect { get; private set; }

    private static float pendingScrollInput;

    [SerializeField] private ResistanceValueSource resistanceSource;
    [SerializeField] private ChuaLissajousController controller;
    [SerializeField] private float panelWidth = 560f;
    [SerializeField] private float panelHeight = 460f;
    [SerializeField] private int titleFontSize = 22;
    [SerializeField] private int bodyFontSize = 18;
    [SerializeField] private float rowHeight = 40f;
    [SerializeField] private float buttonWidth = 110f;
    [SerializeField] private float wideButtonWidth = 220f;
    [SerializeField] private float panelMargin = 16f;
    [SerializeField] private float minPanelHeight = 320f;

    private GUIStyle windowStyle;
    private GUIStyle labelStyle;
    private GUIStyle textFieldStyle;
    private GUIStyle buttonStyle;

    private string resistanceInput = string.Empty;
    private Vector2 scrollPosition;

    private void Start()
    {
        SyncInputField();
    }

    private void OnGUI()
    {
        if (resistanceSource == null || controller == null)
        {
            return;
        }

        EnsureStyles();
        if (windowStyle == null || labelStyle == null || textFieldStyle == null || buttonStyle == null)
        {
            return;
        }

        float clampedWidth = Mathf.Min(panelWidth, Screen.width - panelMargin * 2f);
        float availableHeight = Screen.height - panelMargin * 2f;
        float clampedHeight = Mathf.Clamp(panelHeight, minPanelHeight, availableHeight);
        Rect panelRect = new Rect(panelMargin, panelMargin, clampedWidth, clampedHeight);
        CurrentPanelRect = panelRect;

        Event currentEvent = Event.current;
        if (currentEvent != null && currentEvent.type == EventType.MouseDown && !panelRect.Contains(currentEvent.mousePosition))
        {
            GUI.FocusControl(null);
        }

        if (currentEvent != null && currentEvent.type == EventType.ScrollWheel && !panelRect.Contains(currentEvent.mousePosition))
        {
            pendingScrollInput += -currentEvent.delta.y * 0.05f;
            currentEvent.Use();
        }

        GUILayout.BeginArea(panelRect, "Chua Lissajous Demo", windowStyle);
        scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, true);

        GUILayout.Label($"Resistance: {resistanceSource.GetCurrentResistance():F2}", labelStyle, GUILayout.Height(rowHeight));
        GUILayout.Label(controller.StatusMessage, labelStyle, GUILayout.Height(rowHeight));
        GUILayout.Label($"Last completed R: {controller.LastCompletedResistance:F2}", labelStyle, GUILayout.Height(rowHeight));
        GUILayout.Label($"Point count: {controller.LastRenderedPointCount}", labelStyle, GUILayout.Height(rowHeight));
        GUILayout.Label($"Status: {(controller.IsRunning ? "Running" : "Ready")}", labelStyle, GUILayout.Height(rowHeight));
        GUILayout.Space(8f);

        GUILayout.BeginHorizontal();
        GUILayout.Label("Set R", labelStyle, GUILayout.Width(70f), GUILayout.Height(rowHeight));
        resistanceInput = GUILayout.TextField(resistanceInput, textFieldStyle, GUILayout.Width(160f), GUILayout.Height(rowHeight));
        if (GUILayout.Button("Apply", buttonStyle, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
        {
            ApplyResistanceInput();
            GUI.FocusControl(null);
        }
        if (GUILayout.Button("Rerun", buttonStyle, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
        {
            controller.RunImmediate();
            GUI.FocusControl(null);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button($"-{resistanceSource.LargeStep:F0}", buttonStyle, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
        {
            resistanceSource.AdjustResistance(-resistanceSource.LargeStep);
            controller.RunImmediate();
            SyncInputField();
            GUI.FocusControl(null);
        }
        if (GUILayout.Button($"-{resistanceSource.SmallStep:F0}", buttonStyle, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
        {
            resistanceSource.AdjustResistance(-resistanceSource.SmallStep);
            controller.RunImmediate();
            SyncInputField();
            GUI.FocusControl(null);
        }
        if (GUILayout.Button($"+{resistanceSource.SmallStep:F0}", buttonStyle, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
        {
            resistanceSource.AdjustResistance(resistanceSource.SmallStep);
            controller.RunImmediate();
            SyncInputField();
            GUI.FocusControl(null);
        }
        if (GUILayout.Button($"+{resistanceSource.LargeStep:F0}", buttonStyle, GUILayout.Width(buttonWidth), GUILayout.Height(rowHeight)))
        {
            resistanceSource.AdjustResistance(resistanceSource.LargeStep);
            controller.RunImmediate();
            SyncInputField();
            GUI.FocusControl(null);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Periodic-8 Preset", buttonStyle, GUILayout.Width(wideButtonWidth), GUILayout.Height(rowHeight)))
        {
            resistanceSource.SetResistance(1959f);
            controller.RunImmediate();
            SyncInputField();
            GUI.FocusControl(null);
        }
        if (GUILayout.Button("Chaos Preset", buttonStyle, GUILayout.Width(wideButtonWidth), GUILayout.Height(rowHeight)))
        {
            resistanceSource.SetResistance(2200f);
            controller.RunImmediate();
            SyncInputField();
            GUI.FocusControl(null);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8f);
        GUILayout.Label("Mouse right drag to orbit, wheel to zoom, W A S D to pan.", labelStyle, GUILayout.Height(rowHeight));
        GUILayout.Label("Arrow keys and PageUp/PageDown also adjust resistance.", labelStyle, GUILayout.Height(rowHeight));
        GUILayout.Label("Space rises, Shift descends, and R reruns the current resistance.", labelStyle, GUILayout.Height(rowHeight));
        GUILayout.Label("Scene shows both 3D trajectory and 2D XY oscilloscope view.", labelStyle, GUILayout.Height(rowHeight));

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private void EnsureStyles()
    {
        if (windowStyle != null && labelStyle != null && textFieldStyle != null && buttonStyle != null)
        {
            return;
        }

        GUISkin skin = GUI.skin;
        if (skin == null)
        {
            return;
        }

        windowStyle = new GUIStyle(GUI.skin.window)
        {
            fontSize = titleFontSize,
            padding = new RectOffset(20, 20, 32, 20)
        };

        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = bodyFontSize,
            wordWrap = true
        };

        textFieldStyle = new GUIStyle(GUI.skin.textField)
        {
            fontSize = bodyFontSize
        };

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = bodyFontSize
        };
    }

    private void ApplyResistanceInput()
    {
        if (!float.TryParse(resistanceInput, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
        {
            if (!float.TryParse(resistanceInput, NumberStyles.Float, CultureInfo.CurrentCulture, out parsed))
            {
                return;
            }
        }

        resistanceSource.SetResistance(parsed);
        controller.RunImmediate();
        SyncInputField();
    }

    private void SyncInputField()
    {
        if (resistanceSource == null)
        {
            return;
        }

        resistanceInput = resistanceSource.GetCurrentResistance().ToString("F2", CultureInfo.InvariantCulture);
    }

    public static bool IsPointerOverPanel(Vector2 screenMousePosition)
    {
        if (CurrentPanelRect.width <= 0f || CurrentPanelRect.height <= 0f)
        {
            return false;
        }

        Vector2 guiPosition = new Vector2(screenMousePosition.x, Screen.height - screenMousePosition.y);
        return CurrentPanelRect.Contains(guiPosition);
    }

    public static float ConsumePendingScrollInput()
    {
        float scroll = pendingScrollInput;
        pendingScrollInput = 0f;
        return scroll;
    }
}
