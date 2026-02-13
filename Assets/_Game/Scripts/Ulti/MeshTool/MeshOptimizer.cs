// using System;
// using System.Collections.Generic;
// using System.Linq;
// using UnityEngine;
// using UnityEditor;
//
// public class MeshOptimizer : EditorWindow
// {
//     [Serializable]
//     public class MeshGroup
//     {
//         public string groupName;
//         public List<MeshInfo> meshes = new List<MeshInfo>();
//         public bool expanded = true;
//         public bool excludeFromReplacement = false;
//         public int selectedReplaceIndex = 0;
//     }
//
//     [Serializable]
//     public class MeshInfo
//     {
//         public string name;
//         public Mesh mesh;
//         public GameObject gameObject;
//         public Vector3 boundsSize;
//         public Vector3 boundsCenter;
//         public int vertexCount;
//         public int triangleCount;
//         public bool selected = false;
//     }
//
//     private List<MeshGroup> meshGroups = new List<MeshGroup>();
//     private List<MeshInfo> allMeshes = new List<MeshInfo>();
//     private Vector2 scrollPosition;
//     private float similarityThreshold = 1f; // 99% similarity
//     private bool addMeshCollider = false;
//     private bool addBoxCollider = false;
//     private bool addSphereCollider = false;
//     private bool addCapsuleCollider = false;
//     private bool preserveMaterials = true;
//     private bool preserveTransform = true;
//     private string searchFilter = "";
//     private bool showSettings = false;
//     private bool showAdvancedOptions = false;
//     private bool autoRename = false;
//     private string renamePrefix = "OptimizedMesh_";
//
//     // Weights for different properties when comparing meshes
//     private float boundsWeight = 0.5f;
//     private float vertexCountWeight = 0.3f;
//     private float triangleCountWeight = 0.2f;
//
//     [MenuItem("Tools/Mesh Optimizer")]
//     public static void ShowWindow()
//     {
//         GetWindow<MeshOptimizer>("Mesh Optimizer");
//     }
//
//     private void OnGUI()
//     {
//         GUILayout.Label("Mesh Optimizer", EditorStyles.boldLabel);
//         
//         EditorGUILayout.BeginHorizontal();
//         if (GUILayout.Button("Scan Scene Meshes", GUILayout.Height(30)))
//         {
//             ScanMeshes();
//         }
//         if (GUILayout.Button("Clear All", GUILayout.Height(30)))
//         {
//             ClearAll();
//         }
//         EditorGUILayout.EndHorizontal();
//         
//         EditorGUILayout.Space();
//         
//         // Settings foldout
//         showSettings = EditorGUILayout.Foldout(showSettings, "Settings", true, EditorStyles.foldoutHeader);
//         if (showSettings)
//         {
//             EditorGUI.indentLevel++;
//             
//             similarityThreshold = EditorGUILayout.Slider("Similarity Threshold", similarityThreshold, 0.9f, 1.0f);
//             EditorGUILayout.HelpBox("Higher values require meshes to be more similar to be grouped together.", MessageType.Info);
//             
//             showAdvancedOptions = EditorGUILayout.Foldout(showAdvancedOptions, "Advanced Options", true);
//             if (showAdvancedOptions)
//             {
//                 EditorGUI.indentLevel++;
//                 boundsWeight = EditorGUILayout.Slider("Bounds Weight", boundsWeight, 0.1f, 1.0f);
//                 vertexCountWeight = EditorGUILayout.Slider("Vertex Count Weight", vertexCountWeight, 0.1f, 1.0f);
//                 triangleCountWeight = EditorGUILayout.Slider("Triangle Count Weight", triangleCountWeight, 0.1f, 1.0f);
//                 
//                 // Normalize weights
//                 float sum = boundsWeight + vertexCountWeight + triangleCountWeight;
//                 boundsWeight /= sum;
//                 vertexCountWeight /= sum;
//                 triangleCountWeight /= sum;
//                 
//                 EditorGUILayout.LabelField($"Normalized weights: {boundsWeight:F2}, {vertexCountWeight:F2}, {triangleCountWeight:F2}");
//                 EditorGUI.indentLevel--;
//             }
//             
//             EditorGUILayout.Space();
//             
//             EditorGUILayout.LabelField("Collider Options", EditorStyles.boldLabel);
//             addMeshCollider = EditorGUILayout.Toggle("Add Mesh Collider", addMeshCollider);
//             addBoxCollider = EditorGUILayout.Toggle("Add Box Collider", addBoxCollider);
//             addSphereCollider = EditorGUILayout.Toggle("Add Sphere Collider", addSphereCollider);
//             addCapsuleCollider = EditorGUILayout.Toggle("Add Capsule Collider", addCapsuleCollider);
//             
//             EditorGUILayout.Space();
//             
//             EditorGUILayout.LabelField("Replacement Options", EditorStyles.boldLabel);
//             preserveMaterials = EditorGUILayout.Toggle("Preserve Materials", preserveMaterials);
//             preserveTransform = EditorGUILayout.Toggle("Preserve Transform", preserveTransform);
//             autoRename = EditorGUILayout.Toggle("Auto Rename Replaced Objects", autoRename);
//             if (autoRename)
//             {
//                 renamePrefix = EditorGUILayout.TextField("Rename Prefix", renamePrefix);
//             }
//             
//             EditorGUI.indentLevel--;
//         }
//         
//         EditorGUILayout.Space();
//         
//         // Check if meshes have been scanned
//         if (meshGroups.Count == 0)
//         {
//             EditorGUILayout.HelpBox("No meshes found. Click 'Scan Scene Meshes' to begin.", MessageType.Info);
//             return;
//         }
//         
//         // Filter field
//         searchFilter = EditorGUILayout.TextField("Filter Groups", searchFilter);
//         
//         EditorGUILayout.Space();
//         EditorGUILayout.LabelField($"Found {meshGroups.Count} mesh groups", EditorStyles.boldLabel);
//         
//         // Display mesh groups
//         scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
//         
//         for (int i = 0; i < meshGroups.Count; i++)
//         {
//             MeshGroup group = meshGroups[i];
//             
//             // Skip if filtered out
//             if (!string.IsNullOrEmpty(searchFilter) && !group.groupName.ToLower().Contains(searchFilter.ToLower()))
//                 continue;
//             
//             EditorGUILayout.BeginVertical(GUI.skin.box);
//             
//             // Group header
//             EditorGUILayout.BeginHorizontal();
//             group.expanded = EditorGUILayout.Foldout(group.expanded, $"{group.groupName} ({group.meshes.Count} meshes)", true);
//             
//             // Exclude from replacement checkbox
//             group.excludeFromReplacement = EditorGUILayout.Toggle("Exclude", group.excludeFromReplacement, GUILayout.Width(70));
//             
//             // Replace button
//             GUI.enabled = !group.excludeFromReplacement && group.meshes.Count > 1;
//             if (GUILayout.Button("Replace All", GUILayout.Width(100)))
//             {
//                 ReplaceGroupMeshes(group);
//             }
//             GUI.enabled = true;
//             
//             EditorGUILayout.EndHorizontal();
//             
//             // Group contents
//             if (group.expanded)
//             {
//                 EditorGUI.indentLevel++;
//                 
//                 // Display mesh selection dropdown for replacement
//                 string[] meshNames = group.meshes.Select(m => m.name).ToArray();
//                 group.selectedReplaceIndex = EditorGUILayout.Popup("Replace with", group.selectedReplaceIndex, meshNames);
//                 
//                 EditorGUILayout.Space();
//                 
//                 // Display meshes in this group
//                 EditorGUILayout.LabelField("Meshes in this group:", EditorStyles.boldLabel);
//                 for (int j = 0; j < group.meshes.Count; j++)
//                 {
//                     MeshInfo meshInfo = group.meshes[j];
//                     
//                     EditorGUILayout.BeginHorizontal();
//                     EditorGUI.indentLevel++;
//                     
//                     // Color the selected replacement mesh differently
//                     if (j == group.selectedReplaceIndex)
//                     {
//                         GUI.color = new Color(0.7f, 1f, 0.7f);
//                     }
//                     
//                     if (GUILayout.Button("Select", GUILayout.Width(60)))
//                     {
//                         Selection.activeGameObject = meshInfo.gameObject;
//                         SceneView.FrameLastActiveSceneView();
//                     }
//                     
//                     EditorGUILayout.LabelField(meshInfo.name);
//                     
//                     if (GUILayout.Button("Set as Replace Target", GUILayout.Width(150)))
//                     {
//                         group.selectedReplaceIndex = j;
//                     }
//                     
//                     GUI.color = Color.white;
//                     EditorGUI.indentLevel--;
//                     EditorGUILayout.EndHorizontal();
//                     
//                     // Show mesh details
//                     EditorGUI.indentLevel += 2;
//                     EditorGUILayout.LabelField($"Vertices: {meshInfo.vertexCount}, Triangles: {meshInfo.triangleCount}");
//                     EditorGUILayout.LabelField($"Bounds: {meshInfo.boundsSize}, Center: {meshInfo.boundsCenter}");
//                     EditorGUI.indentLevel -= 2;
//                 }
//                 
//                 EditorGUI.indentLevel--;
//             }
//             
//             EditorGUILayout.EndVertical();
//             EditorGUILayout.Space();
//         }
//         
//         EditorGUILayout.EndScrollView();
//     }
//
//     private void ScanMeshes()
//     {
//         // Clear existing data
//         ClearAll();
//
//         // Find all MeshFilters in the scene
//         MeshFilter[] meshFilters = FindObjectsOfType<MeshFilter>();
//         
//         // Process all meshes
//         foreach (MeshFilter filter in meshFilters)
//         {
//             if (filter.sharedMesh != null)
//             {
//                 Mesh mesh = filter.sharedMesh;
//                 
//                 MeshInfo info = new MeshInfo
//                 {
//                     name = filter.gameObject.name,
//                     mesh = mesh,
//                     gameObject = filter.gameObject,
//                     boundsSize = mesh.bounds.size,
//                     boundsCenter = mesh.bounds.center,
//                     vertexCount = mesh.vertexCount,
//                     triangleCount = mesh.triangles.Length / 3
//                 };
//                 
//                 allMeshes.Add(info);
//             }
//         }
//         
//         // Also find SkinnedMeshRenderers
//         SkinnedMeshRenderer[] skinnedMeshes = FindObjectsOfType<SkinnedMeshRenderer>();
//         foreach (SkinnedMeshRenderer smr in skinnedMeshes)
//         {
//             if (smr.sharedMesh != null)
//             {
//                 Mesh mesh = smr.sharedMesh;
//                 
//                 MeshInfo info = new MeshInfo
//                 {
//                     name = smr.gameObject.name,
//                     mesh = mesh,
//                     gameObject = smr.gameObject,
//                     boundsSize = mesh.bounds.size,
//                     boundsCenter = mesh.bounds.center,
//                     vertexCount = mesh.vertexCount,
//                     triangleCount = mesh.triangles.Length / 3
//                 };
//                 
//                 allMeshes.Add(info);
//             }
//         }
//         
//         // Group similar meshes
//         GroupSimilarMeshes();
//         
//         Debug.Log($"Found {allMeshes.Count} meshes in scene, grouped into {meshGroups.Count} groups");
//     }
//
//     private void GroupSimilarMeshes()
//     {
//         // Create a copy of meshes to process
//         List<MeshInfo> meshesToProcess = new List<MeshInfo>(allMeshes);
//         
//         int groupIndex = 0;
//         
//         // Process all meshes
//         while (meshesToProcess.Count > 0)
//         {
//             MeshInfo currentMesh = meshesToProcess[0];
//             meshesToProcess.RemoveAt(0);
//             
//             // Create a new group for this mesh
//             MeshGroup newGroup = new MeshGroup
//             {
//                 groupName = $"Mesh_{groupIndex}",
//                 meshes = new List<MeshInfo> { currentMesh }
//             };
//             
//             // Find similar meshes to add to this group
//             for (int i = meshesToProcess.Count - 1; i >= 0; i--)
//             {
//                 MeshInfo otherMesh = meshesToProcess[i];
//                 float similarity = CalculateMeshSimilarity(currentMesh, otherMesh);
//                 
//                 if (similarity >= similarityThreshold)
//                 {
//                     newGroup.meshes.Add(otherMesh);
//                     meshesToProcess.RemoveAt(i);
//                 }
//             }
//             
//             // Add the group to our list
//             meshGroups.Add(newGroup);
//             groupIndex++;
//         }
//         
//         // Sort groups by size (largest first)
//         meshGroups = meshGroups.OrderByDescending(g => g.meshes.Count).ToList();
//         
//         // Rename groups based on the mesh names if they're similar
//         for (int i = 0; i < meshGroups.Count; i++)
//         {
//             MeshGroup group = meshGroups[i];
//             
//             // Try to find a common prefix among mesh names
//             string commonPrefix = FindCommonPrefix(group.meshes.Select(m => m.name).ToList());
//             if (commonPrefix.Length > 3)  // Only use if meaningful
//             {
//                 group.groupName = commonPrefix.TrimEnd('_', ' ');
//             }
//             else
//             {
//                 // Otherwise, use generic name with index
//                 group.groupName = $"Mesh_{i}";
//             }
//         }
//     }
//
//     private float CalculateMeshSimilarity(MeshInfo mesh1, MeshInfo mesh2)
//     {
//         // Calculate bounds similarity
//         float boundsSizeSimilarity = CompareBounds(mesh1.boundsSize, mesh2.boundsSize);
//         float boundsCenterSimilarity = CompareBounds(mesh1.boundsCenter, mesh2.boundsCenter);
//         float boundsSimularity = (boundsSizeSimilarity + boundsCenterSimilarity) / 2;
//         
//         // Calculate vertex count similarity
//         float vertexCountRatio = Mathf.Min(mesh1.vertexCount, mesh2.vertexCount) / (float)Mathf.Max(mesh1.vertexCount, mesh2.vertexCount);
//         
//         // Calculate triangle count similarity
//         float triangleCountRatio = Mathf.Min(mesh1.triangleCount, mesh2.triangleCount) / (float)Mathf.Max(mesh1.triangleCount, mesh2.triangleCount);
//         
//         // Weighted sum of all similarities
//         float similarity = 
//             (boundsSimularity * boundsWeight) + 
//             (vertexCountRatio * vertexCountWeight) + 
//             (triangleCountRatio * triangleCountWeight);
//
//         return similarity;
//     }
//
//     private float CompareBounds(Vector3 bounds1, Vector3 bounds2)
//     {
//         // Calculate ratio of each dimension
//         float xRatio = Mathf.Min(bounds1.x, bounds2.x) / Mathf.Max(bounds1.x, bounds2.x);
//         float yRatio = Mathf.Min(bounds1.y, bounds2.y) / Mathf.Max(bounds1.y, bounds2.y);
//         float zRatio = Mathf.Min(bounds1.z, bounds2.z) / Mathf.Max(bounds1.z, bounds2.z);
//         
//         // Handle cases where dimensions are very small
//         if (float.IsNaN(xRatio)) xRatio = 1f;
//         if (float.IsNaN(yRatio)) yRatio = 1f;
//         if (float.IsNaN(zRatio)) zRatio = 1f;
//         
//         // Average the ratios
//         return (xRatio + yRatio + zRatio) / 3f;
//     }
//
//     private string FindCommonPrefix(List<string> strings)
//     {
//         if (strings == null || strings.Count == 0)
//             return string.Empty;
//             
//         if (strings.Count == 1)
//             return strings[0];
//             
//         int prefixLength = 0;
//         string firstString = strings[0];
//         
//         while (prefixLength < firstString.Length)
//         {
//             char currentChar = firstString[prefixLength];
//             
//             for (int i = 1; i < strings.Count; i++)
//             {
//                 string otherString = strings[i];
//                 
//                 // If we're beyond the end of any string or characters don't match
//                 if (prefixLength >= otherString.Length || otherString[prefixLength] != currentChar)
//                 {
//                     return firstString.Substring(0, prefixLength);
//                 }
//             }
//             
//             prefixLength++;
//         }
//         
//         return firstString.Substring(0, prefixLength);
//     }
//
//     private void ReplaceGroupMeshes(MeshGroup group)
//     {
//         if (group.meshes.Count <= 1 || group.excludeFromReplacement)
//             return;
//             
//         MeshInfo replacementMesh = group.meshes[group.selectedReplaceIndex];
//         
//         // Ask for confirmation
//         if (!EditorUtility.DisplayDialog("Replace Meshes", 
//             $"Replace {group.meshes.Count - 1} meshes with '{replacementMesh.name}'?", 
//             "Replace", "Cancel"))
//         {
//             return;
//         }
//         
//         Undo.RecordObjects(group.meshes.Select(m => m.gameObject).ToArray(), "Replace Meshes");
//         
//         int replacedCount = 0;
//         
//         // Process each mesh except the replacement one
//         for (int i = 0; i < group.meshes.Count; i++)
//         {
//             if (i == group.selectedReplaceIndex)
//                 continue;
//                 
//             MeshInfo meshToReplace = group.meshes[i];
//             GameObject obj = meshToReplace.gameObject;
//             
//             // Replace mesh in MeshFilter
//             MeshFilter filter = obj.GetComponent<MeshFilter>();
//             if (filter != null)
//             {
//                 filter.sharedMesh = replacementMesh.mesh;
//             }
//             
//             // Replace mesh in SkinnedMeshRenderer
//             SkinnedMeshRenderer smr = obj.GetComponent<SkinnedMeshRenderer>();
//             if (smr != null)
//             {
//                 smr.sharedMesh = replacementMesh.mesh;
//             }
//             
//             // Handle colliders if needed
//             HandleColliders(obj);
//             
//             // Rename if needed
//             if (autoRename)
//             {
//                 obj.name = renamePrefix + replacementMesh.name;
//             }
//             
//             replacedCount++;
//         }
//         
//         Debug.Log($"Replaced {replacedCount} meshes with '{replacementMesh.name}'");
//     }
//
//     private void HandleColliders(GameObject obj)
//     {
//         if (addMeshCollider)
//         {
//             MeshCollider collider = obj.GetComponent<MeshCollider>();
//             if (collider == null)
//             {
//                 collider = obj.AddComponent<MeshCollider>();
//             }
//             collider.convex = false;
//         }
//         
//         if (addBoxCollider)
//         {
//             BoxCollider collider = obj.GetComponent<BoxCollider>();
//             if (collider == null)
//             {
//                 obj.AddComponent<BoxCollider>();
//             }
//         }
//         
//         if (addSphereCollider)
//         {
//             SphereCollider collider = obj.GetComponent<SphereCollider>();
//             if (collider == null)
//             {
//                 obj.AddComponent<SphereCollider>();
//             }
//         }
//         
//         if (addCapsuleCollider)
//         {
//             CapsuleCollider collider = obj.GetComponent<CapsuleCollider>();
//             if (collider == null)
//             {
//                 obj.AddComponent<CapsuleCollider>();
//             }
//         }
//     }
//
//     private void ClearAll()
//     {
//         meshGroups.Clear();
//         allMeshes.Clear();
//     }
// }