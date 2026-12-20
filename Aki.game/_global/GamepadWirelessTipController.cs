using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Controller(0)]
public class GamepadWirelessTipController : UiControllerBase
{
	private const string PromptId = "PsWirelessGamepadTip";

	private const int MaxShowCount = 2;

	private const int OpenConfirmTimeoutMs = 10000;

	private bool IsLoginReady;

	private bool ShownThisLogin;

	private bool Opening;

	private TimerHandle? OpenTimeoutHandle;

	private static GamepadWirelessTipController? _Instance;

	public static GamepadWirelessTipController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LocalStorageInitPlayerId, (Action)OnLoginReady);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnMainTypeChange);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnControllerTypeChange);
		EventSystem.Instance.Add<EUiViewName, UiViewBase>(EEventName.OnViewShow, OnViewShow);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LocalStorageInitPlayerId, (Action)OnLoginReady);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnMainTypeChange));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnControllerTypeChange));
		EventSystem.Instance.Remove(EEventName.OnViewShow, (Delegate)new Action<EUiViewName, UiViewBase>(OnViewShow));
	}

	protected override bool OnClear()
	{
		IsLoginReady = false;
		ShownThisLogin = false;
		Opening = false;
		CancelOpenTimeout();
		return true;
	}

	private void CancelOpenTimeout()
	{
		TimerHandle openTimeoutHandle = OpenTimeoutHandle;
		if (openTimeoutHandle != null && openTimeoutHandle.Valid())
		{
			openTimeoutHandle.Remove();
		}
		OpenTimeoutHandle = null;
	}

	private void OnLoginReady()
	{
		IsLoginReady = true;
		TryTrigger();
	}

	private void OnMainTypeChange(EInputControllerMainType _, EInputControllerMainType __)
	{
		TryTrigger();
	}

	private void OnControllerTypeChange(EInputControllerType _, EInputControllerType __)
	{
		TryTrigger();
	}

	private void OnViewShow(EUiViewName viewName, UiViewBase _)
	{
		if (viewName == EUiViewName.BattleView)
		{
			TryTrigger();
		}
		else if (viewName == EUiViewName.PsTipView && IsLoginReady && !ShownThisLogin)
		{
			Opening = false;
			CancelOpenTimeout();
			ShownThisLogin = true;
			int player = LocalStorage.GetPlayer(ELocalStoragePlayerKey.PsWirelessGamepadTipShowCount, 0);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.PsWirelessGamepadTipShowCount, player + 1);
		}
	}

	private void TryTrigger()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		if (!IsLoginReady || ShownThisLogin || Opening || !UiManager.Instance.IsViewOpen(EUiViewName.BattleView) || !Info.Instance.IsInGamepad() || !UDualSenseInputBPLibrary.IsPS5Connected() || !UDualSenseInputBPLibrary.IsPS5Bluetooth() || LocalStorage.GetPlayer(ELocalStoragePlayerKey.PsWirelessGamepadTipShowCount, 0) >= 2)
		{
			return;
		}
		if (!GenericPromptConfig.Instance.GetPromptInfoByRawId("PsWirelessGamepadTip").HasValue)
		{
			Log.Instance.Error((ELogModule)102, (ELogAuthor)127, "无线手柄连接提示配置不存在(t.通用提示.xlsx)", new ReadOnlySpan<(string, object)>(("PromptId", (object)"PsWirelessGamepadTip")));
			return;
		}
		Opening = true;
		GenericPromptController.Instance.ShowPromptByCode("PsWirelessGamepadTip");
		OpenTimeoutHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OpenTimeoutHandle = null;
			Opening = false;
		}), 10000f, (Stat)null, (string)null, true, 1f);
	}

	public static GamepadWirelessTipController GetOrCreateInstance()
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
		_Instance = new GamepadWirelessTipController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GamepadWirelessTipController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
