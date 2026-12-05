namespace CSharpScript.Game.Module.VisualNovel;

public readonly struct VisualNovelCharacterResource
{
	public string AtlasPath { get; }

	public string SkeletonDataPath { get; }

	public string TexturePath { get; }

	public VisualNovelTransform? PortraitTransform { get; }

	public VisualNovelCharacterResource(string atlasPath, string skeletonDataPath, string texturePath, VisualNovelTransform? portraitTransform)
	{
		AtlasPath = atlasPath;
		SkeletonDataPath = skeletonDataPath;
		TexturePath = texturePath;
		PortraitTransform = portraitTransform;
	}
}
