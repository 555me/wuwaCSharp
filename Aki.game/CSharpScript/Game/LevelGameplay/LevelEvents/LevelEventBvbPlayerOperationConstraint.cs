using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.PhantomArena.Battle.Guide;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventBvbPlayerOperationConstraint : LevelEventBase, IPhantomArenaGuideFunc
{
	private Action FinishCurrentGuide1;

	private Action ExitCurrentGuide1;

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		BvbPlayerOperationConstraint val = (BvbPlayerOperationConstraint)(object)((inParams is BvbPlayerOperationConstraint) ? inParams : null);
		if (val != null)
		{
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.PhantomArenaBattleView);
			if (viewByName != null)
			{
				PhantomArenaBattleProxy obj = viewByName.OpenParam as PhantomArenaBattleProxy;
				obj.GuideManager.RegisterGuideInterface(this);
				obj.GuideManager.RegisterBehaviorTreeGuideData(val);
			}
		}
	}

	public void FinishCurrentGuide()
	{
		FinishExecute(value: true);
	}

	public void ExitCurrentGuide()
	{
		FinishExecute(value: false);
	}

	public LevelEventBvbPlayerOperationConstraint(int id)
		: base(id)
	{
	}
}
