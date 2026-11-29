using UnrealEngine;

namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelCgImageAssets
{
	public string Level { get; }

	public UTexture Texture { get; }

	public VisualNovelCgImageAssets(string level, UTexture texture)
	{
		Level = level;
		Texture = texture;
	}
}
