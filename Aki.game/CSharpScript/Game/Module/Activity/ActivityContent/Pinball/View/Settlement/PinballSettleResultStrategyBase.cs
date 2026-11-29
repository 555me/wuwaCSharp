using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class PinballSettleResultStrategyBase : IPinballSettleResultStrategy
{
	public IPinballSettleResultViewContext Context { get; set; }

	public virtual bool HasCustomRefreshTitle => false;

	public virtual bool HasCustomRefreshFailTips => false;

	public virtual bool HasCustomRefreshDialog => false;

	public virtual bool GetIsNeedRewardView()
	{
		return false;
	}

	public virtual bool GetIsNeedProgressRewardView()
	{
		return false;
	}

	public virtual bool GetIsNeedFailTipsView()
	{
		return false;
	}

	public virtual bool GetIsNeedUnlockTipsView()
	{
		return false;
	}

	public virtual bool GetIsNeedDialogView()
	{
		return false;
	}

	public virtual void RefreshTitle()
	{
	}

	public virtual void RefreshStarLayout()
	{
	}

	public virtual void RefreshRewards()
	{
	}

	public virtual void RefreshButtons()
	{
	}

	public virtual void RefreshProgressRewards()
	{
	}

	public virtual void RefreshUnlockTips()
	{
	}

	public virtual void RefreshFailTips()
	{
	}

	public virtual void RefreshDialog()
	{
	}

	public virtual void OnClickBtnRestart(Action callback)
	{
	}

	public virtual void OnClickBtnNext(Action callback)
	{
	}

	public virtual void OnClickBtnBack(Action callback)
	{
	}

	protected void RestartImmediate()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		int levelId = Context.GetOpenParam().LevelId;
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(levelId);
		if (!pinballLevelConfigById.HasValue)
		{
			Log.Instance.Error((ELogModule)335, (ELogAuthor)88, "星弹奇游关卡配置不存在", new ReadOnlySpan<(string, object)>(("LevelId", (object)levelId)));
			return;
		}
		PinballLevelConfig value = pinballLevelConfigById.Value;
		if (value.TrailRoleLength == 0)
		{
			foreach (int key in Context.GetOpenParam().Roles.Keys)
			{
				list.Add(key);
			}
		}
		PinballBattleSubController.RequestEnterInst(levelId, list);
	}

	protected void OpenFormationView()
	{
		int levelId = Context.GetOpenParam().LevelId;
		PinballFormationViewData param = new PinballFormationViewData
		{
			LevelId = levelId,
			IfReturnToPinballMainView = true
		};
		UiManager.Instance.OpenView(EUiViewName.PinballFormationView, param);
	}

	protected void OpenMainRootView()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		PinballMainRootViewOpenParam openParam = new PinballMainRootViewOpenParam
		{
			ChildView = "PinballMainView",
			IsFromInstanceDungeon = true
		};
		UniTaskExtensions.Forget<bool>(PinballController.Instance.OpenMainRootView(openParam));
	}
}
