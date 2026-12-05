using System;
using System.Collections.Generic;

public class TaskStateToRewardStateResolver : IStaticVariableResetter
{
	public static Dictionary<EActivityTaskState, EActivityRewardState> Value;

	static TaskStateToRewardStateResolver()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Value = new Dictionary<EActivityTaskState, EActivityRewardState>
		{
			{
				EActivityTaskState.Active,
				EActivityRewardState.Disabled
			},
			{
				EActivityTaskState.FinishedAndUnclaimed,
				EActivityRewardState.Enable
			},
			{
				EActivityTaskState.FinishedAndClaimed,
				EActivityRewardState.Claimed
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		Value = null;
	}
}
