using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiComponent.UiHomeButton;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Common.Button;

[Controller(0)]
public class ButtonStateController : ControllerBase
{
	private const int CheckGap = 120000;

	private TimerHandle? CheckStateTimer;

	private Dictionary<ButtonType, ModelBase>? ButtonTypeMap;

	private double LastServerTime;

	private static ButtonStateController? _Instance;

	public static ButtonStateController Instance => _Instance;

	protected override bool OnInit()
	{
		ButtonTypeMap = new Dictionary<ButtonType, ModelBase> { [(ButtonType)0] = (ModelBase)(object)HomeBtnModel.Instance };
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		CancelTimer();
		ButtonTypeMap?.Clear();
		ButtonTypeMap = null;
		LastServerTime = 0.0;
		return true;
	}

	private void OnWorldDone()
	{
		RequestBtnState();
		InitTimer();
	}

	private void CancelTimer()
	{
		if (CheckStateTimer != null)
		{
			TimerSystem.RealTimeInstance.Remove(CheckStateTimer);
			CheckStateTimer = null;
		}
	}

	private void InitTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelTimer();
		CheckStateTimer = TimerSystem.RealTimeInstance.Forever((TTimerAction)OnCheckStateTimer, 120000f, 1f, (Stat)null, (string)null, true);
	}

	private void OnCheckStateTimer(float _)
	{
		RequestBtnState();
	}

	public void RequestBtnState()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (ButtonTypeMap == null || Time.Instance.ServerTimeStamp - LastServerTime <= 120000.0)
		{
			return;
		}
		LastServerTime = Time.Instance.ServerTimeStamp;
		Log.Instance.Info((ELogModule)287, (ELogAuthor)88, "向服务器请求按钮状态", default(ReadOnlySpan<(string, object)>));
		ButtonIsEnableRequest val = ButtonIsEnableRequest.Create();
		foreach (ButtonType key in ButtonTypeMap.Keys)
		{
			val.Types_.Add(key);
		}
		Net.Instance.Call((ERequestMessageId)18232, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			ButtonIsEnableResponse val2 = (ButtonIsEnableResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode == 0)
				{
					foreach (ButtonEnableResult item in val2.Result)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Type", item.Type);
						buffer[1] = ("Enable", item.Enable);
						instance.Info((ELogModule)287, (ELogAuthor)88, "服务器下发按钮状态", (ReadOnlySpan<(string, object)>)buffer);
						if (ButtonTypeMap.TryGetValue(item.Type, out ModelBase value))
						{
							EventSystem.Instance.EmitWithTarget(value, EEventName.BtnStateUpdate, item.Enable);
						}
					}
					return;
				}
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)25924);
			}
		}), 0);
	}

	public static ButtonStateController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ButtonStateController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ButtonStateController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
