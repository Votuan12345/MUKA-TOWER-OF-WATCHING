// using UnityEngine;
// using UnityEditor;
// using System.Collections.Generic;
// using System.Linq;
// using Sirenix.OdinInspector;
// using Sirenix.OdinInspector.Editor;
//
// public class MapComparisonTool : OdinEditorWindow
// {
//     [MenuItem("Tools/Map Comparison Tool")]
//     private static void OpenWindow()
//     {
//         GetWindow<MapComparisonTool>("Map Comparison").Show();
//     }
//
//     [Title("Map Setup")]
//     [Required, SceneObjectsOnly]
//     [SerializeField] private Transform oldMap;
//     
//     [Required, SceneObjectsOnly]
//     [SerializeField] private Transform newMap;
//
//     [Title("Comparison Settings")]
//     [SerializeField] private float positionThreshold = 0.01f;
//     [SerializeField] private float rotationThreshold = 0.1f;
//     [SerializeField] private float scaleThreshold = 0.01f;
//
//     [Title("Results")]
//     [TableList(ShowIndexLabels = true)]
//     [SerializeField] private List<ObjectDifference> differences = new List<ObjectDifference>();
//
//     [Button(ButtonSizes.Large), GUIColor(0.4f, 0.8f, 1f)]
//     private void CompareObjects()
//     {
//         if (oldMap == null || newMap == null)
//         {
//             Debug.LogError("Please assign both Old Map and New Map!");
//             return;
//         }
//
//         differences.Clear();
//
//         var oldObjects = GetAllChildren(oldMap);
//         var newObjects = GetAllChildren(newMap);
//
//         foreach (var oldObj in oldObjects)
//         {
//             var newObj = newObjects.FirstOrDefault(n => n.name == oldObj.name);
//             
//             if (newObj == null)
//             {
//                 differences.Add(new ObjectDifference
//                 {
//                     objectName = oldObj.name,
//                     status = DifferenceStatus.OnlyInOld,
//                     oldObject = oldObj,
//                     newObject = null
//                 });
//                 continue;
//             }
//
//             bool hasDifference = false;
//             string diffDetails = "";
//
//             if (Vector3.Distance(oldObj.position, newObj.position) > positionThreshold)
//             {
//                 hasDifference = true;
//                 diffDetails += "Position ";
//             }
//
//             if (Quaternion.Angle(oldObj.rotation, newObj.rotation) > rotationThreshold)
//             {
//                 hasDifference = true;
//                 diffDetails += "Rotation ";
//             }
//
//             if (Vector3.Distance(oldObj.localScale, newObj.localScale) > scaleThreshold)
//             {
//                 hasDifference = true;
//                 diffDetails += "Scale ";
//             }
//
//             if (hasDifference)
//             {
//                 differences.Add(new ObjectDifference
//                 {
//                     objectName = oldObj.name,
//                     status = DifferenceStatus.Different,
//                     differenceType = diffDetails.Trim(),
//                     oldObject = oldObj,
//                     newObject = newObj,
//                     oldPosition = oldObj.position,
//                     newPosition = newObj.position,
//                     oldRotation = oldObj.rotation.eulerAngles,
//                     newRotation = newObj.rotation.eulerAngles,
//                     oldScale = oldObj.localScale,
//                     newScale = newObj.localScale
//                 });
//             }
//         }
//
//         foreach (var newObj in newObjects)
//         {
//             if (!oldObjects.Any(o => o.name == newObj.name))
//             {
//                 differences.Add(new ObjectDifference
//                 {
//                     objectName = newObj.name,
//                     status = DifferenceStatus.OnlyInNew,
//                     oldObject = null,
//                     newObject = newObj
//                 });
//             }
//         }
//
//         Debug.Log($"Found {differences.Count} differences");
//     }
//
//     [Button(ButtonSizes.Medium), GUIColor(1f, 0.5f, 0.5f)]
//     private void ClearResults()
//     {
//         differences.Clear();
//     }
//
//     private List<Transform> GetAllChildren(Transform parent)
//     {
//         List<Transform> children = new List<Transform>();
//         
//         foreach (Transform child in parent)
//         {
//             children.Add(child);
//             children.AddRange(GetAllChildren(child));
//         }
//         
//         return children;
//     }
//
//     [System.Serializable]
//     public class ObjectDifference
//     {
//         [TableColumnWidth(200, Resizable = false)]
//         [ReadOnly] public string objectName;
//
//         [TableColumnWidth(80)]
//         [ReadOnly] public DifferenceStatus status;
//
//         [TableColumnWidth(100)]
//         [ReadOnly, ShowIf("@status == DifferenceStatus.Different")]
//         public string differenceType;
//
//         [HideInInspector] public Transform oldObject;
//         [HideInInspector] public Transform newObject;
//         [HideInInspector] public Vector3 oldPosition;
//         [HideInInspector] public Vector3 newPosition;
//         [HideInInspector] public Vector3 oldRotation;
//         [HideInInspector] public Vector3 newRotation;
//         [HideInInspector] public Vector3 oldScale;
//         [HideInInspector] public Vector3 newScale;
//
//         [TableColumnWidth(80)]
//         [Button("Select Old"), ShowIf("@oldObject != null"), GUIColor(1f, 1f, 0.5f)]
//         private void SelectOld()
//         {
//             if (oldObject != null)
//             {
//                 Selection.activeGameObject = oldObject.gameObject;
//                 SceneView.lastActiveSceneView.FrameSelected();
//             }
//         }
//
//         [TableColumnWidth(80)]
//         [Button("Select New"), ShowIf("@newObject != null"), GUIColor(0.5f, 1f, 0.5f)]
//         private void SelectNew()
//         {
//             if (newObject != null)
//             {
//                 Selection.activeGameObject = newObject.gameObject;
//                 SceneView.lastActiveSceneView.FrameSelected();
//             }
//         }
//
//         [TableColumnWidth(100)]
//         [Button("Old → New"), ShowIf("@status == DifferenceStatus.Different"), GUIColor(0.4f, 0.8f, 1f)]
//         private void ApplyOldToNew()
//         {
//             if (oldObject != null && newObject != null)
//             {
//                 Undo.RecordObject(newObject, "Apply Old Transform to New");
//                 newObject.position = oldObject.position;
//                 newObject.rotation = oldObject.rotation;
//                 newObject.localScale = oldObject.localScale;
//                 EditorUtility.SetDirty(newObject);
//                 Debug.Log($"Applied OLD transform to NEW: {objectName}");
//             }
//         }
//
//         [TableColumnWidth(100)]
//         [Button("New → Old"), ShowIf("@status == DifferenceStatus.Different"), GUIColor(1f, 0.7f, 0.4f)]
//         private void ApplyNewToOld()
//         {
//             if (oldObject != null && newObject != null)
//             {
//                 Undo.RecordObject(oldObject, "Apply New Transform to Old");
//                 oldObject.position = newObject.position;
//                 oldObject.rotation = newObject.rotation;
//                 oldObject.localScale = newObject.localScale;
//                 EditorUtility.SetDirty(oldObject);
//                 Debug.Log($"Applied NEW transform to OLD: {objectName}");
//             }
//         }
//
//         [TableColumnWidth(120)]
//         [Button("Show Details"), ShowIf("@status == DifferenceStatus.Different")]
//         private void ShowDetails()
//         {
//             string details = $"<b>{objectName}</b>\n\n";
//             details += $"<color=yellow>OLD:</color>\n";
//             details += $"Position: {oldPosition}\n";
//             details += $"Rotation: {oldRotation}\n";
//             details += $"Scale: {oldScale}\n\n";
//             details += $"<color=green>NEW:</color>\n";
//             details += $"Position: {newPosition}\n";
//             details += $"Rotation: {newRotation}\n";
//             details += $"Scale: {newScale}\n";
//             
//             EditorUtility.DisplayDialog("Transform Details", details, "OK");
//         }
//     }
//
//     public enum DifferenceStatus
//     {
//         Different,
//         OnlyInOld,
//         OnlyInNew
//     }
// }