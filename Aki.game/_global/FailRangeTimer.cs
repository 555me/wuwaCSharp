using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FailRangeTimer(long treeIncId, string timerType, double intervalTime) : LogicTreeTimerBase(treeIncId, timerType, needTick: true, intervalTime)
{
	private readonly List<PendingProcess> ProcessList = new List<PendingProcess>();

	private PendingProcess? CurProcess;

	public override void Destroy()
	{
		ProcessList.Clear();
		UiManager.Instance.CloseView(EUiViewName.QuestFailRangeTipsView, FinishCallbackForEnd);
		EventSystem.Instance.Emit(EEventName.FailRangeTimerEndShow);
		base.Destroy();
	}

	public override void StartShowTimer(double endTime, double pauseTime)
	{
		ProcessList.Add(new StartShowProcess(endTime));
	}

	public override void EndShowTimer()
	{
		ProcessList.Add(new EndShowProcess());
	}

	protected override void OnTick(float delta)
	{
		if (ProcessList.Count != 0 && CurProcess == null)
		{
			CurProcess = ProcessList[0];
			switch (CurProcess.ProcessType)
			{
			case EProcessType.StartShow:
			{
				EventSystem.Instance.Emit(EEventName.FailRangeTimerStartShow);
				StartShowProcess startShowProcess = (StartShowProcess)CurProcess;
				UiManager.Instance.OpenView(EUiViewName.QuestFailRangeTipsView, startShowProcess.EndTime, FinishCallbackForStart);
				break;
			}
			case EProcessType.EndShow:
				UiManager.Instance.CloseView(EUiViewName.QuestFailRangeTipsView, FinishCallbackForEnd);
				EventSystem.Instance.Emit(EEventName.FailRangeTimerEndShow);
				break;
			}
		}
	}

	private void FinishCallbackForStart(bool success, int viewId)
	{
		FinishCallbackImpl(success);
	}

	private void FinishCallbackForEnd(bool success)
	{
		FinishCallbackImpl(success);
	}

	private void FinishCallbackImpl(bool success)
	{
		if (CurProcess != null)
		{
			CurProcess.Finished = true;
			CurProcess = null;
		}
		PendingProcess pendingProcess = default;
		ListExtensions.TryShift<PendingProcess>((IList<PendingProcess>)ProcessList, ref pendingProcess);
	}
}
