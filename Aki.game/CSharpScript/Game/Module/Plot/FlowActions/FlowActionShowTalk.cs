using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionShowTalk : FlowActionBase
{
	protected override void OnExecute()
	{
		FlowContext? context = Context;
		ActionParams val = ActionInfo.Params;
		context.CurShowTalk = (ShowTalk?)(object)((val is ShowTalk) ? val : null);
		Context.CurShowTalkActionId = ActionInfo.ActionId.GetValueOrDefault();
		Context.OptionsHistory[Context.CurShowTalkActionId] = new Dictionary<int, int>();
		Context.OptionsCollection.Add((Context.CurShowTalkActionId, new List<(int, int)>
		{
			Capacity = 0
		}));
		switch (PlotModel.Instance.PlotConfig.PlotLevel.GetValueOrDefault())
		{
		case EPlotLevel.LevelA:
		case EPlotLevel.LevelB:
		case EPlotLevel.ControlEntity:
			OnExecuteSequenceTalk();
			break;
		case EPlotLevel.LevelC:
			OnExecuteNormalTalk();
			break;
		case EPlotLevel.LevelD:
		case EPlotLevel.LevelE:
			if (FormationDataController.Instance.GlobalIsInFight && PlotModel.Instance.PlotConfig.SkipTalkWhenFighting)
			{
				FinishExecute(isSuccess: true);
			}
			else
			{
				OnExecuteNormalTalk();
			}
			break;
		case EPlotLevel.Prompt:
			break;
		}
	}

	private void OnExecuteNormalTalk()
	{
		ActionParams val = ActionInfo.Params;
		ShowTalk inShowTalk = (ShowTalk)(object)((val is ShowTalk) ? val : null);
		FlowContext context = Context;
		FlowActionRunner? runner = Runner;
		FinishExecute(isSuccess: true, isContinue: false);
		runner.FlowShowTalk.Start(inShowTalk, context);
	}

	private void OnExecuteSequenceTalk()
	{
		ActionParams val = ActionInfo.Params;
		ShowTalk val2 = (ShowTalk)(object)((val is ShowTalk) ? val : null);
		if (val2 == null || val2.SequenceDataAsset == null)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		FlowActionRunner? runner = Runner;
		FlowContext context = Context;
		bool seamlessPlot = Context.SeamlessPlot;
		FinishExecute(isSuccess: true, isContinue: false);
		runner.FlowSequence.Init(val2, context);
		runner.FlowSequence.Start(seamlessPlot);
	}

	protected override void OnBackgroundExecute()
	{
		OnExecute();
	}
}
