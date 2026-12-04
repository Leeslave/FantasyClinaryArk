using UnityEditor;
using UnityEngine;

namespace FantasyClinaryArk.EditorTools
{
    internal sealed class ScenarioStageImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/RecipeLab/Resources/ScenarioStages/")) return;
            var i = (TextureImporter)assetImporter;
            i.textureType = TextureImporterType.Default; i.textureShape = TextureImporterShape.Texture2D;
            i.filterMode = FilterMode.Point;
            i.textureCompression = TextureImporterCompression.Uncompressed; i.mipmapEnabled = false;
            i.npotScale = TextureImporterNPOTScale.None; i.isReadable = true; i.alphaIsTransparency = true;
        }
    }
}
