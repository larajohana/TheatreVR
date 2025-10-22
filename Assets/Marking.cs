using UnityEngine;
using Meta.XR.MRUtilityKit;

public class Marking : MonoBehaviour
{
    [Header("Settings")]
    public float lineWidth = 0.01f;
    public Material lineMaterial;
    public float minSegmentDistance = 0.01f;

    [Header("References")]
    public Transform drawingTip;
    public Transform drawingsParent;

    private LineRenderer _currentLine;
    private Vector3 _lastWorldPos;
    private bool _isDrawing;

    void Update()
    {
        // STRICT right-controller-only check
        bool rightTriggerPressed = OVRInput.Get(OVRInput.Axis1D.PrimaryIndexTrigger, OVRInput.Controller.RTouch) > 0.5f;
        Vector3 currentWorldPos = drawingTip.position;

        if (rightTriggerPressed)
        {
            if (!_isDrawing) StartNewLine(currentWorldPos);
            else if (Vector3.Distance(_lastWorldPos, currentWorldPos) > minSegmentDistance)
            {
                AddLinePoint(currentWorldPos);
            }
        }
        else if (_isDrawing)
        {
            FinishLine();
        }
    }

    void StartNewLine(Vector3 worldPos)
    {
        GameObject lineObj = new GameObject("PersistentDrawing");
        lineObj.transform.SetParent(drawingsParent, true);
        
        _currentLine = lineObj.AddComponent<LineRenderer>();
        _currentLine.startWidth = lineWidth;
        _currentLine.endWidth = lineWidth;
        _currentLine.material = lineMaterial;
        _currentLine.positionCount = 1;
        _currentLine.SetPosition(0, worldPos);
        
        _isDrawing = true;
        _lastWorldPos = worldPos;
    }

    void AddLinePoint(Vector3 worldPos)
    {
        _currentLine.positionCount++;
        _currentLine.SetPosition(_currentLine.positionCount - 1, worldPos);
        _lastWorldPos = worldPos;
    }

    void FinishLine()
    {
        if (MRUK.Instance != null)
        {
            var anchor = _currentLine.gameObject.AddComponent<MRUKAnchor>();
            anchor.AnchorLabels.Add("user_drawing");
        }
        _isDrawing = false;
    }
} 