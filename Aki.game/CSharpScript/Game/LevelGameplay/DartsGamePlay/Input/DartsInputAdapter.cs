using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Input;

public class DartsInputAdapter
{
	private const float DEVICE_SWITCH_AXIS_THRESHOLD = 0.01f;

	private bool Bound;

	private bool Enabled = true;

	private EDartsInputDevice Device;

	private float AxisX;

	private float AxisY;

	private bool ThrowPressed;

	private bool DeviceChanged;

	public void Bind()
	{
		if (!Bound)
		{
			Bound = true;
			Device = ResolveCurrentDevice();
			DeviceChanged = false;
			EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
			InputDistributeController.Instance.BindAxis("NavigationLeftRight", OnHorizontalAxis);
			InputDistributeController.Instance.BindAxis("NavigationTopDown", OnVerticalAxis);
			InputDistributeController.Instance.BindAction("UI左键点击", OnThrowAction);
			InputDistributeController.Instance.BindAction("UI键盘F手柄A", OnThrowAction);
		}
	}

	public void Unbind()
	{
		if (Bound)
		{
			Bound = false;
			EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
			InputDistributeController.Instance.UnBindAxis("NavigationLeftRight", OnHorizontalAxis);
			InputDistributeController.Instance.UnBindAxis("NavigationTopDown", OnVerticalAxis);
			InputDistributeController.Instance.UnBindAction("UI左键点击", OnThrowAction);
			InputDistributeController.Instance.UnBindAction("UI键盘F手柄A", OnThrowAction);
			ClearTransientInput();
		}
	}

	public void SetGameplayInputEnabled(bool enabled)
	{
		Enabled = enabled;
		ClearTransientInput();
	}

	public DartsAimInputFrame ConsumeFrame()
	{
		float num = 0f;
		float num2 = 0f;
		if (Enabled && Device == EDartsInputDevice.KeyboardMouse && Global.PlayerController != null)
		{
			Global.PlayerController.GetInputMouseDelta(ref num, ref num2);
		}
		bool flag = Math.Abs(num) + Math.Abs(num2) > 0.0001f;
		DartsAimInputFrame result = new DartsAimInputFrame
		{
			Device = Device,
			AxisX = (Enabled ? AxisX : 0f),
			AxisY = (Enabled ? AxisY : 0f),
			MouseDeltaX = (Enabled ? num : 0f),
			MouseDeltaY = (Enabled ? num2 : 0f),
			HasAimIntent = (Enabled && ((Device == EDartsInputDevice.KeyboardMouse) ? flag : (Math.Sqrt(AxisX * AxisX + AxisY * AxisY) > 0.0))),
			DeviceChangedThisFrame = DeviceChanged,
			ThrowPressedThisFrame = (Enabled && ThrowPressed)
		};
		DeviceChanged = false;
		ThrowPressed = false;
		return result;
	}

	public EDartsInputDevice GetCurrentDevice()
	{
		return Device;
	}

	public void FeedMobileAxis(float x, float y)
	{
		if (Enabled)
		{
			if (Device == EDartsInputDevice.Mobile || Info.Instance.IsInTouch() || Math.Abs(x) + Math.Abs(y) >= 0.01f)
			{
				SwitchDevice(EDartsInputDevice.Mobile);
			}
			AxisX = Math.Max(-1f, Math.Min(1f, x));
			AxisY = Math.Max(-1f, Math.Min(1f, y));
		}
	}

	public void FeedMobileThrow()
	{
		if (Enabled)
		{
			SwitchDevice(EDartsInputDevice.Mobile);
			ThrowPressed = true;
		}
	}

	private void OnHorizontalAxis(string name, float value, InputIdentification inputIdentification)
	{
		if (Enabled)
		{
			if (Math.Abs(value) >= 0.01f)
			{
				SwitchDevice(EDartsInputDevice.Gamepad);
			}
			AxisX = value;
		}
	}

	private void OnVerticalAxis(string name, float value, InputIdentification inputIdentification)
	{
		if (Enabled)
		{
			if (Math.Abs(value) >= 0.01f)
			{
				SwitchDevice(EDartsInputDevice.Gamepad);
			}
			AxisY = value;
		}
	}

	private void OnThrowAction(string name, InputDistributeDefine.EActionType action, InputIdentification inputIdentification)
	{
		if (Enabled && action == InputDistributeDefine.EActionType.Press && (!(name == "UI左键点击") || !Info.Instance.IsInKeyBoard() || !InputManager.Instance.IsShowMouseCursor()))
		{
			ThrowPressed = true;
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType current)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if ((int)current == 5)
		{
			SwitchDevice(EDartsInputDevice.Mobile);
		}
		else if ((int)current == 1)
		{
			SwitchDevice(EDartsInputDevice.KeyboardMouse);
		}
		else
		{
			SwitchDevice(EDartsInputDevice.Gamepad);
		}
	}

	private void SwitchDevice(EDartsInputDevice device)
	{
		if (Device != device)
		{
			Device = device;
			DeviceChanged = true;
			ClearTransientInput();
		}
	}

	private static EDartsInputDevice ResolveCurrentDevice()
	{
		if (Info.Instance.IsInTouch())
		{
			return EDartsInputDevice.Mobile;
		}
		if (!Info.Instance.IsInGamepad())
		{
			return EDartsInputDevice.KeyboardMouse;
		}
		return EDartsInputDevice.Gamepad;
	}

	private void ClearTransientInput()
	{
		AxisX = 0f;
		AxisY = 0f;
		ThrowPressed = false;
	}
}
