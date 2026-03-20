#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Linq;

public class RecalculateBindPoses : EditorWindow
{
    [MenuItem("Tools/Fix Skinned Mesh Bind Poses")]
    static void ShowWindow()
    {
        GetWindow<RecalculateBindPoses>("Fix Bind Poses");
    }

    SkinnedMeshRenderer sourceMesh;   // mesh nhỏ (bị kéo giãn)
    SkinnedMeshRenderer targetSkeleton; // skeleton lớn (đích)

    void OnGUI()
    {
        GUILayout.Label("Mesh bị kéo giãn (source)", EditorStyles.boldLabel);
        sourceMesh = (SkinnedMeshRenderer)EditorGUILayout.ObjectField(
            sourceMesh, typeof(SkinnedMeshRenderer), true);

        GUILayout.Label("Skeleton đích (target)", EditorStyles.boldLabel);
        targetSkeleton = (SkinnedMeshRenderer)EditorGUILayout.ObjectField(
            targetSkeleton, typeof(SkinnedMeshRenderer), true);

        if (GUILayout.Button("Fix Bind Poses") && Validate())
            FixBindPoses();
    }

    bool Validate()
    {
        if (!sourceMesh || !targetSkeleton)
        {
            Debug.LogError("Cần chọn đủ 2 SkinnedMeshRenderer.");
            return false;
        }
        return true;
    }

    void FixBindPoses()
    {
        // Tạo bản sao mesh để không đụng asset gốc
        Mesh originalMesh = sourceMesh.sharedMesh;
        Mesh newMesh = Object.Instantiate(originalMesh);
        newMesh.name = originalMesh.name + "_fixedBindPoses";

        Transform[] targetBones = targetSkeleton.bones;
        Transform[] sourceBones = sourceMesh.bones;

        // Map tên bone → Transform trong skeleton đích
        var boneMap = targetBones.ToDictionary(b => b.name, b => b);

        // Bone array mới (trỏ sang skeleton đích theo tên)
        Transform[] newBones = new Transform[sourceBones.Length];

        for (int i = 0; i < sourceBones.Length; i++)
        {
            string boneName = sourceBones[i].name;
            if (!boneMap.TryGetValue(boneName, out newBones[i]))
            {
                Debug.LogError($"Không tìm thấy bone '{boneName}' trong skeleton đích!");
                return;
            }
        }

        // Tính bindposes mới:
        // bindpose[i] = bone[i].worldToLocalMatrix * meshRoot.localToWorldMatrix
        // (nghĩa là: vị trí mesh trong không gian world, nhìn từ góc bone)
        Transform meshRootTransform = sourceMesh.transform;
        Matrix4x4[] newBindPoses = new Matrix4x4[newBones.Length];

        for (int i = 0; i < newBones.Length; i++)
        {
            newBindPoses[i] = newBones[i].worldToLocalMatrix
                              * meshRootTransform.localToWorldMatrix;
        }

        newMesh.bindposes = newBindPoses;

        // Lưu mesh mới
        string path = $"Assets/{newMesh.name}.asset";
        AssetDatabase.CreateAsset(newMesh, path);
        AssetDatabase.SaveAssets();

        // Gán mesh + bones mới vào renderer
        sourceMesh.sharedMesh = newMesh;
        sourceMesh.bones = newBones;
        sourceMesh.rootBone = targetSkeleton.rootBone;

        Debug.Log($"Fix xong. Mesh mới lưu tại: {path}");
    }
}
#endif