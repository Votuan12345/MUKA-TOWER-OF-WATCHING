using System.Collections.Generic;
using UnityEngine;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class DollPath : MonoBehaviour
{
    [Header("Auto Generate Settings")]
    public bool autoGenerate = false;
    public float rectangleWidth = 10f;
    public float rectangleDepth = 10f;
    public float rectangleHeight = 20f;
    public int pointsPerSide = 4;
    public int levelsCount = 5;
    public float offsetFromSurface = 1.5f;
    
    [Header("Path Settings")]
    public List<Vector3> waypoints = new List<Vector3>();
    public bool isLoop = true;
    public Color pathColor = Color.cyan;
    
    [Header("Editor Tools")]
    [Range(0.1f, 2f)]
    public float waypointSize = 0.5f;
    
    [ContextMenu("Auto Generate Rectangle Path")]
    public void GenerateRectanglePath()
    {
        waypoints.Clear();
        
        Vector3 center = transform.position;
        float halfWidth = rectangleWidth / 2f;
        float halfDepth = rectangleDepth / 2f;
        float heightStep = rectangleHeight / (levelsCount > 1 ? levelsCount - 1 : 1);
        
        for (int level = 0; level < levelsCount; level++)
        {
            float currentHeight = heightStep * level;
            
            for (int i = 0; i < pointsPerSide; i++)
            {
                float t = (float)i / pointsPerSide;
                waypoints.Add(center + new Vector3(Mathf.Lerp(-halfWidth, halfWidth, t), currentHeight, halfDepth + offsetFromSurface));
            }
            
            for (int i = 0; i < pointsPerSide; i++)
            {
                float t = (float)i / pointsPerSide;
                waypoints.Add(center + new Vector3(halfWidth + offsetFromSurface, currentHeight, Mathf.Lerp(halfDepth, -halfDepth, t)));
            }
            
            for (int i = 0; i < pointsPerSide; i++)
            {
                float t = (float)i / pointsPerSide;
                waypoints.Add(center + new Vector3(Mathf.Lerp(halfWidth, -halfWidth, t), currentHeight, -halfDepth - offsetFromSurface));
            }
            
            for (int i = 0; i < pointsPerSide; i++)
            {
                float t = (float)i / pointsPerSide;
                waypoints.Add(center + new Vector3(-halfWidth - offsetFromSurface, currentHeight, Mathf.Lerp(-halfDepth, halfDepth, t)));
            }
        }
    }
    
    private void OnValidate()
    {
        if (autoGenerate && Application.isEditor && !Application.isPlaying)
        {
            GenerateRectanglePath();
        }
    }
    
    public int GetNearestWaypointIndex(Vector3 position)
    {
        if (waypoints.Count == 0) return -1;
        
        int nearestIndex = 0;
        float nearestDist = float.MaxValue;
        
        for (int i = 0; i < waypoints.Count; i++)
        {
            float dist = Vector3.Distance(position, waypoints[i]);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearestIndex = i;
            }
        }
        
        return nearestIndex;
    }
    
    public Vector3 GetWaypoint(int index)
    {
        if (waypoints.Count == 0) return Vector3.zero;
        
        if (isLoop)
            index = index % waypoints.Count;
        else
            index = Mathf.Clamp(index, 0, waypoints.Count - 1);
        
        return waypoints[index];
    }
    
    private void OnDrawGizmos()
    {
        if (waypoints.Count < 2)
        {
            Gizmos.color = Color.yellow;
            Vector3 center = transform.position;
            Vector3 size = new Vector3(rectangleWidth + offsetFromSurface * 2, rectangleHeight, rectangleDepth + offsetFromSurface * 2);
            Gizmos.DrawWireCube(center + Vector3.up * rectangleHeight / 2f, size);
            return;
        }
        
        Gizmos.color = pathColor;
        
        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            Gizmos.DrawLine(waypoints[i], waypoints[i + 1]);
            Gizmos.DrawWireSphere(waypoints[i], waypointSize);
        }
        
        Gizmos.DrawWireSphere(waypoints[waypoints.Count - 1], waypointSize);
        
        if (isLoop && waypoints.Count > 2)
        {
            Gizmos.DrawLine(waypoints[waypoints.Count - 1], waypoints[0]);
        }
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(DollPath))]
public class DollPathEditor : Editor
{
    private DollPath path;
    private int selectedWaypointIndex = -1;
    
    private void OnEnable()
    {
        path = (DollPath)target;
    }
    
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        EditorGUILayout.Space(10);
        
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("🔄 Auto Generate Rectangle Path", GUILayout.Height(35)))
        {
            path.GenerateRectanglePath();
            EditorUtility.SetDirty(path);
        }
        GUI.backgroundColor = Color.white;
        
        EditorGUILayout.BeginHorizontal();
        
        if (GUILayout.Button("Add Waypoint"))
        {
            Undo.RecordObject(path, "Add Waypoint");
            path.waypoints.Add(path.transform.position);
            EditorUtility.SetDirty(path);
        }
        
        if (GUILayout.Button("Clear All"))
        {
            if (EditorUtility.DisplayDialog("Clear Path", "Clear all waypoints?", "Yes", "No"))
            {
                Undo.RecordObject(path, "Clear Path");
                path.waypoints.Clear();
                EditorUtility.SetDirty(path);
            }
        }
        
        EditorGUILayout.EndHorizontal();
    }
    
    private void OnSceneGUI()
    {
        if (path.waypoints == null) return;
        
        Event e = Event.current;
        
        if (e.type == EventType.MouseDown && e.button == 0 && e.shift)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Undo.RecordObject(path, "Add Waypoint");
                path.waypoints.Add(hit.point);
                EditorUtility.SetDirty(path);
                e.Use();
            }
        }
        
        for (int i = 0; i < path.waypoints.Count; i++)
        {
            EditorGUI.BeginChangeCheck();
            
            Handles.color = selectedWaypointIndex == i ? Color.yellow : Color.cyan;
            float handleSize = HandleUtility.GetHandleSize(path.waypoints[i]) * 0.15f;
            
            Handles.Label(path.waypoints[i] + Vector3.up * 0.5f, i.ToString(), 
                new GUIStyle() { 
                    normal = new GUIStyleState() { textColor = Color.white },
                    fontSize = 14,
                    fontStyle = FontStyle.Bold
                });
            
            Vector3 newPos = Handles.FreeMoveHandle(path.waypoints[i], handleSize, Vector3.zero, Handles.SphereHandleCap);
            
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(path, "Move Waypoint");
                path.waypoints[i] = newPos;
                EditorUtility.SetDirty(path);
            }
            
            if (Handles.Button(path.waypoints[i], Quaternion.identity, handleSize, handleSize, Handles.SphereHandleCap))
            {
                selectedWaypointIndex = i;
                Repaint();
            }
        }
        
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Delete && selectedWaypointIndex >= 0)
        {
            Undo.RecordObject(path, "Delete Waypoint");
            path.waypoints.RemoveAt(selectedWaypointIndex);
            selectedWaypointIndex = -1;
            EditorUtility.SetDirty(path);
            e.Use();
        }
    }
}
#endif