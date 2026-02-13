#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections;

public class ComponentsCopier
{

    static Component[] copiedComponents;

    [MenuItem("GameObject/Copy all components %&C")]
    static void Copy()
    {
        if (UnityEditor.Selection.activeGameObject == null)
            return;

        copiedComponents = UnityEditor.Selection.activeGameObject.GetComponents<Component>();
    }

    [MenuItem("GameObject/Paste all components %&P")]
    static void Paste()
    {
        if (copiedComponents == null)
        {
            Debug.LogError("Nothing is copied!");
            return;
        }

        foreach (var targetGameObject in UnityEditor.Selection.gameObjects)
        {
            if (!targetGameObject)
                continue;

            Undo.RegisterCompleteObjectUndo(targetGameObject, targetGameObject.name + ": Paste All Components"); // sadly does not record PasteComponentValues, i guess

            foreach (var copiedComponent in copiedComponents)
            {
                if (!copiedComponent)
                    continue;

                // Skip specific components
                var type = copiedComponent.GetType();
                if (type == typeof(Transform) || type == typeof(MeshRenderer) || type == typeof(MeshFilter))
                    continue;

                UnityEditorInternal.ComponentUtility.CopyComponent(copiedComponent);

                var targetComponent = targetGameObject.GetComponent(type);

                if (targetComponent) // if gameObject already contains the component
                {
                    if (UnityEditorInternal.ComponentUtility.PasteComponentValues(targetComponent))
                    {
                        Debug.Log("Successfully pasted: " + type);
                    }
                    else
                    {
                        Debug.LogError("Failed to copy: " + type);
                    }
                }
                else // if gameObject does not contain the component
                {
                    if (UnityEditorInternal.ComponentUtility.PasteComponentAsNew(targetGameObject))
                    {
                        Debug.Log("Successfully pasted: " + type);
                    }
                    else
                    {
                        Debug.LogError("Failed to copy: " + type);
                    }
                }
            }
        }

        copiedComponents = null; // to prevent wrong pastes in future
    }

}
#endif
