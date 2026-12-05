using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class PinballSettleResultNormalStrategy : PinballSettleResultStrategyBase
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

	public override void RefreshStarLayout()
	{
		if (Context.GetOpenParam().IsWin)
		{
			Context.ShowStarLayout(Context.GetOpenParam().StarInfo);
		}
	}

	public override void RefreshRewards()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (!Context.GetOpenParam().IsWin)
		{
			return;
		}
		if (Context.GetOpenParam().IsFirstPass)
		{
			Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(Context.GetOpenParam().LevelId);
			if (!pinballLevelConfigById.HasValue)
			{
				Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "星弹奇游关卡配置不存在", new ReadOnlySpan<(string, object)>(("LevelId", (object)Context.GetOpenParam().LevelId)));
				return;
			}
			RewardConfig instance = RewardConfig.Instance;
			PinballLevelConfig value = pinballLevelConfigById.Value;
			List<TItem> dropPackagePreviewItemList = instance.GetDropPackagePreviewItemList(value.FirstClearDropId);
			Context.ShowRewards(dropPackagePreviewItemList);
		}
		else
		{
			Context.ShowRewardsGot();
		}
	}

	public override void RefreshButtons()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Context.BindRestartButton();
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(Context.GetOpenParam().LevelId);
		if (Context.GetOpenParam().IsWin && pinballLevelConfigById.HasValue)
		{
			PinballLevelConfig value = pinballLevelConfigById.Value;
			if (value.NextLevelId > 0)
			{
				Context.BindNextButton();
				return;
			}
		}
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

	public override void OnClickBtnNext(Action callback)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		int levelId = Context.GetOpenParam().LevelId;
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(levelId);
		if (!pinballLevelConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "星弹奇游关卡配置不存在", new ReadOnlySpan<(string, object)>(("LevelId", (object)levelId)));
			return;
		}
		PinballLevelConfig value = pinballLevelConfigById.Value;
		if (value.NextLevelId == 0)
		{
			Log.Instance.Error((ELogModule)332, (ELogAuthor)88, "星弹奇游关卡配置不存在下一关", new ReadOnlySpan<(string, object)>(("LevelId", (object)levelId)));
			return;
		}
		PinballController instance = PinballController.Instance;
		value = pinballLevelConfigById.Value;
		UniTaskExtensions.Forget<bool>(instance.OpenLevelView(value.NextLevelId, isFromInstanceDungeon: true));
		callback();
	}

	public override void OnClickBtnBack(Action callback)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(PinballController.Instance.OpenLevelView(Context.GetOpenParam().LevelId, isFromInstanceDungeon: true));
		callback();
	}
}
