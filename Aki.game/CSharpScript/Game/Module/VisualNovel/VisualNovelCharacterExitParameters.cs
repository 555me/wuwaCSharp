namespace CSharpScript.Game.Module.VisualNovel;

public readonly struct VisualNovelCharacterExitParameters
{
	public int CharacterId { get; }

	public float Duration { get; }

	public VisualNovelCharacterExitParameters(int characterId, float duration)
	{
		CharacterId = characterId;
		Duration = duration;
	}
}
