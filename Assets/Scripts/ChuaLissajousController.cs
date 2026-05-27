using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class SimulationDataReadyEvent : UnityEvent<Vector3[]>
{
}

public class ChuaLissajousController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LineRenderer lissajousFigure3D;
    [SerializeField] private ResistanceValueSource resistanceSource;

    [Header("Python")]
    [SerializeField] private string pythonExecutable = "python";
    [SerializeField] private string relativePythonScriptPath = "PythonScripts/ChuaSimulator.py";

    [Header("Visualization")]
    [SerializeField] private Vector3 visualScaleByAxis = new Vector3(100f, 100f, 10000f);
    [SerializeField] private Vector3 visualOffset = Vector3.zero;
    [SerializeField] private float debounceSeconds = 0.1f;
    [SerializeField] private bool autoRunOnStart = true;
    [SerializeField] private SimulationDataReadyEvent simulationDataReady = new SimulationDataReadyEvent();

    private Coroutine debounceCoroutine;
    private int latestRequestVersion;
    private int lastRenderedPointCount;
    private float lastCompletedResistance;

    public string StatusMessage { get; private set; } = "Idle";
    public float LastRequestedResistance { get; private set; }
    public float LastCompletedResistance => lastCompletedResistance;
    public int LastRenderedPointCount => lastRenderedPointCount;
    public bool IsRunning { get; private set; }
    public SimulationDataReadyEvent SimulationDataReady => simulationDataReady;

    private void Awake()
    {
        ConfigureLineRenderer();
    }

    private void Start()
    {
        if (lissajousFigure3D == null || resistanceSource == null)
        {
            StatusMessage = "Missing required references.";
            UnityEngine.Debug.LogError(StatusMessage);
            enabled = false;
            return;
        }

        resistanceSource.ResistanceChanged.AddListener(OnResistanceValueChanged);

        if (autoRunOnStart)
        {
            resistanceSource.SetResistance(resistanceSource.GetCurrentResistance(), true);
        }
    }

    private void OnDestroy()
    {
        if (resistanceSource != null)
        {
            resistanceSource.ResistanceChanged.RemoveListener(OnResistanceValueChanged);
        }
    }

    private void OnResistanceValueChanged(float newResistance)
    {
        LastRequestedResistance = newResistance;

        if (debounceCoroutine != null)
        {
            StopCoroutine(debounceCoroutine);
        }

        latestRequestVersion++;
        debounceCoroutine = StartCoroutine(DebounceSimulation(newResistance, latestRequestVersion));
    }

    private IEnumerator DebounceSimulation(float resistance, int requestVersion)
    {
        if (debounceSeconds > 0f)
        {
            yield return new WaitForSeconds(debounceSeconds);
        }

        _ = RunSimulationAsync(resistance, requestVersion);
    }

    public void Rerun()
    {
        if (resistanceSource == null)
        {
            return;
        }

        resistanceSource.Refresh();
    }

    public void RunImmediate()
    {
        if (resistanceSource == null)
        {
            return;
        }

        if (debounceCoroutine != null)
        {
            StopCoroutine(debounceCoroutine);
            debounceCoroutine = null;
        }

        latestRequestVersion++;
        float resistance = resistanceSource.GetCurrentResistance();
        LastRequestedResistance = resistance;
        _ = RunSimulationAsync(resistance, latestRequestVersion);
    }

    private async Task RunSimulationAsync(float resistance, int requestVersion)
    {
        IsRunning = true;
        StatusMessage = $"Running simulation at R = {resistance:F2}";

        SimulationResult result = await Task.Run(() => GetSimulationData(resistance));

        if (requestVersion != latestRequestVersion)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(result.ErrorMessage))
        {
            IsRunning = false;
            StatusMessage = result.ErrorMessage;
            UnityEngine.Debug.LogError(result.ErrorMessage);
            return;
        }

        if (result.Points == null || result.Points.Count == 0)
        {
            IsRunning = false;
            StatusMessage = "Python returned no valid 3D points.";
            UnityEngine.Debug.LogError(StatusMessage);
            return;
        }

        Vector3[] rawPoints = result.Points.ToArray();
        Plot3DDataSet(rawPoints);
        simulationDataReady.Invoke(rawPoints);

        lastCompletedResistance = resistance;
        lastRenderedPointCount = rawPoints.Length;
        IsRunning = false;
        StatusMessage = $"Rendered {rawPoints.Length} points at R = {resistance:F2}";
    }

    private SimulationResult GetSimulationData(float resistance)
    {
        string scriptPath = Path.Combine(Application.streamingAssetsPath, relativePythonScriptPath);

        if (!File.Exists(scriptPath))
        {
            return SimulationResult.Failed($"Python script not found: {scriptPath}");
        }

        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = pythonExecutable,
                Arguments = $"\"{scriptPath}\" {resistance.ToString(CultureInfo.InvariantCulture)}",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            using Process process = Process.Start(startInfo);
            if (process == null)
            {
                return SimulationResult.Failed("Failed to start the Python process.");
            }

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                return SimulationResult.Failed(string.IsNullOrWhiteSpace(error)
                    ? $"Python exited with code {process.ExitCode}."
                    : error.Trim());
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                return SimulationResult.Failed(error.Trim());
            }

            return SimulationResult.Succeeded(ParseOutputToVector3(output));
        }
        catch (System.Exception ex)
        {
            return SimulationResult.Failed($"Python execution failed: {ex.Message}");
        }
    }

    private List<Vector3> ParseOutputToVector3(string output)
    {
        List<Vector3> points = new List<Vector3>();
        string[] lines = output.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);

        foreach (string line in lines)
        {
            string[] coords = line.Split(',');
            if (coords.Length != 3)
            {
                continue;
            }

            bool parsedX = float.TryParse(coords[0], NumberStyles.Any, CultureInfo.InvariantCulture, out float x);
            bool parsedY = float.TryParse(coords[1], NumberStyles.Any, CultureInfo.InvariantCulture, out float y);
            bool parsedZ = float.TryParse(coords[2], NumberStyles.Any, CultureInfo.InvariantCulture, out float z);

            if (parsedX && parsedY && parsedZ)
            {
                points.Add(new Vector3(x, y, z));
            }
        }

        return points;
    }

    private void Plot3DDataSet(IReadOnlyList<Vector3> points)
    {
        if (lissajousFigure3D == null)
        {
            return;
        }

        Vector3[] scaledAndOffsetPoints = points
            .Select(point => Vector3.Scale(point, visualScaleByAxis) + visualOffset)
            .ToArray();

        lissajousFigure3D.positionCount = scaledAndOffsetPoints.Length;
        lissajousFigure3D.SetPositions(scaledAndOffsetPoints);
    }

    private void ConfigureLineRenderer()
    {
        if (lissajousFigure3D == null)
        {
            return;
        }

        lissajousFigure3D.useWorldSpace = false;
        lissajousFigure3D.widthMultiplier = 0.035f;

        if (lissajousFigure3D.sharedMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                lissajousFigure3D.sharedMaterial = new Material(shader);
            }
        }
    }

    private readonly struct SimulationResult
    {
        public SimulationResult(List<Vector3> points, string errorMessage)
        {
            Points = points;
            ErrorMessage = errorMessage;
        }

        public List<Vector3> Points { get; }
        public string ErrorMessage { get; }

        public static SimulationResult Succeeded(List<Vector3> points)
        {
            return new SimulationResult(points, string.Empty);
        }

        public static SimulationResult Failed(string errorMessage)
        {
            return new SimulationResult(null, errorMessage);
        }
    }
}
