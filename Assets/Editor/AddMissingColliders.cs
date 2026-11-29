using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Menú: Tools → Añadir colliders que faltan
// Pone un MeshCollider a todo objeto con malla que no tenga collider,
// en los prefabs de Assets/Prefabs y en la escena abierta.
public static class AddMissingColliders
{
    [MenuItem("Tools/Añadir colliders que faltan")]
    static void Run()
    {
        int total = 0;

        // 1. Prefabs (Pasillo, EsquinaPasillo...)
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var root = PrefabUtility.LoadPrefabContents(path);
            int n = Fix(root, false, false);
            if (n > 0)
            {
                PrefabUtility.SaveAsPrefabAsset(root, path);
                Debug.Log($"{path}: {n} colliders añadidos");
            }
            PrefabUtility.UnloadPrefabContents(root);
            total += n;
        }

        // 2. Objetos sueltos de la escena
        var scene = SceneManager.GetActiveScene();
        int enEscena = 0;
        foreach (var root in scene.GetRootGameObjects())
            enEscena += Fix(root, true, true);
        if (enEscena > 0) EditorSceneManager.MarkSceneDirty(scene);
        total += enEscena;

        Debug.Log($"Listo: {total} colliders añadidos ({enEscena} en la escena). Guarda la escena con Ctrl+S.");
    }

    static int Fix(GameObject root, bool saltarInstancias, bool conUndo)
    {
        int n = 0;
        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
        {
            var go = mf.gameObject;
            if (mf.sharedMesh == null) continue;
            if (go.GetComponent<Collider>() != null) continue;
            if (go.GetComponentInParent<Rigidbody>(true) != null) continue; // el jugador no
            if (saltarInstancias && PrefabUtility.IsPartOfPrefabInstance(go)) continue; // ya arreglado en su prefab

            var col = conUndo ? Undo.AddComponent<MeshCollider>(go) : go.AddComponent<MeshCollider>();
            col.sharedMesh = mf.sharedMesh;
            n++;
        }
        return n;
    }
}
