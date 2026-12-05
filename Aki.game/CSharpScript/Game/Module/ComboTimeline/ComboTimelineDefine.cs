using System;
using System.Collections.Generic;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineDefine : IStaticVariableResetter
{
	public const int SHOW_TIMELINE_FPS = 60;

	public const int MILLISECONDS_PER_SECOND = 1000;

	public const int REPLAY_COUNTDOWN_SECONDS = 3;

	public const int REPLAY_DRAIN_TIMEOUT_MS = 3000;

	public const double MS_PER_FRAME = 16.666666666666668;

	public const int RECORDER_INPUT_PRIORITY = 100000;

	public static IReadOnlyList<EInputAction>? recordedInputActions;

	public static IReadOnlyList<EInputAction>? replayBlockedInputActions;

	static ComboTimelineDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		recordedInputActions = new List<EInputAction>
		{
			EInputAction.攻击,
			EInputAction.闪避,
			EInputAction.技能1,
			EInputAction.幻象1,
			EInputAction.大招,
			EInputAction.幻象2,
			EInputAction.切换角色1,
			EInputAction.切换角色2,
			EInputAction.切换角色3,
			EInputAction.下降
		};
		replayBlockedInputActions = new List<EInputAction>
		{
			EInputAction.跳跃,
			EInputAction.攀爬,
			EInputAction.走跑切换,
			EInputAction.攻击,
			EInputAction.闪避,
			EInputAction.技能1,
			EInputAction.幻象1,
			EInputAction.大招,
			EInputAction.幻象2,
			EInputAction.切换角色1,
			EInputAction.切换角色2,
			EInputAction.切换角色3,
			EInputAction.锁定目标,
			EInputAction.瞄准,
			EInputAction.通用交互,
			EInputAction.下降
		};
	}

	public static void ResetStaticDefaultValue()
	{
		recordedInputActions = null;
		replayBlockedInputActions = null;
	}
}
