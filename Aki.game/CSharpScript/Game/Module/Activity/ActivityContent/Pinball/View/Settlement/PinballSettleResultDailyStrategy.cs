using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Reward;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class PinballSettleResultDailyStrategy : PinballSettleResultStrategyBase
{
	public override bool GetIsNeedRewardView()
	{
		return Context.GetOpenParam().IsWin;
	}

	public override bool GetIsNeedDialogView()
	{
		return !Context.GetOpenParam().IsWin;
	}

	public override bool GetIsNeedFailTipsView()
	{
		return !Context.GetOpenParam().IsWin;
	}

	public override void RefreshRewards()
	{
		if (Context.GetOpenParam().IsWin)
		{
			int curDailyRewardDropId = PinballModel.Instance.ActivityData.GetCurDailyRewardDropId();
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(curDailyRewardDropId);
			Context.ShowRewards(dropPackagePreviewItemList);
		}
	}

	public override void RefreshButtons()
	{
		Context.BindRestartButton();
		Context.BindBackButton();
	}

	public override void OnClickBtnRestart(Action callback)
	{
		if (Context.GetNeedAdjustFormation())
		{
			OpenFormationView();
		}
		else
		{
			RestartImmediate();
		}
		callback();
	}

	public override void OnClickBtnBack(Action callback)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (Context.GetOpenParam().IsWin)
		{
			OpenMainRootView();
		}
		else
		{
			UniTaskExtensions.Forget<bool>(PinballController.Instance.OpenDailyLevelView(isFromInstanceDungeon: true));
		}
		callback();
	}
}
