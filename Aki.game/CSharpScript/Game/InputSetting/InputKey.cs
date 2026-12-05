using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputKey
{
	private readonly string KeyName = "";

	public readonly bool IsKeyboardKey;

	public readonly bool IsModifierKey;

	public readonly bool IsGamepadKey;

	public readonly bool IsPcPsTouchPadKey;

	public readonly bool IsMouseButton;

	public readonly bool IsDigital;

	public readonly bool IsAnalog;

	public readonly bool IsButtonAxis;

	public readonly bool IsAxis1D;

	public readonly bool IsAxis2D;

	public readonly bool IsAxis3D;

	private readonly FKey? Key;

	public InputKey(string keyName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		KeyName = keyName;
		Key = new FKey
		{
			KeyName = new FName(keyName)
		};
		IsKeyboardKey = UKismetInputLibrary.Key_IsKeyboardKey(ref Key) || keyName == EKey.Keyboard_Invalid;
		IsModifierKey = UKismetInputLibrary.Key_IsModifierKey(ref Key);
		IsGamepadKey = UKismetInputLibrary.Key_IsGamepadKey(ref Key) || keyName == EKey.Gamepad_Invalid;
		IsMouseButton = UKismetInputLibrary.Key_IsMouseButton(ref Key);
		IsDigital = UKismetInputLibrary.Key_IsDigital(ref Key);
		IsAnalog = UKismetInputLibrary.Key_IsAnalog(ref Key);
		IsButtonAxis = UKismetInputLibrary.Key_IsButtonAxis(ref Key);
		IsAxis1D = UKismetInputLibrary.Key_IsAxis1D(ref Key);
		IsAxis2D = UKismetInputLibrary.Key_IsAxis2D(ref Key);
		IsAxis3D = UKismetInputLibrary.Key_IsAxis3D(ref Key);
		IsPcPsTouchPadKey = keyName == EKey.GenericUSBController_Button14;
	}

	public string GetKeyName()
	{
		return KeyName;
	}

	public FKey ToUeKey()
	{
		return Key;
	}

	public Nullable GetConfig()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (IsKeyboardKey || IsMouseButton)
		{
			Nullable pcKeyConfig = InputSettingsConfig.Instance.GetPcKeyConfig(KeyName);
			if (!pcKeyConfig.HasValue)
			{
				return null;
			}
			return OneOf<GamepadKey, PcKey>.op_Implicit(pcKeyConfig.GetValueOrDefault());
		}
		if (IsGamepadKey)
		{
			Nullable gamepadKeyConfig = InputSettingsConfig.Instance.GetGamepadKeyConfig(KeyName);
			if (!gamepadKeyConfig.HasValue)
			{
				return null;
			}
			return OneOf<GamepadKey, PcKey>.op_Implicit(gamepadKeyConfig.GetValueOrDefault());
		}
		return null;
	}

	public string GetKeyIconPath()
	{
		if (IsKeyboardKey || IsMouseButton)
		{
			return InputKeyUtils.GetPcKeyIconPathByCurrentPlatform(KeyName) ?? "";
		}
		if (IsGamepadKey)
		{
			return InputKeyUtils.GetGamepadKeyIconPath(KeyName);
		}
		return "";
	}

	public bool IsInputKeyDown()
	{
		return Global.PlayerController.IsInputKeyDown(ToUeKey());
	}

	public float GetInputAnalogKeyState()
	{
		return Global.PlayerController.GetInputAnalogKeyState(ToUeKey());
	}
}
