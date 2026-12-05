using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class InputManager : Singleton
{
	private EMouseCursorVisibleType MouseCursorVisibleType;

	private bool IsAlwaysShowMouseCursor;

	private bool ManagerMouseStatus;

	private bool IsInit;

	private readonly InputViewRecord ShowMouseViewRecord = new InputViewRecord();

	private bool IsCursorFrameGenDisabled;

	public readonly InputViewRecord DisableShortcutKeyViewRecord = new InputViewRecord();

	public readonly InputViewRecord DisableCloseViewByShortcutKeyViewRecord = new InputViewRecord();

	private FInputModeReply? InputModeReply;

	private readonly ViewHotKeyHandleContainer ViewHotKeyHandleContainer = new ViewHotKeyHandleContainer();

	public bool IsAutoMoveCursorToCenter = true;

	public bool IsAltPress;

	public ImmersiveMouseModule? ImmersiveMouseModule;

	private readonly Dictionary<string, TLockShortcutKeyDelegate> LockShortcutKeyDelegateMap = new Dictionary<string, TLockShortcutKeyDelegate>();

	private bool ImmersiveInputWakeState;

	private static InputManager? _instance;

	public static InputManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new InputManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		EventSystem.Instance.Add(EEventName.UiManagerInit, (Action)Start);
		EventSystem.Instance.Add(EEventName.UiManagerDestroy, (Action)Clear);
	}

	private void Start()
	{
		if (!IsInit)
		{
			RegisterHandle();
			IsInit = true;
			ShowMouseViewRecord.Clear();
			DisableShortcutKeyViewRecord.Clear();
			DisableCloseViewByShortcutKeyViewRecord.Clear();
			IsAltPress = false;
			ImmersiveMouseModule = new ImmersiveMouseModule();
			ImmersiveMouseModule.Initialize();
		}
		UKuroInputFunctionLibrary.ClearInputModeReply();
	}

	private void Clear()
	{
		if (IsInit)
		{
			RemoveHandle();
			ShowMouseViewRecord.Clear();
			DisableShortcutKeyViewRecord.Clear();
			DisableCloseViewByShortcutKeyViewRecord.Clear();
			ViewHotKeyHandleContainer?.Clear();
			IsInit = false;
			IsAltPress = false;
		}
	}

	private void AddViewHotKeyHandle(OpenAndCloseViewHotKey config)
	{
		if (ViewHotKeyHandleContainer.IsDataExist(config.Id))
		{
			return;
		}
		string[] array = new string[config.ViewParamLength];
		for (int i = 0; i < config.ViewParamLength; i++)
		{
			array[i] = config.ViewParam(i);
		}
		ViewHotKeyHandle viewHotKeyHandle = ViewHotKeyHandleFactory.CreateViewHotKeyHandle(new OpenAndCloseViewHotKey
		{
			ConfigId = config.Id,
			ActionName = config.ActionName,
			InputControllerType = (EOpenAndCloseViewInputControllerType)config.InputControllerType,
			ViewName = (EUiViewName)config.ViewName,
			ViewParam = array,
			IsPressTrigger = config.IsPressTrigger,
			PressStartTime = config.PressStartTime,
			PressTriggerTime = config.PressTriggerTime,
			IsReleaseTrigger = config.IsReleaseTrigger,
			ReleaseInvalidTime = config.ReleaseInvalidTime,
			IsPressClose = config.IsPressClose,
			IsReleaseClose = config.IsReleaseClose,
			IsAllowOpenViewByShortcutKey = IsAllowOpenViewByShortcutKey,
			IsAllowCloseViewByShortcutKey = IsAllowCloseViewByShortcutKey,
			IsLockShortcutKey = (string actionName, InputDistributeDefine.EActionType actionType) =>
			{
				foreach (TLockShortcutKeyDelegate value in LockShortcutKeyDelegateMap.Values)
				{
					if (value(actionName, actionType))
					{
						return true;
					}
				}
				return false;
			}
		}, config.HandleType);
		viewHotKeyHandle.Bind();
		ViewHotKeyHandleContainer.Add(viewHotKeyHandle);
	}

	private void RemoveViewHotKeyHandle(OpenAndCloseViewHotKey config)
	{
		ViewHotKeyHandle[] array = ViewHotKeyHandleContainer.Get((EUiViewName)config.ViewName);
		if (array != null)
		{
			ViewHotKeyHandle[] array2 = array;
			foreach (ViewHotKeyHandle viewHotKeyHandle in array2)
			{
				ViewHotKeyHandleContainer.Remove(viewHotKeyHandle);
			}
		}
	}

	private bool DefaultLockShortcutKeyDelegate(string actionName, InputDistributeDefine.EActionType actionType)
	{
		return true;
	}

	public void AddViewHotKeyActionByType(EInputDataType type)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<OpenAndCloseViewHotKey> allOpenAndCloseViewHotKeyConfig = ViewHotKeyConfig.Instance.GetAllOpenAndCloseViewHotKeyConfig();
		if (allOpenAndCloseViewHotKeyConfig == null)
		{
			return;
		}
		foreach (OpenAndCloseViewHotKey item in allOpenAndCloseViewHotKeyConfig)
		{
			OpenAndCloseViewHotKey current = item;
			if (current.GetEffectiveTypeListBytes().Contains((int)type))
			{
				AddViewHotKeyHandle(current);
			}
		}
	}

	public void RemoveViewHotKeyActionByType(EInputDataType type)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<OpenAndCloseViewHotKey> allOpenAndCloseViewHotKeyConfig = ViewHotKeyConfig.Instance.GetAllOpenAndCloseViewHotKeyConfig();
		if (allOpenAndCloseViewHotKeyConfig == null)
		{
			return;
		}
		foreach (OpenAndCloseViewHotKey item in allOpenAndCloseViewHotKeyConfig)
		{
			OpenAndCloseViewHotKey current = item;
			if (current.GetEffectiveTypeListBytes().Contains((int)type))
			{
				RemoveViewHotKeyHandle(current);
			}
		}
	}

	public void RegisterLockShortcutKeyReason(string reason, TLockShortcutKeyDelegate delegateItem = null)
	{
		if (delegateItem == null)
		{
			delegateItem = DefaultLockShortcutKeyDelegate;
		}
		LockShortcutKeyDelegateMap[reason] = delegateItem;
		Log.Instance.Info((ELogModule)127, (ELogAuthor)10, "锁定快捷键输入的原因", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
	}

	public void RemoveLockShortcutKeyReason(string reason)
	{
		LockShortcutKeyDelegateMap.Remove(reason);
		Log.Instance.Info((ELogModule)127, (ELogAuthor)10, "解锁快捷键输入的原因", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
	}

	public void RegisterOpenViewFunc(EUiViewName name, Action delegateItem)
	{
		ViewHotKeyHandleContainer.RegisterOpenViewFunc(name, delegateItem);
		ViewHotKeyHandle[] array = ViewHotKeyHandleContainer.Get(name);
		if (array != null)
		{
			ViewHotKeyHandle[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].BindOpenViewCallback(delegateItem);
			}
		}
	}

	public void RegisterCloseViewFunc(EUiViewName name, Action delegateItem)
	{
		ViewHotKeyHandleContainer.RegisterCloseViewFunc(name, delegateItem);
		ViewHotKeyHandle[] array = ViewHotKeyHandleContainer.Get(name);
		if (array != null)
		{
			ViewHotKeyHandle[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].BindCloseViewCallback(delegateItem);
			}
		}
	}

	public ViewHotKeyHandle[]? GetViewHotKeyHandle(EUiViewName viewName)
	{
		return ViewHotKeyHandleContainer.Get(viewName);
	}

	public ViewHotKeyHandle[] GetAllViewHotKeyHandle()
	{
		return ViewHotKeyHandleContainer.GetAll();
	}

	private void RegisterHandle()
	{
		InputDistributeController.Instance.BindAction("GM指令", OnInputGmShortcutKey);
		InputDistributeController.Instance.BindAction("显示鼠标", OnInputMouseShortcutKey);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ResetModuleByResetToBattleView, (Action)OnPlayerDead);
		EventSystem.Instance.Add(EEventName.RefreshCursor, (Action)RefreshCursor);
		EventSystem.Instance.Add(EEventName.MoveCursorToRightDown, (Action)MoveCursorToRightDown);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, RefreshStateOnPlatformChanged);
	}

	private void RemoveHandle()
	{
		InputDistributeController.Instance.UnBindAction("GM指令", OnInputGmShortcutKey);
		InputDistributeController.Instance.UnBindAction("显示鼠标", OnInputMouseShortcutKey);
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ResetModuleByResetToBattleView, (Action)OnPlayerDead);
		EventSystem.Instance.Remove(EEventName.RefreshCursor, (Action)RefreshCursor);
		EventSystem.Instance.Remove(EEventName.MoveCursorToRightDown, (Action)MoveCursorToRightDown);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(RefreshStateOnPlatformChanged));
	}

	private void OnInputGmShortcutKey(string name, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Release && SundryModel.Instance.GmBlueprintGmIsOpen && SundryModel.Instance.CanOpenGmView)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.GmView))
			{
				UiManager.Instance.CloseView(EUiViewName.GmView);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.GmView);
			}
		}
	}

	private void OnInputMouseShortcutKey(string name, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		bool flag = actionType == InputDistributeDefine.EActionType.Press;
		if (flag != IsAltPress)
		{
			IsAltPress = flag;
			InputDistributeController.Instance.RefreshInputTag();
		}
		if (MouseCursorVisibleType == EMouseCursorVisibleType.AlwaysVisible)
		{
			return;
		}
		bool flag2 = actionType == InputDistributeDefine.EActionType.Press;
		if (IsAlwaysShowMouseCursor)
		{
			if (flag2)
			{
				SetShowCursor(value: true);
			}
		}
		else
		{
			MoveCursorToCenter();
			SetShowCursor(flag2);
		}
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		AddViewHandle(viewName, viewId);
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		RemoveViewHandle(viewName, viewId);
	}

	private void AddViewHandle(EUiViewName viewName, int viewId)
	{
		ImmersiveMouseModule?.RefreshMouseImmersiveMode();
		CursorOpenViewHandle(viewName, viewId);
		TryAddDisableCloseView(viewName, viewId);
		TryAddDisableShortcutKeyView(viewName, viewId);
	}

	private void RemoveViewHandle(EUiViewName viewName, int viewId)
	{
		ImmersiveMouseModule?.RefreshMouseImmersiveMode();
		TryCloseViewHiddenCursor(viewName, viewId);
		TryRemoveDisableShortcutKeyView(viewName, viewId);
		TryRemoveDisableCloseView(viewName, viewId);
	}

	private void OnPlayerDead()
	{
		ClearAlwaysCursorViewList();
		DisableShortcutKeyViewRecord.Clear();
		DisableCloseViewByShortcutKeyViewRecord.Clear();
	}

	private void RefreshCursor()
	{
		RefreshAlwaysCursorVisibleByViewRecord();
	}

	private void MoveCursorToRightDown()
	{
		(int, int)? cursorRightDown = GetCursorRightDown();
		if (cursorRightDown.HasValue)
		{
			SetMouseLocation(cursorRightDown.Value);
		}
	}

	private void OnWorldDone()
	{
		ClearAlwaysCursorViewList();
	}

	private void TryAddDisableShortcutKeyView(EUiViewName viewName, int viewId)
	{
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo != null && !uiViewInfo.CanOpenViewByShortcutKey)
		{
			int num = DisableShortcutKeyViewRecord.Add(viewName);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("viewName", viewName);
			buffer[1] = ("length", DisableShortcutKeyViewRecord.Size());
			buffer[2] = ("count", num);
			instance.Info((ELogModule)127, (ELogAuthor)10, "添加不允许打开界面快捷键的界面", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void TryRemoveDisableShortcutKeyView(EUiViewName viewName, int viewId)
	{
		if (DisableShortcutKeyViewRecord.Has(viewName))
		{
			int num = DisableShortcutKeyViewRecord.Remove(viewName);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("viewName", viewName);
			buffer[1] = ("length", DisableShortcutKeyViewRecord.Size());
			buffer[2] = ("count", num);
			instance.Info((ELogModule)127, (ELogAuthor)10, "删除不允许打开界面快捷键的界面", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public bool IsAllowOpenViewByShortcutKey()
	{
		return !DisableShortcutKeyViewRecord.HasAny();
	}

	public bool IsAllowCloseViewByShortcutKey()
	{
		return !DisableCloseViewByShortcutKeyViewRecord.HasAny();
	}

	public void SetMouseCursorVisibleType(EMouseCursorVisibleType cursorVisibleType)
	{
		MouseCursorVisibleType = cursorVisibleType;
		switch (cursorVisibleType)
		{
		case EMouseCursorVisibleType.AlwaysVisible:
			SetShowCursor(value: true);
			break;
		case EMouseCursorVisibleType.AlwaysHide:
			SetShowCursor(value: false);
			break;
		default:
			RefreshAlwaysCursorVisibleByViewRecord();
			break;
		}
	}

	private void CursorOpenViewHandle(EUiViewName viewName, int viewId)
	{
		if (viewName == UiModel.Instance.MainViewName)
		{
			ClearAlwaysCursorViewList();
		}
		else if (IsPlayerControllerIsValid())
		{
			bool flag = IsShowMouseCursor();
			if (TryOpenViewShowCursor(viewName, viewId) && !flag)
			{
				MoveCursorToCenter();
			}
		}
	}

	private void TryAddDisableCloseView(EUiViewName viewName, int viewId)
	{
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo != null && uiViewInfo.IsShortKeysExitView && uiViewInfo.Type != ELayerType.Normal)
		{
			DisableCloseViewByShortcutKeyViewRecord.Add(viewName);
		}
	}

	private void TryRemoveDisableCloseView(EUiViewName viewName, int viewId)
	{
		DisableCloseViewByShortcutKeyViewRecord.Remove(viewName);
	}

	private bool TryOpenViewShowCursor(EUiViewName viewName, int viewId)
	{
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo == null)
		{
			return false;
		}
		if (uiViewInfo.ShowCursorType == EShowCursorType.NotSet)
		{
			Log.Instance.Info((ELogModule)127, (ELogAuthor)10, "打开界面时显示鼠标 失败，原因是因为此界面的显示鼠标类型为：不影响鼠标显隐", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			return false;
		}
		if (uiViewInfo.ShowCursorType == EShowCursorType.Hidden)
		{
			Log.Instance.Info((ELogModule)127, (ELogAuthor)10, "打开界面时显示鼠标 失败，原因是因为此界面的显示鼠标类型为：隐藏鼠标", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			RefreshAlwaysCursorVisibleByViewRecord();
			return false;
		}
		int num = ShowMouseViewRecord.Add(viewName);
		if (MouseCursorVisibleType != EMouseCursorVisibleType.None)
		{
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ViewName", viewName);
		buffer[1] = ("ShowCursorType", uiViewInfo.ShowCursorType);
		buffer[2] = ("count", num);
		instance.Info((ELogModule)127, (ELogAuthor)10, "打开界面时尝试显示鼠标成功", (ReadOnlySpan<(string, object)>)buffer);
		RefreshAlwaysCursorVisibleByViewRecord();
		return true;
	}

	private void TryCloseViewHiddenCursor(EUiViewName viewName, int viewId)
	{
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo(viewName);
		if (uiViewInfo != null)
		{
			if (uiViewInfo.ShowCursorType == EShowCursorType.NotSet)
			{
				Log.Instance.Info((ELogModule)127, (ELogAuthor)10, "关闭界面时尝试隐藏失败，原因是因为UI表中，此界面的显示鼠标类型为：不影响鼠标显隐藏", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			}
			else if (MouseCursorVisibleType != EMouseCursorVisibleType.None)
			{
				ShowMouseViewRecord.Remove(viewName);
				Log.Instance.Info((ELogModule)127, (ELogAuthor)10, "关闭界面时尝试隐藏失败，原因是因为运行了总是显示鼠标的GM指令", default(ReadOnlySpan<(string, object)>));
			}
			else if (!ShowMouseViewRecord.Has(viewName))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("viewName", viewName);
				buffer[1] = ("ShowMouseViewList", ShowMouseViewRecord);
				instance.Info((ELogModule)127, (ELogAuthor)10, "关闭界面时尝试隐藏失败，原因是因为此界面没有再显示鼠标界面列表中", (ReadOnlySpan<(string, object)>)buffer);
				RefreshAlwaysCursorVisibleByViewRecord();
			}
			else
			{
				ShowMouseViewRecord.Remove(viewName);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("viewName", viewName);
				buffer2[1] = ("ShowCursorType", uiViewInfo.ShowCursorType);
				instance2.Info((ELogModule)127, (ELogAuthor)10, "关闭界面时尝试隐藏鼠标成功", (ReadOnlySpan<(string, object)>)buffer2);
				RefreshAlwaysCursorVisibleByViewRecord();
			}
		}
	}

	private void RefreshAlwaysCursorVisibleByViewRecord()
	{
		if (MouseCursorVisibleType == EMouseCursorVisibleType.None)
		{
			bool flag = RefreshAlwaysCursorVisible();
			bool flag2 = ShowMouseViewRecord.Size() == 1 && ShowMouseViewRecord.Has(EUiViewName.NetWorkMaskView);
			bool flag3 = flag && !flag2;
			if (flag3 && !IsCursorFrameGenDisabled)
			{
				IsCursorFrameGenDisabled = true;
				GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("CursorVisialbe");
			}
			else if (!flag3 && IsCursorFrameGenDisabled)
			{
				IsCursorFrameGenDisabled = false;
				GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("CursorVisialbe");
			}
		}
	}

	private bool RefreshAlwaysCursorVisible()
	{
		bool flag = IsImmersiveMouseModeEnabled() && !IsImmersiveInputPaused();
		bool flag2 = ShowMouseViewRecord.HasAny() && !flag;
		SetAlwaysShowCursor(flag2);
		return flag2;
	}

	private void ClearAlwaysCursorViewList()
	{
		ShowMouseViewRecord.Clear();
		SetAlwaysShowCursor(bAlwaysShowMouseCursor: false);
		if (IsCursorFrameGenDisabled)
		{
			IsCursorFrameGenDisabled = false;
			GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("CursorVisialbe");
		}
	}

	public void SetAlwaysShowCursor(bool bAlwaysShowMouseCursor)
	{
		if (InputExtraShowCursorCenter.Instance.HasExtraShowCursorData())
		{
			bool isAlwaysShowMouseCursor = InputExtraShowCursorCenter.Instance.CheckShowCursorData();
			IsAlwaysShowMouseCursor = isAlwaysShowMouseCursor;
		}
		else
		{
			IsAlwaysShowMouseCursor = bAlwaysShowMouseCursor;
		}
		if (IsAlwaysShowMouseCursor != ManagerMouseStatus)
		{
			SetShowCursor(IsAlwaysShowMouseCursor);
		}
	}

	public void SetShowCursor(bool value, bool fireEvent = true)
	{
		if (!IsPlayerControllerIsValid())
		{
			Log.Instance.Info((ELogModule)127, (ELogAuthor)10, "设置鼠标可见性失败，因为PlayerController不可用", new ReadOnlySpan<(string, object)>(("value", (object)value)));
			return;
		}
		ManagerMouseStatus = value;
		bool flag = ManagerMouseStatus && !Info.Instance.IsInGamepad();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("realSetValue", flag);
		buffer[1] = ("value", value);
		instance.Info((ELogModule)127, (ELogAuthor)10, "实际设置鼠标可见性", (ReadOnlySpan<(string, object)>)buffer);
		APlayerController playerController = Global.PlayerController;
		if (flag)
		{
			playerController.bShowMouseCursor = true;
			ApplyGameAndUiInputMode();
		}
		else
		{
			playerController.bShowMouseCursor = false;
			ReplyGameAndUiInputMode();
		}
		if (fireEvent)
		{
			EventSystem.Instance.Emit(EEventName.OnShowMouseCursor, value);
		}
	}

	private void ApplyGameAndUiInputMode()
	{
		APlayerController playerController = Global.PlayerController;
		if ((UnrealScriptStructProxy)(object)InputModeReply == (UnrealScriptStructProxy)null || !UKuroInputFunctionLibrary.HasInputModeReply(InputModeReply))
		{
			InputModeReply = UKuroInputFunctionLibrary.SetGameAndUIInputMode(playerController, "InputManager设置输入模式", false, false);
		}
	}

	private void ReplyGameAndUiInputMode()
	{
		if ((UnrealScriptStructProxy)(object)InputModeReply != (UnrealScriptStructProxy)null)
		{
			UKuroInputFunctionLibrary.ReplyInputMode(Global.PlayerController, InputModeReply);
			InputModeReply = null;
		}
	}

	public void RefreshStateOnPlatformChanged(EInputControllerType eInputControllerType, EInputControllerType inputControllerType)
	{
		SetShowCursor(ManagerMouseStatus);
	}

	private (int X, int Y)? GetCursorCenter()
	{
		if (!IsPlayerControllerIsValid())
		{
			return null;
		}
		APlayerController? playerController = Global.PlayerController;
		int num = 0;
		int num2 = 0;
		playerController.GetViewportSize(ref num, ref num2);
		int item = num / 2;
		int item2 = num2 / 2;
		return (item, item2);
	}

	public void MoveCursorToCenter()
	{
		if (IsAutoMoveCursorToCenter)
		{
			(int, int)? cursorCenter = GetCursorCenter();
			if (cursorCenter.HasValue)
			{
				SetMouseLocation(cursorCenter.Value);
			}
		}
	}

	private (int X, int Y)? GetCursorRightDown()
	{
		if (!IsPlayerControllerIsValid())
		{
			return null;
		}
		APlayerController? playerController = Global.PlayerController;
		int num = 0;
		int num2 = 0;
		playerController.GetViewportSize(ref num, ref num2);
		int item = num;
		int item2 = num2;
		return (item, item2);
	}

	public void SetEventDataPrevPosition((float X, float Y)? cursorData)
	{
		if (cursorData.HasValue)
		{
			LguiEventSystemManager.Instance.SetEventDataPrevPosition(cursorData.Value.X, cursorData.Value.Y);
		}
	}

	public bool IsShowMouseCursor()
	{
		if (IsPlayerControllerIsValid())
		{
			return Global.PlayerController.bShowMouseCursor;
		}
		return false;
	}

	private bool IsPlayerControllerIsValid()
	{
		APlayerController playerController = Global.PlayerController;
		if (playerController == null || !((UnrealObject)playerController).IsValid())
		{
			return false;
		}
		return true;
	}

	private void SetMouseLocation((int X, int Y) cursorData)
	{
		Global.PlayerController.SetMouseLocation(cursorData.X, cursorData.Y);
		(int, int) tuple = cursorData;
		SetEventDataPrevPosition(((float X, float Y)?)(tuple.Item1, tuple.Item2));
	}

	public void SetInputRespondToKey(string keyboardShortcut)
	{
		if (keyboardShortcut != "")
		{
			Input.Instance.OnlyRespondToKey = keyboardShortcut;
		}
	}

	public void ResetInputRespondToKey(string keyboardShortcut)
	{
		if (keyboardShortcut == Input.Instance.OnlyRespondToKey)
		{
			Input.Instance.OnlyRespondToKey = "";
		}
	}

	public void PauseImmersiveMouseMode(EImmersiveMouseModeReason reason, bool bReset = true, bool bShowCursor = true, bool bWakeInputState = false)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (ImmersiveMouseModule != null)
		{
			ImmersiveMouseModule.PauseImmersiveMode(reason, bReset, bShowCursor);
		}
		if (bWakeInputState)
		{
			SetImmersiveInputWakeState(Info.Instance.InputControllerMainType, isWake: true);
		}
	}

	public void ResumeImmersiveMouseMode(EImmersiveMouseModeReason reason)
	{
		if (ImmersiveMouseModule != null)
		{
			ImmersiveMouseModule.ResumeImmersiveMode(reason);
		}
	}

	public bool IsImmersiveMouseModeEnabled()
	{
		if (ImmersiveMouseModule != null)
		{
			return ImmersiveMouseModule.IsImmersiveModeEnabled();
		}
		return false;
	}

	public bool IsImmersiveInputPaused()
	{
		if (ImmersiveMouseModule != null)
		{
			return ImmersiveMouseModule.IsImmersiveInputPaused();
		}
		return false;
	}

	public bool GetImmersiveInputWakeState()
	{
		return ImmersiveInputWakeState;
	}

	public void SetImmersiveInputWakeState(EInputControllerMainType inputMainType, bool isWake)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (ImmersiveInputWakeState != isWake)
		{
			ImmersiveInputWakeState = isWake;
			EventSystem.Instance.Emit<EInputControllerMainType, bool>(EEventName.OnImmersiveInputStateChange, inputMainType, isWake);
		}
	}

	public void AddDynamicShowMouseView(EUiViewName viewName)
	{
		int num = ShowMouseViewRecord.Add(viewName);
		RefreshAlwaysCursorVisibleByViewRecord();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ViewName", viewName);
		buffer[1] = ("count", num);
		instance.Info((ELogModule)127, (ELogAuthor)114, "增加动态显示鼠标界面", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void RemoveDynamicShowMouseView(EUiViewName viewName)
	{
		int num = ShowMouseViewRecord.Remove(viewName);
		RefreshAlwaysCursorVisibleByViewRecord();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("ViewName", viewName);
		buffer[1] = ("count", num);
		instance.Info((ELogModule)127, (ELogAuthor)114, "移除动态显示鼠标界面", (ReadOnlySpan<(string, object)>)buffer);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		InputManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static InputManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
