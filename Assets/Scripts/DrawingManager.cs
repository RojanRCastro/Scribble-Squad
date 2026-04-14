using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine;

public class DrawingManager : MonoBehaviour
{
   public static DrawingManager Instance;

    public GameObject linePrefab;

    private LineRenderer currentLine;
    private List<Vector3> points = new List<Vector3>();
    private List<LineRenderer> allLines = new List<LineRenderer>();

    public float minDistance = 0.002f;

    public Color currentColor = Color.black;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        HandleInput();
    }
    void HandleInput()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 pos = GetWorldPos();
            if (IsInsideDrawArea(pos))
                StartLine(pos);
        }

        if (Input.GetMouseButton(0) && currentLine != null)
            UpdateLine(GetWorldPos());

        if (Input.GetMouseButtonUp(0))
            EndLine();

    }

    Vector3 GetWorldPos()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        return pos;
    }
    void StartLine(Vector3 pos)
    {
        GameObject line = Instantiate(linePrefab, transform);
        currentLine = line.GetComponent<LineRenderer>();
        allLines.Add(currentLine);

        currentLine.material = new Material(Shader.Find("Sprites/Default"));

        points.Clear();
        points.Add(pos);

        currentLine.positionCount = 1;
        currentLine.SetPosition(0, pos);

        Color c = currentColor;
        c.a = 1f;

        currentLine.startColor = c;
        currentLine.endColor = c;

        Debug.Log("Start Drawing");

        currentLine.positionCount = 2;
        currentLine.SetPosition(1, pos + Vector3.up * 0.001f); // add a tiny dot if taped
    }

    void UpdateLine(Vector3 pos)
    {
        if (currentLine == null) return;

        Vector3 lastPoint = points[points.Count - 1];
        float distance = Vector3.Distance(lastPoint, pos);

        int steps = Mathf.Max(1, Mathf.CeilToInt(distance / minDistance)); //Interpolate points based on distance to ensure smooth lines

        for (int i = 1; i <= steps; i++)
        {
            Vector3 newPoint = Vector3.Lerp(lastPoint, pos, i / (float)steps);

            points.Add(newPoint);

            currentLine.positionCount++;
            currentLine.SetPosition(currentLine.positionCount - 1, newPoint);
        }

        Debug.Log("Drawing...");
    }

    bool IsInsideDrawArea(Vector3 pos)
    {
        return true;
    }

    void EndLine()
    {
        currentLine = null;
        points.Clear();
    }

    public void ClearCanvas()
    {
        foreach(Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
