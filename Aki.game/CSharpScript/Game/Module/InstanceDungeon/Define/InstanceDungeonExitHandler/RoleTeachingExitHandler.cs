using CSharpScript.Game.Module.ComboTimeline;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class RoleTeachingExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		if (ComboTimelineReplayController.IsReplaying)
		{
			return true;
		}
		return AdventureGuideController.Instance.CanOpenTeachingPopup();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		if (ComboTimelineReplayController.IsReplaying)
		{
			ComboTimelineReplayController.RequestSkip();
		}
		else
		{
			AdventureGuideController.Instance.OpenTeachingPopup(data);
		}
	}
}
