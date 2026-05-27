using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class OscilloscopeXYRenderer : MonoBehaviour
{
    [SerializeField] private ChuaLissajousController controller;
    [SerializeField] private float plotScale = 220f;
    [SerializeField] private float lineWidth = 0.02f;
    [SerializeField] private Color lineColor = new Color(0.23f, 1f, 0.44f, 1f);

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        ConfigureLineRenderer();
    }

    private void OnEnable()
    {
        if (controller != null)
        {
            controller.SimulationDataReady.AddListener(HandleSimulationDataReady);
        }
    }

    private void OnDisable()
    {
        if (controller != null)
        {
            controller.SimulationDataReady.RemoveListener(HandleSimulationDataReady);
        }
    }

    private void HandleSimulationDataReady(Vector3[] points3D)
    {
        List<Vector2> points2D = new List<Vector2>(points3D.Length);
        foreach (Vector3 point in points3D)
        {
            points2D.Add(new Vector2(point.x, point.y));
        }

        PlotNewDataSet(points2D);
    }

    public void PlotNewDataSet(List<Vector2> dataPoints)
    {
        if (dataPoints == null || dataPoints.Count < 2)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;

        foreach (Vector2 point in dataPoints)
        {
            if (point.x < minX) minX = point.x;
            if (point.x > maxX) maxX = point.x;
            if (point.y < minY) minY = point.y;
            if (point.y > maxY) maxY = point.y;
        }

        float dataWidth = maxX - minX;
        float dataHeight = maxY - minY;

        if (dataWidth <= 0f || dataHeight <= 0f)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        float dataCenterX = (minX + maxX) * 0.5f;
        float dataCenterY = (minY + maxY) * 0.5f;

        Vector3[] positions = new Vector3[dataPoints.Count];
        for (int i = 0; i < dataPoints.Count; i++)
        {
            float centeredX = dataPoints[i].x - dataCenterX;
            float centeredY = dataPoints[i].y - dataCenterY;
            positions[i] = new Vector3(centeredX * plotScale, centeredY * plotScale, 0f);
        }

        lineRenderer.positionCount = positions.Length;
        lineRenderer.SetPositions(positions);
    }

    private void ConfigureLineRenderer()
    {
        lineRenderer.positionCount = 0;
        lineRenderer.useWorldSpace = false;
        lineRenderer.widthMultiplier = lineWidth;
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;

        if (lineRenderer.sharedMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                lineRenderer.sharedMaterial = new Material(shader);
            }
        }
    }
}
