using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;

public class MowingInstanceDungeonViewModel : InstanceDungeonViewModelBase
{
	protected override bool OnCheckNeedOnTimer(int instanceId)
	{
		ActivityMowingData mowingActivityData = ActivityMowingController.Instance.GetMowingActivityData();
		if (mowingActivityData == null)
		{
			return false;
		}
		return !mowingActivityData.GetActivityLevelUnlockState(instanceId);
	}

	protected override void OnTimerRefreshFunction(float delta)
	{
		View.RefreshMowingInstance();
	}
}
