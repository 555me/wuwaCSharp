using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionLevelAsyncAction : FlowActionBase
{
	private int IncId;

	protected override void OnExecute()
	{
		IncId++;
		int id = IncId;
		PlotContext context = PlotContext.Create(Context.FlowIncId, Context.Context?.SubType);
		LevelGeneralController instance = LevelGeneralController.Instance;
		int num = 1;
		List<ActionInfo> list = new List<ActionInfo>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ActionInfo> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = ActionInfo;
		instance.ExecuteActionsNew(list, context, (ELevelEventState result) =>
		{
			if (ActionInfo != null && Runner != null && id == IncId)
			{
				OnActionFinish(result == ELevelEventState.Success);
			}
		});
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}

	protected override void OnInterruptExecute()
	{
		IncId++;
		FinishExecute(isSuccess: true);
	}

	protected virtual void OnActionFinish(bool result)
	{
		FinishExecute(result);
	}
}
