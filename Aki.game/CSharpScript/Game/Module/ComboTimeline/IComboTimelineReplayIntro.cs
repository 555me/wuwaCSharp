namespace CSharpScript.Game.Module.ComboTimeline;

public interface IComboTimelineReplayIntro
{
	bool IsDone { get; }

	void Begin();

	void Dispose();
}
