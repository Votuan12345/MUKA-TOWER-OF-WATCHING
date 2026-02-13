// using UnityEngine;
// using UnityEditor;
// using System.Collections.Generic;
// using System.Linq;
// using Sirenix.OdinInspector;
// using Sirenix.OdinInspector.Editor;
//
// public class ScenePrefabInspector : OdinEditorWindow
// {
//     [MenuItem("Tools/Scene Prefab Inspector")]
//     private static void OpenWindow()
//     {
//         GetWindow<ScenePrefabInspector>("Scene Prefab Inspector", true).Show();
//     }
//
//     [Title("Inspector Mode")]
//     [EnumToggleButtons]
//     [OnValueChanged("OnModeChanged")]
//     [SerializeField] private InspectorMode mode = InspectorMode.ManualSelect;
//
//     [Title("Manual Selection")]
//     [ShowIf("@mode == InspectorMode.ManualSelect")]
//     [InfoBox("Kéo GameObject từ scene vào đây để kiểm tra", InfoMessageType.Info)]
//     [SceneObjectsOnly]
//     [OnValueChanged("OnManualObjectChanged")]
//     [SerializeField] private GameObject selectedObject;
//
//     [Title("Auto Scan Scene")]
//     [ShowIf("@mode == InspectorMode.AutoScan")]
//     [InfoBox("Tự động quét tất cả prefab instances trong scene", InfoMessageType.Info)]
//     [Button(ButtonSizes.Large), GUIColor(0.3f, 0.8f, 0.3f)]
//     [ShowIf("@mode == InspectorMode.AutoScan")]
//     private void ScanAllPrefabs()
//     {
//         prefabInstances.Clear();
//         
//         GameObject[] allObjects = Object.FindObjectsOfType<GameObject>();
//         
//         foreach (var obj in allObjects)
//         {
//             if (PrefabUtility.IsPartOfPrefabInstance(obj) && 
//                 PrefabUtility.GetNearestPrefabInstanceRoot(obj) == obj)
//             {
//                 AddPrefabInstance(obj);
//             }
//         }
//         
//         prefabInstances = prefabInstances.OrderByDescending(p => p.totalChanges).ToList();
//         Debug.Log($"Found {prefabInstances.Count} prefab instances");
//     }
//
//     [Title("Prefab Instances")]
//     [TableList(ShowIndexLabels = true, AlwaysExpanded = true, IsReadOnly = false)]
//     [ListDrawerSettings(ShowFoldout = false)]
//     [SerializeField] 
//     private List<PrefabInstanceData> prefabInstances = new List<PrefabInstanceData>();
//
//     private void OnModeChanged()
//     {
//         if (mode == InspectorMode.ManualSelect)
//         {
//             selectedObject = null;
//         }
//         prefabInstances.Clear();
//     }
//
//     private void OnManualObjectChanged()
//     {
//         prefabInstances.Clear();
//         
//         if (selectedObject == null) return;
//
//         // Kiểm tra xem có phải prefab instance không
//         if (!PrefabUtility.IsPartOfPrefabInstance(selectedObject))
//         {
//             EditorUtility.DisplayDialog(
//                 "Not a Prefab Instance",
//                 $"'{selectedObject.name}' is not a prefab instance!",
//                 "OK");
//             selectedObject = null;
//             return;
//         }
//
//         // Lấy root của prefab instance
//         var root = PrefabUtility.GetNearestPrefabInstanceRoot(selectedObject);
//         AddPrefabInstance(root);
//     }
//
//     private void AddPrefabInstance(GameObject obj)
//     {
//         var prefabAsset = PrefabUtility.GetCorrespondingObjectFromSource(obj);
//         var assetPath = AssetDatabase.GetAssetPath(prefabAsset);
//         
//         var info = new PrefabInstanceData
//         {
//             instanceObject = obj,
//             prefabAsset = prefabAsset,
//             instanceName = obj.name,
//             prefabPath = assetPath,
//             hierarchyPath = GetHierarchyPath(obj.transform)
//         };
//         
//         AnalyzePrefabInstance(info);
//         prefabInstances.Add(info);
//     }
//
//     private void AnalyzePrefabInstance(PrefabInstanceData data)
//     {
//         data.changes.Clear();
//         
//         var modifications = PrefabUtility.GetPropertyModifications(data.instanceObject);
//         if (modifications == null || modifications.Length == 0)
//         {
//             data.status = PrefabStatus.Identical;
//             data.totalChanges = 0;
//             return;
//         }
//
//         // Added Components
//         var addedComponents = PrefabUtility.GetAddedComponents(data.instanceObject);
//         foreach (var added in addedComponents)
//         {
//             data.changes.Add(new ChangeInfo
//             {
//                 changeType = ChangeType.AddedComponent,
//                 componentName = added.instanceComponent.GetType().Name,
//                 targetObject = added.instanceComponent.gameObject,
//                 component = added.instanceComponent,
//                 description = $"Added Component: {added.instanceComponent.GetType().Name}"
//             });
//         }
//
//         // Removed Components
//         var removedComponents = PrefabUtility.GetRemovedComponents(data.instanceObject);
//         foreach (var removed in removedComponents)
//         {
//             data.changes.Add(new ChangeInfo
//             {
//                 changeType = ChangeType.RemovedComponent,
//                 componentName = removed.assetComponent.GetType().Name,
//                 description = $"Removed Component: {removed.assetComponent.GetType().Name}"
//             });
//         }
//
//         // Added GameObjects
//         var addedObjects = PrefabUtility.GetAddedGameObjects(data.instanceObject);
//         foreach (var added in addedObjects)
//         {
//             data.changes.Add(new ChangeInfo
//             {
//                 changeType = ChangeType.AddedGameObject,
//                 targetObject = added.instanceGameObject,
//                 description = $"Added GameObject: {added.instanceGameObject.name}"
//             });
//         }
//
//         // Property Modifications
//         var groupedMods = modifications
//             .Where(m => m.target != null)
//             .GroupBy(m => new { Target = m.target, Component = m.target.GetType().Name })
//             .ToList();
//
//         foreach (var group in groupedMods)
//         {
//             foreach (var mod in group)
//             {
//                 var changeInfo = new ChangeInfo
//                 {
//                     changeType = ChangeType.ModifiedProperty,
//                     componentName = group.Key.Component,
//                     propertyPath = mod.propertyPath,
//                     currentValue = mod.value,
//                     modification = mod
//                 };
//
//                 // Lấy original value từ prefab
//                 var prefabTarget = PrefabUtility.GetCorrespondingObjectFromSource(group.Key.Target);
//                 if (prefabTarget != null)
//                 {
//                     var serialized = new SerializedObject(prefabTarget);
//                     var prop = serialized.FindProperty(mod.propertyPath);
//                     if (prop != null)
//                     {
//                         changeInfo.originalValue = GetPropertyValue(prop);
//                     }
//                 }
//
//                 if (mod.target is Component comp)
//                 {
//                     changeInfo.targetObject = comp.gameObject;
//                     changeInfo.component = comp;
//                 }
//
//                 changeInfo.description = $"{group.Key.Component}.{mod.propertyPath}";
//                 data.changes.Add(changeInfo);
//             }
//         }
//
//         data.totalChanges = data.changes.Count;
//         data.status = data.totalChanges > 0 ? PrefabStatus.Modified : PrefabStatus.Identical;
//     }
//
//     private string GetPropertyValue(SerializedProperty prop)
//     {
//         switch (prop.propertyType)
//         {
//             case SerializedPropertyType.Integer: return prop.intValue.ToString();
//             case SerializedPropertyType.Boolean: return prop.boolValue.ToString();
//             case SerializedPropertyType.Float: return prop.floatValue.ToString("F3");
//             case SerializedPropertyType.String: return prop.stringValue;
//             case SerializedPropertyType.Color: return prop.colorValue.ToString();
//             case SerializedPropertyType.Vector2: return prop.vector2Value.ToString("F2");
//             case SerializedPropertyType.Vector3: return prop.vector3Value.ToString("F2");
//             case SerializedPropertyType.Quaternion: return prop.quaternionValue.eulerAngles.ToString("F1");
//             case SerializedPropertyType.ObjectReference: 
//                 return prop.objectReferenceValue != null ? prop.objectReferenceValue.name : "None";
//             default: return prop.propertyType.ToString();
//         }
//     }
//
//     private string GetHierarchyPath(Transform t)
//     {
//         string path = t.name;
//         while (t.parent != null)
//         {
//             t = t.parent;
//             path = t.name + "/" + path;
//         }
//         return path;
//     }
//
//     public enum InspectorMode
//     {
//         [LabelText("🎯 Manual Select")]
//         ManualSelect,
//         
//         [LabelText("🔍 Auto Scan Scene")]
//         AutoScan
//     }
//
//     [System.Serializable]
//     public class PrefabInstanceData
//     {
//         [HideInInspector] public GameObject instanceObject;
//         [HideInInspector] public GameObject prefabAsset;
//
//         [TableColumnWidth(200, Resizable = false)]
//         [ShowInInspector, DisplayAsString, LabelText("Instance")]
//         [PropertyOrder(0)]
//         public string instanceName;
//
//         [TableColumnWidth(100)]
//         [ShowInInspector, DisplayAsString, LabelText("Status")]
//         [PropertyOrder(1)]
//         public PrefabStatus status;
//
//         [TableColumnWidth(80)]
//         [ShowInInspector, DisplayAsString, LabelText("Changes")]
//         [PropertyOrder(2)]
//         public int totalChanges;
//
//         [HideInInspector] public string prefabPath;
//         [HideInInspector] public string hierarchyPath;
//         [HideInInspector] public List<ChangeInfo> changes = new List<ChangeInfo>();
//
//         [TableColumnWidth(80)]
//         [Button("Select"), GUIColor(0.5f, 0.8f, 1f)]
//         [PropertyOrder(3)]
//         private void SelectInstance()
//         {
//             if (instanceObject != null)
//             {
//                 Selection.activeGameObject = instanceObject;
//                 EditorGUIUtility.PingObject(instanceObject);
//                 SceneView.lastActiveSceneView?.FrameSelected();
//             }
//         }
//
//         [TableColumnWidth(100)]
//         [Button("View Detail"), GUIColor(1f, 0.8f, 0.3f)]
//         [PropertyOrder(4)]
//         private void ViewDetails()
//         {
//             PrefabDetailWindow.ShowWindow(this);
//         }
//
//         [TableColumnWidth(100)]
//         [Button("Revert All"), GUIColor(1f, 0.5f, 0.5f)]
//         [EnableIf("@totalChanges > 0")]
//         [PropertyOrder(5)]
//         private void RevertAll()
//         {
//             if (instanceObject != null && EditorUtility.DisplayDialog(
//                 "Revert All Changes",
//                 $"Revert all {totalChanges} changes in '{instanceName}' to prefab state?",
//                 "Revert", "Cancel"))
//             {
//                 Undo.RecordObject(instanceObject, "Revert Prefab Instance");
//                 PrefabUtility.RevertPrefabInstance(instanceObject, InteractionMode.UserAction);
//                 Debug.Log($"✓ Reverted all changes: {instanceName}");
//             }
//         }
//
//         [TableColumnWidth(120)]
//         [Button("Apply to Prefab"), GUIColor(0.5f, 1f, 0.5f)]
//         [EnableIf("@totalChanges > 0")]
//         [PropertyOrder(6)]
//         private void ApplyToPrefab()
//         {
//             if (instanceObject != null && EditorUtility.DisplayDialog(
//                 "Apply Changes to Prefab",
//                 $"Apply all {totalChanges} changes from '{instanceName}' to the prefab asset?",
//                 "Apply", "Cancel"))
//             {
//                 PrefabUtility.ApplyPrefabInstance(instanceObject, InteractionMode.UserAction);
//                 Debug.Log($"✓ Applied changes to prefab: {prefabPath}");
//             }
//         }
//     }
//
//     [System.Serializable]
//     public class ChangeInfo
//     {
//         public ChangeType changeType;
//         public string componentName;
//         public string propertyPath;
//         public string originalValue;
//         public string currentValue;
//         public string description;
//         public GameObject targetObject;
//         public Component component;
//         public PropertyModification modification;
//         public bool isSelected;
//     }
//
//     public enum PrefabStatus
//     {
//         [LabelText("✓ Identical")]
//         Identical,
//         
//         [LabelText("⚠ Modified")]
//         Modified,
//         
//         [LabelText("✗ Broken")]
//         Broken
//     }
//
//     public enum ChangeType
//     {
//         ModifiedProperty,
//         AddedComponent,
//         RemovedComponent,
//         AddedGameObject
//     }
// }
//
// public class PrefabDetailWindow : OdinEditorWindow
// {
//     private ScenePrefabInspector.PrefabInstanceData prefabData;
//
//     [Title("@GetWindowTitle()")]
//     [ShowInInspector, ReadOnly, HideLabel]
//     [PropertyOrder(-2)]
//     private string HierarchyPath => prefabData?.hierarchyPath ?? "";
//
//     [ShowInInspector, ReadOnly, HideLabel]
//     [PropertyOrder(-1)]
//     [FolderPath]
//     private string PrefabAssetPath => prefabData?.prefabPath ?? "";
//
//     [Title("Change Summary")]
//     [HorizontalGroup("Summary", Width = 0.5f)]
//     [ShowInInspector, ReadOnly, LabelText("Total Changes"), LabelWidth(120)]
//     private int TotalChanges => prefabData?.totalChanges ?? 0;
//
//     [HorizontalGroup("Summary")]
//     [ShowInInspector, ReadOnly, LabelText("Status"), LabelWidth(120)]
//     private ScenePrefabInspector.PrefabStatus Status => prefabData?.status ?? ScenePrefabInspector.PrefabStatus.Identical;
//
//     [Title("Detailed Changes")]
//     [TableList(AlwaysExpanded = true, ShowIndexLabels = true)]
//     [ListDrawerSettings(ShowFoldout = false)]
//     [ShowInInspector]
//     private List<ChangeRow> changeRows = new List<ChangeRow>();
//
//     public static void ShowWindow(ScenePrefabInspector.PrefabInstanceData data)
//     {
//         var window = GetWindow<PrefabDetailWindow>("Prefab Changes Detail", true);
//         window.prefabData = data;
//         window.LoadChanges();
//         window.minSize = new Vector2(1000, 500);
//         window.Show();
//     }
//
//     private string GetWindowTitle()
//     {
//         return prefabData != null ? $"📦 {prefabData.instanceName}" : "No Prefab Selected";
//     }
//
//     private void LoadChanges()
//     {
//         changeRows.Clear();
//         
//         if (prefabData?.changes == null) return;
//
//         foreach (var change in prefabData.changes)
//         {
//             changeRows.Add(new ChangeRow
//             {
//                 changeType = change.changeType,
//                 component = change.componentName,
//                 property = change.propertyPath,
//                 originalValue = change.originalValue ?? "-",
//                 currentValue = change.currentValue ?? "-",
//                 description = change.description,
//                 targetObject = change.targetObject,
//                 componentRef = change.component,
//                 modification = change.modification,
//                 prefabInstance = prefabData.instanceObject
//             });
//         }
//     }
//
//     [PropertySpace(15)]
//     [HorizontalGroup("Actions")]
//     [Button("Select All", ButtonSizes.Large), GUIColor(0.5f, 1f, 0.5f)]
//     private void SelectAll()
//     {
//         foreach (var row in changeRows)
//             row.isSelected = true;
//     }
//
//     [HorizontalGroup("Actions")]
//     [Button("Deselect All", ButtonSizes.Large), GUIColor(1f, 1f, 0.5f)]
//     private void DeselectAll()
//     {
//         foreach (var row in changeRows)
//             row.isSelected = false;
//     }
//
//     [HorizontalGroup("Actions")]
//     [Button("Revert Selected", ButtonSizes.Large), GUIColor(1f, 0.5f, 0.5f)]
//     private void RevertSelected()
//     {
//         var selected = changeRows.Where(r => r.isSelected).ToList();
//         
//         if (selected.Count == 0)
//         {
//             EditorUtility.DisplayDialog("No Selection", "Please select changes to revert", "OK");
//             return;
//         }
//
//         if (!EditorUtility.DisplayDialog(
//             "Revert Selected Changes",
//             $"Revert {selected.Count} selected changes?",
//             "Revert", "Cancel"))
//             return;
//
//         Undo.RecordObject(prefabData.instanceObject, "Revert Selected Changes");
//
//         int reverted = 0;
//         foreach (var row in selected)
//         {
//             if (RevertSingleChange(row))
//                 reverted++;
//         }
//
//         Debug.Log($"✓ Reverted {reverted}/{selected.Count} changes");
//         LoadChanges();
//     }
//
//     [HorizontalGroup("Actions")]
//     [Button("Apply Selected to Prefab", ButtonSizes.Large), GUIColor(0.5f, 1f, 0.8f)]
//     private void ApplySelectedToPrefab()
//     {
//         var selected = changeRows.Where(r => r.isSelected).ToList();
//         
//         if (selected.Count == 0)
//         {
//             EditorUtility.DisplayDialog("No Selection", "Please select changes to apply", "OK");
//             return;
//         }
//
//         if (!EditorUtility.DisplayDialog(
//             "Apply Selected to Prefab",
//             $"Apply {selected.Count} selected changes to the prefab asset?",
//             "Apply", "Cancel"))
//             return;
//
//         // Apply selected properties
//         foreach (var row in selected)
//         {
//             if (row.modification != null)
//             {
//                 // PrefabUtility.ApplyPropertyOverride(
//                 //     // row.modification,
//                 //     AssetDatabase.GetAssetPath(prefabData.prefabAsset),
//                 //     InteractionMode.UserAction);
//             }
//         }
//
//         Debug.Log($"✓ Applied {selected.Count} changes to prefab");
//     }
//
//     private bool RevertSingleChange(ChangeRow row)
//     {
//         try
//         {
//             switch (row.changeType)
//             {
//                 case ScenePrefabInspector.ChangeType.ModifiedProperty:
//                     if (row.modification != null)
//                     {
//                         var so = new SerializedObject(row.modification.target);
//                         var prop = so.FindProperty(row.modification.propertyPath);
//                         if (prop != null)
//                         {
//                             PrefabUtility.RevertPropertyOverride(prop, InteractionMode.UserAction);
//                             return true;
//                         }
//                     }
//                     break;
//
//                 case ScenePrefabInspector.ChangeType.AddedComponent:
//                     if (row.componentRef != null)
//                     {
//                         Object.DestroyImmediate(row.componentRef);
//                         return true;
//                     }
//                     break;
//
//                 case ScenePrefabInspector.ChangeType.AddedGameObject:
//                     if (row.targetObject != null)
//                     {
//                         Object.DestroyImmediate(row.targetObject);
//                         return true;
//                     }
//                     break;
//             }
//         }
//         catch (System.Exception e)
//         {
//             Debug.LogError($"Failed to revert: {e.Message}");
//         }
//         
//         return false;
//     }
//
//     [System.Serializable]
//     public class ChangeRow
//     {
//         [TableColumnWidth(30)]
//         [LabelText("☑")]
//         public bool isSelected;
//
//         [TableColumnWidth(120)]
//         [ReadOnly, LabelText("Type")]
//         public ScenePrefabInspector.ChangeType changeType;
//
//         [TableColumnWidth(120)]
//         [ReadOnly, LabelText("Component")]
//         public string component;
//
//         [TableColumnWidth(150)]
//         [ReadOnly, LabelText("Property")]
//         public string property;
//
//         [TableColumnWidth(150)]
//         [ReadOnly, GUIColor(1f, 0.7f, 0.7f), LabelText("Original")]
//         public string originalValue;
//
//         [TableColumnWidth(150)]
//         [ReadOnly, GUIColor(0.7f, 1f, 0.7f), LabelText("Current")]
//         public string currentValue;
//
//         [HideInInspector] public string description;
//         [HideInInspector] public GameObject targetObject;
//         [HideInInspector] public Component componentRef;
//         [HideInInspector] public PropertyModification modification;
//         [HideInInspector] public GameObject prefabInstance;
//
//         [TableColumnWidth(60)]
//         [Button("📍"), PropertyTooltip("Ping in Scene")]
//         private void PingObject()
//         {
//             if (targetObject != null)
//             {
//                 Selection.activeGameObject = targetObject;
//                 EditorGUIUtility.PingObject(targetObject);
//                 SceneView.lastActiveSceneView?.FrameSelected();
//             }
//             else if (componentRef != null)
//             {
//                 Selection.activeObject = componentRef;
//                 EditorGUIUtility.PingObject(componentRef);
//             }
//         }
//
//         [TableColumnWidth(80)]
//         [Button("Revert"), GUIColor(1f, 0.5f, 0.5f)]
//         private void RevertThis()
//         {
//             var window = GetWindow<PrefabDetailWindow>();
//             if (window.RevertSingleChange(this))
//             {
//                 Debug.Log($"✓ Reverted: {description}");
//                 window.LoadChanges();
//             }
//         }
//     }
// }