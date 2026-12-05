namespace CSharpScript.Game.Module.ComboTimeline.Entry;

public class ComboTimelineReplayContext : IComboTimelineReplayContext
{
	private int CurrentFrameValue;

	public int? GetMainControlEntityId()
	{
		return ((ObjectBase)(SceneTeamModel.Instance?.GetCurrentEntity?.Entity?)).Id;
	}

	public Entity? GetMainControlEntity()
	{
		return (Entity?)(object)SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
	}

	public int GetCurrentFrame()
	{
		return CurrentFrameValue;
	}

	public void SetCurrentFrame(int frame)
	{
		CurrentFrameValue = frame;
	}
}
