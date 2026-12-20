using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public readonly struct DartsBubbleDisplayData(string text, UTexture? portrait)
{
	public string Text { get; } = text;

	public UTexture? Portrait { get; } = portrait;
}
