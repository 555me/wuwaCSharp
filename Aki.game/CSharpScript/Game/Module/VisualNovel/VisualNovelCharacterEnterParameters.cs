namespace CSharpScript.Game.Module.VisualNovel;

public readonly struct VisualNovelCharacterEnterParameters
{
	public VisualNovelCharacterState State { get; }

	public float Duration { get; }

	public VisualNovelCharacterEnterParameters(VisualNovelCharacterState state, float duration)
	{
		State = state;
		Duration = duration;
	}
}
