using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TrapDefense;

public class ActivityTrapDefenseData : ActivityBaseData
{
	public override bool GetExDataRedPointShowState()
	{
		RedDotBase redDot = RedDotModel.Instance.GetRedDot(ERedDotName.TrapDefense);
		if (redDot == null || !redDot.IsRedDotActive())
		{
			return TrapDefenseModel.Instance.RougeModeData.IsShowRougeModeTipsToActivity();
		}
		return true;
	}

	protected override void PhraseEx(ActivityData data)
	{
		TrapDefenseActivityInfo trapDefenseActivityInfo = data.TrapDefenseActivityInfo;
		if (trapDefenseActivityInfo != null)
		{
			TrapDefenseModel.Instance?.InitData(Id);
			TrapDefenseModel.Instance?.UpdateActivityData(trapDefenseActivityInfo);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseRougeModeOpen);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseLevelModeLevelReachOpenTime);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseRougeModeLevelReachOpenTime);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseBdBuffNewUnlock);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseTalentTree);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseLimitReward);
			EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseFixedReward);
			TrapDefenseController.Instance.IsActivityInited = true;
			TrapDefenseChallengeResultNotify resultNotifyCache = TrapDefenseController.Instance.ResultNotifyCache;
			if (resultNotifyCache != null)
			{
				TrapDefenseController.Instance.OpenDefenseChallengeResultView(resultNotifyCache, needShowViewAnim: true);
				TrapDefenseController.Instance.ResultNotifyCache = null;
			}
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		return TrapDefenseModel.Instance.RewardData.IsFixedRewardAllClaimed();
	}
}
