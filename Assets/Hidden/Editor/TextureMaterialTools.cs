using UnityEditor;
using UnityEngine;

public class TextureMaterialTools
{
    [MenuItem("Hidden/Create Materials For Textures")]
    static void CreateMaterias()
    {
        var saved = 0;

        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            Debug.LogError("URP Lit shader not found");
            return;
        }

        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Hidden/Textures" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var math_path = System.IO.Path.ChangeExtension(path, ".mat");

            if (AssetDatabase.LoadAssetAtPath<Material>(math_path))
            {
                continue;
            }

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            var mat = new Material(shader);
            mat.SetTexture("_BaseMap", tex);
            AssetDatabase.CreateAsset(mat, math_path);
            saved++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Saved: " + saved + " assets.");
    }
}
