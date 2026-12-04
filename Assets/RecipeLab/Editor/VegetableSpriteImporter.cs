using UnityEditor;
using UnityEngine;

namespace FantasyClinaryArk.EditorTools
{
    internal sealed class VegetableSpriteImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/RecipeLab/Resources/Vegetables/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.isReadable = true;
            importer.alphaIsTransparency = true;
        }
    }
}
