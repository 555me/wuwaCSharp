using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkDefine : IStaticVariableResetter
{
	public const int CHANGE_STATE_FINISH_COUNT = 3;

	public const int BOSS_INST_ROLE_COUNT = 3;

	public const int WORLD_RUN_ENDING_ID = 3020;

	public static Dictionary<SignState, EActivityTaskState>? signStateResolver;

	static DreamLinkDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		signStateResolver = new Dictionary<SignState, EActivityTaskState>
		{
			[(SignState)0] = EActivityTaskState.Active,
			[(SignState)1] = EActivityTaskState.FinishedAndUnclaimed,
			[(SignState)2] = EActivityTaskState.FinishedAndClaimed
		};
	}

	public static void ResetStaticDefaultValue()
	{
		signStateResolver = null;
	}
}
