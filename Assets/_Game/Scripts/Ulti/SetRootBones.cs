using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class SetRootBones : MonoBehaviour
{
    public List<SkinnedMeshRenderer> skins = new List<SkinnedMeshRenderer>();
    public SkinnedMeshRenderer targets;

    public void SetRootBone()
    {
        if (targets == null)
        {
            Debug.LogError("Target SkinnedMeshRenderer chưa được gán!");
            return;
        }

        if (skins == null || skins.Count == 0)
        {
            Debug.LogError("Danh sách Skins trống!");
            return;
        }

        foreach (var skin in skins)
        {
            if (skin != null)
            {
                skin.rootBone = targets.rootBone;
                skin.bones = targets.bones;
            }
        }

        Debug.Log($"Đã set Root Bone cho {skins.Count} SkinnedMeshRenderer!");
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(SetRootBones))]
public class SetRootBonesEditor : Editor
{
    private SerializedProperty skinsProperty;
    private SerializedProperty targetsProperty;

    void OnEnable()
    {
        skinsProperty = serializedObject.FindProperty("skins");
        targetsProperty = serializedObject.FindProperty("targets");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SetRootBones script = (SetRootBones)target;

        GUIStyle headerStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("SET ROOT BONES TOOL", headerStyle);
        EditorGUILayout.Space(10);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Target (Nguồn)", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(targetsProperty, new GUIContent(""));
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(5);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Skins (Danh sách cần set)", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(skinsProperty, new GUIContent(""), true);
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(10);

        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("🔧 SET ROOT BONES", GUILayout.Height(40)))
        {
            script.SetRootBone();
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.Space(5);

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Hướng dẫn:", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("1. Kéo Target SkinnedMeshRenderer (nguồn)", EditorStyles.wordWrappedLabel);
        EditorGUILayout.LabelField("2. Thêm các Skins cần set vào list", EditorStyles.wordWrappedLabel);
        EditorGUILayout.LabelField("3. Nhấn nút 'SET ROOT BONES'", EditorStyles.wordWrappedLabel);
        EditorGUILayout.EndVertical();

        serializedObject.ApplyModifiedProperties();
    }
}
#endif