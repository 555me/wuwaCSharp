using System;
using System.Collections.Generic;
using Aki.Protocol;

public class TaskStateResolver : IStaticVariableResetter
{
	public static Dictionary<ActivityTaskState, EActivityTaskState> TaskState;

	public static Dictionary<ConditionTaskState, EActivityTaskState> ConditionState;

	public static Dictionary<TrackMoonTargetState, EActivityTaskState> TrackMoonTargetState;

	static TaskStateResolver()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TaskState = new Dictionary<ActivityTaskState, EActivityTaskState>
		{
			{
				(ActivityTaskState)0,
				EActivityTaskState.Active
			},
			{
				(ActivityTaskState)1,
				EActivityTaskState.FinishedAndUnclaimed
			},
			{
				(ActivityTaskState)2,
				EActivityTaskState.FinishedAndClaimed
			}
		};
		ConditionState = new Dictionary<ConditionTaskState, EActivityTaskState>
		{
			{
				(ConditionTaskState)0,
				EActivityTaskState.Active
			},
			{
				(ConditionTaskState)1,
				EActivityTaskState.FinishedAndUnclaimed
			},
			{
				(ConditionTaskState)2,
				EActivityTaskState.FinishedAndClaimed
			}
		};
		TrackMoonTargetState = new Dictionary<TrackMoonTargetState, EActivityTaskState>
		{
			{
				(TrackMoonTargetState)0,
				EActivityTaskState.Active
			},
			{
				(TrackMoonTargetState)1,
				EActivityTaskState.FinishedAndUnclaimed
			},
			{
				(TrackMoonTargetState)2,
				EActivityTaskState.FinishedAndClaimed
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		TaskState = null;
		ConditionState = null;
		TrackMoonTargetState = null;
	}
}
