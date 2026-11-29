using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelFlow.Condition;

public class LevelFlowSequenceEventCondition : LevelFlowConditionBase
{
	private string Param = string.Empty;

	public LevelFlowSequenceEventCondition Init(string param)
	{
		Param = param;
		return this;
	}

	protected override void OnEnter()
	{
		EventSystem.Instance.Add<string>(EEventName.LevelFlowSequenceTriggerEvent, OnTriggerEvent);
	}

	protected override void OnExit()
	{
		EventSystem.Instance.Remove<string>(EEventName.LevelFlowSequenceTriggerEvent, OnTriggerEvent);
	}

	protected override void OnReset()
	{
		EventSystem.Instance.Remove<string>(EEventName.LevelFlowSequenceTriggerEvent, OnTriggerEvent);
	}

	private void OnTriggerEvent(string param)
	{
		if (param == Param)
		{
			FinishExecute(isSuccess: true);
		}
	}
}
