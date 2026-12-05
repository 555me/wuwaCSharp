using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class CheckWheelTowerCanShowHandler : CheckDungeonTypeCanShowHandlerBase
{
	public override bool CheckCanShow()
	{
		WheelTowerData activityData = WheelTowerModel.Instance.ActivityData;
		if (activityData == null || !activityData.IsUnLock() || !activityData.IsInCycle())
		{
			return false;
		}
		return true;
	}
}
