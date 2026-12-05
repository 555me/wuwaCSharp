using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Core.Common;
using CSharpScript.Game.Input;

public class MoveInputSimButtonLogic
{
	private float CheckAxis = 0.8f;

	private float CheckHold = 0.1f;

	private float CheckYaw = 22.5f;

	private float CheckYawForKeyboard = 50f;

	private float YawLimit;

	private float PressYaw;

	private float LastYaw;

	private List<InputEvent> RefInputEvents;

	private double PressTime = -1.0;

	private bool Inside = true;

	private bool Inited;

	private bool FirstFrame = true;

	private bool IsBothZero;

	public void Init(List<InputEvent> hdInputEvents)
	{
		if (!Inited)
		{
			if (hdInputEvents == null)
			{
				Log.Instance.Error((ELogModule)35, (ELogAuthor)97, "[MoveInputSimButtonLogic.Init] 缺少初始化参数", default(ReadOnlySpan<(string, object)>));
				return;
			}
			RefInputEvents = hdInputEvents;
			Inited = true;
			CheckAxis = ConfigCommonParamById.GetFloatConfig("MoveInputSimButtonEvent_CheckAxis") ?? CheckAxis;
			CheckHold = ConfigCommonParamById.GetFloatConfig("MoveInputSimButtonEvent_CheckHold") ?? CheckHold;
			CheckYaw = ConfigCommonParamById.GetFloatConfig("MoveInputSimButtonEvent_CheckYaw") ?? CheckYaw;
			CheckYawForKeyboard = ConfigCommonParamById.GetFloatConfig("MoveInputSimButtonEvent_CheckYawForKeyboard") ?? CheckYawForKeyboard;
		}
	}

	public void Reset()
	{
		FirstFrame = true;
		PressTime = -1.0;
		Inside = true;
		IsBothZero = false;
	}

	private void EmitByAxisValue(float axisValue, float yaw, float time)
	{
		if (!Inited)
		{
			return;
		}
		if (PressTime == -1.0)
		{
			if (axisValue > CheckAxis && Inside)
			{
				if (Info.Instance.IsInKeyBoard() && FirstFrame)
				{
					FirstFrame = false;
					return;
				}
				Inside = false;
				PressTime = time;
				PressYaw = yaw;
				LastYaw = yaw;
				YawLimit = (Info.Instance.IsInKeyBoard() ? CheckYawForKeyboard : CheckYaw);
				RefInputEvents.Add(new InputEvent(CSharpScript.Game.Input.EInputAction.移动输入按键事件, EInputState.Press, time, yaw));
			}
		}
		else
		{
			FirstFrame = true;
			if (Math.Abs(yaw - PressYaw) > YawLimit || axisValue <= CheckAxis)
			{
				PressTime = -1.0;
				RefInputEvents.Add(new InputEvent(CSharpScript.Game.Input.EInputAction.移动输入按键事件, EInputState.Release, time, LastYaw));
			}
			else if ((double)time - PressTime > (double)CheckHold)
			{
				LastYaw = yaw;
				RefInputEvents.Add(new InputEvent(CSharpScript.Game.Input.EInputAction.移动输入按键事件, EInputState.Hold, time, yaw));
			}
		}
		if (!Inside)
		{
			Inside = axisValue <= CheckAxis;
		}
	}

	public void EmitByAxisMap(Dictionary<EInputAxis, float> axisValues)
	{
		axisValues.TryGetValue(EInputAxis.MoveForward, out var value);
		axisValues.TryGetValue(EInputAxis.MoveRight, out var value2);
		if (value == 0f && value2 == 0f)
		{
			if (IsBothZero)
			{
				return;
			}
			IsBothZero = true;
		}
		else
		{
			IsBothZero = false;
		}
		float axisValue = Math.Min((float)Math.Sqrt(value * value + value2 * value2), 1f);
		double num = Math.Atan2(value2, value) * 57.295780181884766;
		EmitByAxisValue(axisValue, (float)num, (float)Time.Instance.WorldTimeSeconds);
	}
}
