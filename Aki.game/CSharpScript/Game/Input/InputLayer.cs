using System;
using AkiClient.Game.Aki.Character.Input.Blueprints;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using UnrealEngine;

namespace CSharpScript.Game.Input;

public abstract class InputLayer : IStaticVariableResetter
{
	public int UnitId;

	public static bool IsTestMode;

	protected static SInputCommand? SwallowCommand;

	static InputLayer()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public virtual void Clear()
	{
	}

	public virtual EInputLayer GetLayerType()
	{
		return EInputLayer.None;
	}

	public virtual BP_InputBase_C? GetBpInputComp()
	{
		return null;
	}

	public virtual BP_InputBase_C? GetBpInputComp(EInputAction action, EInputState state)
	{
		return GetBpInputComp();
	}

	public static SInputCommand GetSwallowCommand()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)SwallowCommand == (UnrealScriptStructProxy)null)
		{
			SwallowCommand = new SInputCommand
			{
				CommandType = TEnumAsByte<ECommandType>.op_Implicit(ECommandType.Swallow)
			};
		}
		return SwallowCommand;
	}

	public virtual SInputCommand? HandlePress(EInputAction action, float time)
	{
		return null;
	}

	public virtual SInputCommand? HandleRelease(EInputAction action, float time)
	{
		return null;
	}

	public virtual SInputCommand? HandleHold(EInputAction action, float time)
	{
		return null;
	}

	public virtual bool DispatchPressEvent(EInputAction action, float time)
	{
		return false;
	}

	public virtual bool DispatchReleaseEvent(EInputAction action, float time)
	{
		return false;
	}

	public virtual SInputCommand? HandlePressEx(EInputAction action, float time, float param = 0f)
	{
		return HandlePress(action, time);
	}

	public virtual SInputCommand? HandleReleaseEx(EInputAction action, float time, float param = 0f)
	{
		return HandleRelease(action, time);
	}

	public virtual SInputCommand? HandleHoldEx(EInputAction action, float time, float param = 0f)
	{
		return HandleHold(action, time);
	}

	public virtual bool DispatchPressEventEx(EInputAction action, float time, float param = 0f)
	{
		return DispatchPressEvent(action, time);
	}

	public virtual bool DispatchReleaseEventEx(EInputAction action, float time, float param = 0f)
	{
		return DispatchReleaseEvent(action, time);
	}

	public virtual bool BlockAxis(EInputAxis axis)
	{
		return false;
	}

	public virtual bool IsCheckHoldConfigTime(EInputAction action)
	{
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		IsTestMode = false;
	}

	public static void ResetStaticDefaultValue()
	{
		IsTestMode = false;
		SwallowCommand = null;
	}
}
