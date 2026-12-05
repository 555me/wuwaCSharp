using System;
using System.Collections.Generic;
using Aki.Config;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class PinballSettleResultBonusStrategy : PinballSettleResultStrategyBase
{
	public override bool HasCustomRefreshTitle => true;

	public override bool GetIsNeedProgressRewardView()
	{
		return true;
	}

	public override void RefreshTitle()
	{
		Context.ShowSuccessTips("Pinball_BattleSettlement_Fail");
	}

	public override void RefreshProgressRewards()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(Context.GetOpenParam().LevelId);
		if (!pinballLevelConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "星弹奇游关卡配置不存在", new ReadOnlySpan<(string, object)>(("LevelId", (object)Context.GetOpenParam().LevelId)));
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			PinballLevelConfig value = pinballLevelConfigById.Value;
			if (num2 >= value.ScoreLevelRewardLength)
			{
				break;
			}
			value = pinballLevelConfigById.Value;
			Nullable val = value.ScoreLevelReward(num);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				list.Add(value2.Key);
				value2 = val.Value;
				list2.Add(value2.Value);
			}
			num++;
		}
		Context.ShowProgressRewardList(Context.GetOpenParam().Score, list.ToArray(), list2.ToArray());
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (Context.GetOpenParam().Score >= PinballModel.Instance.ActivityData.GetLevelMaxScore(Context.GetOpenParam().LevelId))
		{
			OpenMainRootView();
		}
		else
		{
			UniTaskExtensions.Forget<bool>(PinballController.Instance.OpenLevelView(Context.GetOpenParam().LevelId, isFromInstanceDungeon: true));
		}
		callback();
	}
}
