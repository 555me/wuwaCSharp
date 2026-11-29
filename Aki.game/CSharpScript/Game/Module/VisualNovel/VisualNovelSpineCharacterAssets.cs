using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelSpineCharacterAssets
{
	public USpineAtlasAsset Atlas { get; }

	public USpineSkeletonDataAsset SkeletonData { get; }

	public VisualNovelTransform? PortraitTransform { get; }

	public VisualNovelSpineCharacterAssets(USpineAtlasAsset atlas, USpineSkeletonDataAsset skeletonData, VisualNovelTransform? portraitTransform)
	{
		Atlas = atlas;
		SkeletonData = skeletonData;
		PortraitTransform = portraitTransform;
	}
}
