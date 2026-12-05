using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionPreEnableSubLevel : FlowActionBase
{
	protected override void OnExecute()
	{
		PlotContext context = PlotContext.Create(Context.FlowIncId, Context.Context?.SubType);
		LevelGeneralController instance = LevelGeneralController.Instance;
		int num = 1;
		List<ActionInfo> list = new List<ActionInfo>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ActionInfo> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = ActionInfo;
		instance.ExecuteActionsNew(list, context);
		FinishExecute(isSuccess: true);
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
