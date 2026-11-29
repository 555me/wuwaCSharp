using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class QteManger
{
	private const string EnableInteractReason = "PlotQte";

	private const string EVENT_SUCCESS = "plot_seq_qte_success";

	private const string EVENT_FAIL = "plot_seq_qte_timeout";

	private readonly Dictionary<int, int> CurrentQte = new Dictionary<int, int>();

	public void HandlePlotQte(ITalkItem subtitle)
	{
		if (CurrentQte.Count > 0)
		{
			foreach (int key in CurrentQte.Keys)
			{
				CommonQteController.Instance.StopQte(key);
			}
			CurrentQte.Clear();
		}
		int num = FlowController.Instance.FlowSequence.OnQteStart(subtitle.Id);
		if (SequenceModel.Instance.IsMuteAllQte || SequenceModel.Instance.MuteQteList.Contains(num))
		{
			FlowController.Instance.FlowSequence.OnQteExecute(subtitle.Id, result: true);
			return;
		}
		CommonQteContextBase commonQteContextBase = CommonQteController.Instance.StartQte(num, OnQteSuccess, OnQteFail, EQteSource.Plot);
		if (commonQteContextBase == null)
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)27, "[FlowSequence][PlotQte] Sequence Qte 失败", new ReadOnlySpan<(string, object)>(("QteId", (object)num)));
			return;
		}
		float playRate = commonQteContextBase.Config?.BaseConfig.TimeDilation ?? 1f;
		ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
		if (curLevelSeqActor != null)
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
			}
		}
		FlowController.Instance.EnableSkip(enable: false);
		PlotController.Instance.PlotViewManager.EnableInteractPlot(enable: false, true, "PlotQte");
		CurrentQte[commonQteContextBase.HandleId] = subtitle.Id;
	}

	public void HandlePlotQteEnd(int talkId)
	{
		FlowController.Instance.FlowSequence.OnQteEnd(talkId);
	}

	public void StopQte()
	{
		foreach (int key in CurrentQte.Keys)
		{
			CommonQteController.Instance.StopQte(key);
		}
		CurrentQte.Clear();
	}

	private void OnQteSuccess(CommonQteContextBase? context)
	{
		FlowController.Instance.FlowSequence.OnQteExecute(CurrentQte[context.HandleId], result: true);
		AudioSystem.Instance.PostEvent("plot_seq_qte_success");
		OnQteFinish(context);
	}

	private void OnQteFail(CommonQteContextBase? context)
	{
		FlowController.Instance.FlowSequence.OnQteExecute(CurrentQte.GetValueOrDefault(context.HandleId, 0), result: false);
		AudioSystem.Instance.PostEvent("plot_seq_qte_timeout");
		OnQteFinish(context);
	}

	private void OnQteFinish(CommonQteContextBase context)
	{
		ALevelSequenceActor? curLevelSeqActor = SequenceModel.Instance.CurLevelSeqActor;
		if (curLevelSeqActor != null)
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(1f);
			}
		}
		AudioSystem.Instance.SetRtpcValue("plot_seq_qte_time_scale", 1f, (Nullable)null);
		FlowController.Instance.EnableSkip(enable: true);
		PlotController.Instance.PlotViewManager.EnableInteractPlot(enable: true, true, "PlotQte");
		CurrentQte.Remove(context.HandleId);
	}
}
