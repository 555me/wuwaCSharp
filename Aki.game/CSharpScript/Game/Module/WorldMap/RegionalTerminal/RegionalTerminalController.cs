using System;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal;

public class RegionalTerminalController : ControllerBase
{
	private static RegionalTerminalController? _Instance;

	public static RegionalTerminalController Instance => _Instance;

	protected override bool OnInit()
	{
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)19616, (Action<IMessage, CallbackStatus>)OnAreaTerminalInfoNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)19616);
	}

	private void OnAreaTerminalInfoNotify(IMessage? msg, CallbackStatus? callbackStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AreaTerminalInfoNotify val = (AreaTerminalInfoNotify)msg;
		RegionalTerminalModel.Instance.InitGameplayPin(val.PinIds);
		foreach (AreaTerminalFuncConditionInfo areaTerminalFuncConditionInfo in val.AreaTerminalFuncConditionInfos)
		{
			RegionalTerminalModel.Instance.UpdateFuncIdConditionFinishedState(areaTerminalFuncConditionInfo.FuncId, areaTerminalFuncConditionInfo.FinishConditionIds);
		}
		if (val.AreaMapGroup.Count <= 0)
		{
			return;
		}
		foreach (int item in val.AreaMapGroup)
		{
			RegionalTerminalModel.Instance.SetUnlockAreaMapGroupId(item);
		}
		Log.Instance.Info((ELogModule)57, (ELogAuthor)38, "[RegionalTerminal] UnlockAreaMapGroup", new ReadOnlySpan<(string, object)>(("Ids", (object)val.AreaMapGroup)));
	}

	public void RequestTerminalPinOperation(int gameplayId, bool isPin, Action<bool>? callback = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		AreaTerminalPinOperationRequest val = new AreaTerminalPinOperationRequest();
		val.Id = gameplayId;
		val.OpType = isPin;
		Net.Instance.Call((ERequestMessageId)21848, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			AreaTerminalPinOperationResponse val2 = (AreaTerminalPinOperationResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, (EResponseMessageId)27615);
				callback?.Invoke(obj: false);
			}
			else
			{
				RegionalTerminalModel.Instance.UpdateGameplayPin(gameplayId, isPin);
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	public void OpenTerminalOverviewView(int id = 0)
	{
		RegionalTerminalViewParams regionalTerminalViewParams = new RegionalTerminalViewParams();
		regionalTerminalViewParams.GameplayId = id;
		UiManager.Instance.OpenView(EUiViewName.RegionalTerminalOverviewView, regionalTerminalViewParams);
	}

	public static RegionalTerminalController GetOrCreateInstance()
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
		_Instance = new RegionalTerminalController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RegionalTerminalController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
