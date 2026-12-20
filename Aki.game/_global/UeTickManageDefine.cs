using System;
using System.Collections.Generic;
using UnrealEngine;

public class UeTickManageDefine : IStaticVariableResetter
{
	[StaticVariableRuleIgnore]
	private static readonly HashSet<Action> ConfigChangedHandlers;

	[StaticVariableRuleIgnore]
	private static bool MovementPredictModeInternal;

	private static bool EnabledMovementParallelInternal;

	private static bool EnabledNewSkelTickTimingInternal;

	[StaticVariableRuleIgnore]
	private static bool EnabledKuroParallelInternal;

	[StaticVariableRuleIgnore]
	private static bool EnabledKawaiiParallelInternal;

	[StaticVariableRuleIgnore]
	private static bool EnabledFacingUpdateOnAddMoveInternal;

	[StaticVariableRuleIgnore]
	private static bool IsInit;

	[StaticVariableRuleIgnore]
	private static bool MainRoleParallelInternal;

	[StaticVariableRuleIgnore]
	public static bool MovementPredictMode
	{
		get
		{
			return MovementPredictModeInternal;
		}
		set
		{
			if (MovementPredictModeInternal != value)
			{
				MovementPredictModeInternal = value;
				if (value)
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.EnableKuroPredictMotion 15", (APlayerController)null);
				}
				else
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "a.EnableKuroPredictMotion 0", (APlayerController)null);
				}
				BroadcastConfigChanged();
			}
		}
	}

	[StaticVariableRuleIgnore]
	public static bool EnabledMovementParallel
	{
		get
		{
			return EnabledMovementParallelInternal;
		}
		set
		{
			EnabledMovementParallelInternal = value;
		}
	}

	[StaticVariableRuleIgnore]
	public static bool EnabledNewSkelTickTiming
	{
		get
		{
			return EnabledNewSkelTickTimingInternal;
		}
		set
		{
			if (EnabledNewSkelTickTimingInternal != value)
			{
				EnabledNewSkelTickTimingInternal = value;
				BroadcastConfigChanged();
			}
		}
	}

	[StaticVariableRuleIgnore]
	public static bool EnabledKuroParallel
	{
		get
		{
			if (EnabledKuroParallelInternal)
			{
				return !MovementPredictModeInternal;
			}
			return false;
		}
		set
		{
			if (EnabledKuroParallelInternal != value)
			{
				EnabledKuroParallelInternal = value;
				BroadcastConfigChanged();
			}
		}
	}

	[StaticVariableRuleIgnore]
	public static bool EnabledKawaiiParallel
	{
		get
		{
			return EnabledKawaiiParallelInternal;
		}
		set
		{
			if (EnabledKawaiiParallelInternal != value)
			{
				EnabledKawaiiParallelInternal = value;
				BroadcastConfigChanged();
			}
		}
	}

	[StaticVariableRuleIgnore]
	public static bool EnabledFacingUpdateOnAddMove
	{
		get
		{
			return EnabledFacingUpdateOnAddMoveInternal;
		}
		set
		{
			EnabledFacingUpdateOnAddMoveInternal = value;
		}
	}

	[StaticVariableRuleIgnore]
	public static bool MainRoleParallel
	{
		get
		{
			if (!IsInit)
			{
				MainRoleParallel = true;
			}
			return MainRoleParallelInternal;
		}
		set
		{
			MainRoleParallelInternal = value;
			IsInit = true;
		}
	}

	static UeTickManageDefine()
	{
		ConfigChangedHandlers = new HashSet<Action>();
		MovementPredictModeInternal = false;
		EnabledKuroParallelInternal = true;
		EnabledKawaiiParallelInternal = false;
		EnabledFacingUpdateOnAddMoveInternal = false;
		IsInit = false;
		MainRoleParallelInternal = false;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void RegisterConfigChanged(Action handler)
	{
		ConfigChangedHandlers.Add(handler);
	}

	public static void UnregisterConfigChanged(Action handler)
	{
		ConfigChangedHandlers.Remove(handler);
	}

	private static void BroadcastConfigChanged()
	{
		foreach (Action configChangedHandler in ConfigChangedHandlers)
		{
			configChangedHandler();
		}
	}

	public static void CreateStaticDefaultValue()
	{
		EnabledMovementParallelInternal = true;
		EnabledNewSkelTickTimingInternal = true;
		EnabledKuroParallelInternal = true;
		EnabledKawaiiParallelInternal = false;
		EnabledFacingUpdateOnAddMoveInternal = true;
		MovementPredictModeInternal = false;
		IsInit = false;
		MainRoleParallelInternal = false;
	}

	public static void ResetStaticDefaultValue()
	{
		EnabledMovementParallelInternal = false;
		EnabledNewSkelTickTimingInternal = false;
		EnabledKuroParallelInternal = false;
		EnabledKawaiiParallelInternal = false;
		EnabledFacingUpdateOnAddMoveInternal = false;
		MovementPredictModeInternal = false;
		IsInit = false;
		MainRoleParallelInternal = false;
	}
}
