public class BattlePassBackgroundPanelParam
{
	public bool IsRewardPanel;

	public WeaponSkeletalObserverHandles? WeaponObservers;

	public BattlePassBackgroundPanelParam(bool isRewardPanel = false, WeaponSkeletalObserverHandles? weaponObservers = null)
	{
		IsRewardPanel = isRewardPanel;
		WeaponObservers = weaponObservers;
	}
}
