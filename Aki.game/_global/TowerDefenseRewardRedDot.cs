using CSharpScript.Game.Common.Event;

public class TowerDefenseRewardRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, OnRefreshCommonActivityRewardPopUpView);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<IActivityRewardViewData>(EEventName.RefreshCommonActivityRewardPopUpView, OnRefreshCommonActivityRewardPopUpView);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return TowerDefenseController.Instance.CheckHasReward();
	}

	private void OnRefreshCommonActivityRewardPopUpView(IActivityRewardViewData data)
	{
		EventCheck();
	}
}
