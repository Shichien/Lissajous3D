#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class NormalizeSceneRotationsOnLoad
{
    static NormalizeSceneRotationsOnLoad()
    {
        EditorSceneManager.sceneOpened += OnSceneOpened;
    }

    private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
    {
        bool changed = false;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (NormalizeTransformTree(root.transform))
            {
                changed = true;
            }
        }

        if (!changed)
        {
            return;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Normalized scene rotations on load.");
    }

    private static bool NormalizeTransformTree(Transform current)
    {
        bool changed = NormalizeQuaternion(current);
        for (int i = 0; i < current.childCount; i++)
        {
            if (NormalizeTransformTree(current.GetChild(i)))
            {
                changed = true;
            }
        }

        return changed;
    }

    private static bool NormalizeQuaternion(Transform target)
    {
        Quaternion rotation = target.localRotation;
        float magnitude = Mathf.Sqrt(
            rotation.x * rotation.x +
            rotation.y * rotation.y +
            rotation.z * rotation.z +
            rotation.w * rotation.w);

        if (magnitude <= 0f)
        {
            target.localRotation = Quaternion.identity;
            EditorUtility.SetDirty(target);
            return true;
        }

        if (Mathf.Abs(1f - magnitude) < 0.0001f)
        {
            return false;
        }

        float inverseMagnitude = 1f / magnitude;
        target.localRotation = new Quaternion(
            rotation.x * inverseMagnitude,
            rotation.y * inverseMagnitude,
            rotation.z * inverseMagnitude,
            rotation.w * inverseMagnitude);
        EditorUtility.SetDirty(target);
        return true;
    }
}
#endif
