using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

[System.Serializable]
public class BoxColliderData
{
    public string gameObjectPath; // Đường dẫn đầy đủ đến GameObject
    public int colliderIndex; // Chỉ số của collider trong GameObject
    public Vector3 center;
    public Vector3 size;
    public bool isTrigger;
    public PhysicMaterial material; // Lưu material nếu có
}

[System.Serializable]
public class BoxColliderDataList
{
    public List<BoxColliderData> colliders = new List<BoxColliderData>();
}
#if UNITY_EDITOR

public class BoxColliderTransferTool : EditorWindow
{
    private string statusMessage = "";
    private bool showAdvancedOptions = false;
    private bool createMissingGameObjects = true;
    private bool overwriteExistingColliders = true;
    private bool maintainColliderCount = true;
    private bool includeInactive = true;
    private string searchFilter = "";
    private Vector2 scrollPosition;
    private List<bool> colliderSelections = new List<bool>();
    private BoxCollider[] allColliders;
    
    [MenuItem("Tools/BoxCollider Transfer Tool")]
    public static void ShowWindow()
    {
        GetWindow<BoxColliderTransferTool>("BoxCollider Transfer Tool");
    }

    private void OnEnable()
    {
        RefreshColliderList();
    }

    private void RefreshColliderList()
    {
        allColliders = FindObjectsOfType<BoxCollider>(includeInactive);
        colliderSelections = new List<bool>();
        for (int i = 0; i < allColliders.Length; i++)
        {
            colliderSelections.Add(true);
        }
    }

    private void OnGUI()
    {
        GUILayout.Label("BoxCollider Transfer Tool", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        // Tìm kiếm và lọc
        GUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Search:", GUILayout.Width(50));
        string newSearchFilter = EditorGUILayout.TextField(searchFilter);
        if (newSearchFilter != searchFilter)
        {
            searchFilter = newSearchFilter;
        }
        if (GUILayout.Button("Refresh", GUILayout.Width(70)))
        {
            RefreshColliderList();
        }
        GUILayout.EndHorizontal();

        includeInactive = EditorGUILayout.Toggle("Include Inactive Objects", includeInactive);

        // Tùy chọn nâng cao
        showAdvancedOptions = EditorGUILayout.Foldout(showAdvancedOptions, "Advanced Options");
        if (showAdvancedOptions)
        {
            EditorGUI.indentLevel++;
            createMissingGameObjects = EditorGUILayout.Toggle("Create Missing GameObjects", createMissingGameObjects);
            overwriteExistingColliders = EditorGUILayout.Toggle("Overwrite Existing Colliders", overwriteExistingColliders);
            maintainColliderCount = EditorGUILayout.Toggle("Maintain Collider Count", maintainColliderCount);
            EditorGUI.indentLevel--;
        }

        EditorGUILayout.Space();

        // Danh sách collider
        GUILayout.Label("BoxColliders in Scene:", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Select All"))
        {
            for (int i = 0; i < colliderSelections.Count; i++)
            {
                colliderSelections[i] = true;
            }
        }
        if (GUILayout.Button("Deselect All"))
        {
            for (int i = 0; i < colliderSelections.Count; i++)
            {
                colliderSelections[i] = false;
            }
        }
        EditorGUILayout.EndHorizontal();

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.Height(300));
        
        if (allColliders != null && allColliders.Length > 0)
        {
            for (int i = 0; i < allColliders.Length; i++)
            {
                if (allColliders[i] == null) continue;
                
                GameObject go = allColliders[i].gameObject;
                string path = GetGameObjectPath(go);
                
                if (string.IsNullOrEmpty(searchFilter) || path.ToLower().Contains(searchFilter.ToLower()))
                {
                    BoxCollider[] colliders = go.GetComponents<BoxCollider>();
                    int colliderIndex = System.Array.IndexOf(colliders, allColliders[i]);
                    
                    EditorGUILayout.BeginHorizontal();
                    colliderSelections[i] = EditorGUILayout.Toggle(colliderSelections[i], GUILayout.Width(20));
                    
                    GUI.enabled = false;
                    EditorGUILayout.ObjectField(allColliders[i], typeof(BoxCollider), true);
                    GUI.enabled = true;
                    
                    EditorGUILayout.LabelField($"Index: {colliderIndex}", GUILayout.Width(70));
                    EditorGUILayout.EndHorizontal();
                }
            }
        }
        else
        {
            EditorGUILayout.LabelField("No BoxColliders found in the scene.");
        }
        
        EditorGUILayout.EndScrollView();

        GUILayout.Space(10);

        // Export button
        if (GUILayout.Button("Export Selected BoxColliders"))
        {
            ExportSelectedBoxColliders();
        }

        // Import button
        if (GUILayout.Button("Import BoxColliders"))
        {
            ImportBoxColliders();
        }

        // Status message
        EditorGUILayout.Space();
        EditorGUILayout.HelpBox(statusMessage, MessageType.Info);
    }

    private string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        Transform parent = obj.transform.parent;
        
        while (parent != null)
        {
            path = parent.name + "/" + path;
            parent = parent.parent;
        }
        
        return path;
    }

    private GameObject FindGameObjectByPath(string path)
    {
        string[] pathParts = path.Split('/');
        
        // Find all root GameObjects
        GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        
        foreach (GameObject root in roots)
        {
            if (root.name == pathParts[0])
            {
                // Found the root, now traverse down the hierarchy
                Transform current = root.transform;
                bool found = true;
                
                for (int i = 1; i < pathParts.Length; i++)
                {
                    found = false;
                    for (int c = 0; c < current.childCount; c++)
                    {
                        if (current.GetChild(c).name == pathParts[i])
                        {
                            current = current.GetChild(c);
                            found = true;
                            break;
                        }
                    }
                    
                    if (!found) break;
                }
                
                if (found) return current.gameObject;
            }
        }
        
        return null;
    }

    private void ExportSelectedBoxColliders()
    {
        BoxColliderDataList dataList = new BoxColliderDataList();
        int selectedCount = 0;
        
        for (int i = 0; i < allColliders.Length; i++)
        {
            if (colliderSelections[i] && allColliders[i] != null)
            {
                BoxCollider collider = allColliders[i];
                GameObject go = collider.gameObject;
                
                // Xác định chỉ số của collider này trên GameObject
                BoxCollider[] colliders = go.GetComponents<BoxCollider>();
                int colliderIndex = System.Array.IndexOf(colliders, collider);
                
                BoxColliderData data = new BoxColliderData
                {
                    gameObjectPath = GetGameObjectPath(go),
                    colliderIndex = colliderIndex,
                    center = collider.center,
                    size = collider.size,
                    isTrigger = collider.isTrigger,
                    material = collider.sharedMaterial
                };
                
                dataList.colliders.Add(data);
                selectedCount++;
            }
        }

        if (selectedCount > 0)
        {
            string json = JsonUtility.ToJson(dataList, true);
            string path = EditorUtility.SaveFilePanel("Save BoxCollider Data", "", "box_colliders_data.json", "json");
            
            if (!string.IsNullOrEmpty(path))
            {
                File.WriteAllText(path, json);
                statusMessage = $"✅ Exported {selectedCount} BoxColliders to {path}";
            }
            else
            {
                statusMessage = "❌ Export canceled or invalid path.";
            }
        }
        else
        {
            statusMessage = "No BoxColliders selected for export.";
        }

        Repaint();
    }

    private void ImportBoxColliders()
    {
        string path = EditorUtility.OpenFilePanel("Import BoxCollider Data", "", "json");
        
        if (string.IsNullOrEmpty(path))
        {
            statusMessage = "❌ Import canceled or invalid path.";
            Repaint();
            return;
        }
        
        string json = File.ReadAllText(path);
        BoxColliderDataList dataList = JsonUtility.FromJson<BoxColliderDataList>(json);
        
        int appliedCount = 0;
        int createdCount = 0;
        int errorCount = 0;
        
        Undo.SetCurrentGroupName("Import BoxColliders");
        int undoGroupIndex = Undo.GetCurrentGroup();
        
        foreach (BoxColliderData data in dataList.colliders)
        {
            GameObject targetGO = FindGameObjectByPath(data.gameObjectPath);
            
            if (targetGO == null && createMissingGameObjects)
            {
                targetGO = CreateGameObjectHierarchy(data.gameObjectPath);
                createdCount++;
            }
            
            if (targetGO != null)
            {
                BoxCollider[] existingColliders = targetGO.GetComponents<BoxCollider>();
                
                // Trường hợp: Không có đủ colliders hoặc colliderIndex nằm ngoài phạm vi
                if (data.colliderIndex >= existingColliders.Length)
                {
                    // Tạo thêm collider mới nếu cần
                    if (overwriteExistingColliders || maintainColliderCount)
                    {
                        BoxCollider newCollider = Undo.AddComponent<BoxCollider>(targetGO);
                        ApplyColliderData(newCollider, data);
                        appliedCount++;
                    }
                }
                else
                {
                    // Ghi đè lên collider hiện có
                    BoxCollider existingCollider = existingColliders[data.colliderIndex];
                    Undo.RecordObject(existingCollider, "Modify BoxCollider");
                    ApplyColliderData(existingCollider, data);
                    appliedCount++;
                }
            }
            else
            {
                errorCount++;
            }
        }
        
        Undo.CollapseUndoOperations(undoGroupIndex);
        
        statusMessage = $"✅ Imported {dataList.colliders.Count} BoxColliders from {path}\n" +
                       $"   - Applied: {appliedCount}, Created: {createdCount}, Errors: {errorCount}";
        
        RefreshColliderList();
        Repaint();
    }

    private GameObject CreateGameObjectHierarchy(string path)
    {
        string[] pathParts = path.Split('/');
        GameObject parent = null;
        GameObject current = null;
        
        // Xử lý từng phần của đường dẫn
        for (int i = 0; i < pathParts.Length; i++)
        {
            string pathPart = pathParts[i];
            
            if (i == 0)
            {
                // Root GameObject
                GameObject existingRoot = GameObject.Find(pathPart);
                if (existingRoot != null)
                {
                    current = existingRoot;
                }
                else
                {
                    current = new GameObject(pathPart);
                    Undo.RegisterCreatedObjectUndo(current, "Create GameObject");
                }
            }
            else
            {
                // Child GameObjects
                Transform child = parent.transform.Find(pathPart);
                if (child != null)
                {
                    current = child.gameObject;
                }
                else
                {
                    current = new GameObject(pathPart);
                    Undo.RegisterCreatedObjectUndo(current, "Create GameObject");
                    current.transform.parent = parent.transform;
                }
            }
            
            parent = current;
        }
        
        return current;
    }

    private void ApplyColliderData(BoxCollider collider, BoxColliderData data)
    {
        collider.center = data.center;
        collider.size = data.size;
        collider.isTrigger = data.isTrigger;
        collider.sharedMaterial = data.material;
    }
}
#endif
