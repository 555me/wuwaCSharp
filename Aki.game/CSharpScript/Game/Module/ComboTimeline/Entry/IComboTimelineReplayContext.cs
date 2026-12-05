namespace CSharpScript.Game.Module.ComboTimeline.Entry;

public interface IComboTimelineReplayContext
{
	int? GetMainControlEntityId();

	Entity? GetMainControlEntity();

	int GetCurrentFrame();
}
