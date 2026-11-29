using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Ui;

[Controller(0)]
public class InputDistributeController : ControllerBase
{
	private static InputDistributeController? _Instance;

	public static InputDistributeController Instance => _Instance;

	protected override bool OnInit()
	{
		AddEvents();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		return true;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnAddNotAllowFightInputViewName, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.OnRemoveNotAllowFightInputViewName, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.OnClearNotAllowFightInputViewName, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.ShowHUD, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.HideHUD, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.ReConnectBegin, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.ReConnectSuccess, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.LogOut, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add<bool>(EEventName.OnShowMouseCursor, OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.OnStartLoadingState, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.OnFinishLoadingState, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.ResetModuleByResetToBattleView, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.SdkKick, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add<bool>(EEventName.CharOnRoleDrown, OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.OnPlotWaitViewDone, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add<EOperationType, EOperationType>(EEventName.ShowTypeChange, OnRefreshInputDistributeTag);
		EventSystem.Instance.Add<bool, string>(EEventName.OnCameraSequenceSetUiVisible, OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.OnEnterTransitionMap, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Add<bool, string>(EEventName.OnSequenceCameraStatus, OnRefreshInputDistributeTag);
		EventSystem.Instance.Add(EEventName.OnOnlyAllowFightInputStateChanged, (Action)OnOnlyAllowFightInputStateChanged);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName>(EEventName.OpenViewBegined, OnOpenViewBegined);
		EventSystem.Instance.Add<EUiViewName>(EEventName.OpenViewFail, OnOpenViewFail);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.FloatQueueCloseView, OnFloatQueueCloseView);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ResetModuleByResetToBattleView, (Action)OnResetModuleByResetToBattleView);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnAddNotAllowFightInputViewName, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.OnRemoveNotAllowFightInputViewName, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.OnClearNotAllowFightInputViewName, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.ShowHUD, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.HideHUD, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.ReConnectBegin, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.ReConnectSuccess, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.LogOut, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove<bool>(EEventName.OnShowMouseCursor, OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.OnStartLoadingState, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.OnFinishLoadingState, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.ResetModuleByResetToBattleView, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.SdkKick, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove<bool>(EEventName.CharOnRoleDrown, OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.OnPlotWaitViewDone, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove<EOperationType, EOperationType>(EEventName.ShowTypeChange, OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove<bool, string>(EEventName.OnCameraSequenceSetUiVisible, OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.OnEnterTransitionMap, (Action)OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove<bool, string>(EEventName.OnSequenceCameraStatus, OnRefreshInputDistributeTag);
		EventSystem.Instance.Remove(EEventName.OnOnlyAllowFightInputStateChanged, (Action)OnOnlyAllowFightInputStateChanged);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Remove<EUiViewName>(EEventName.OpenViewBegined, OnOpenViewBegined);
		EventSystem.Instance.Remove<EUiViewName>(EEventName.OpenViewFail, OnOpenViewFail);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.FloatQueueCloseView, OnFloatQueueCloseView);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ResetModuleByResetToBattleView, (Action)OnResetModuleByResetToBattleView);
	}

	private void OnRefreshInputDistributeTag(bool _)
	{
		RefreshInputTag();
	}

	private void OnRefreshInputDistributeTag(bool _, string _1)
	{
		RefreshInputTag();
	}

	private void OnOnlyAllowFightInputStateChanged()
	{
		RefreshInputTag();
	}

	private void OnRefreshInputDistributeTag(EOperationType last, EOperationType now)
	{
		RefreshInputTag();
	}

	private void OnRefreshInputDistributeTag()
	{
		RefreshInputTag();
	}

	private void OnWorldDone()
	{
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "当世界加载完成时，清理所有输入分发Tag", default(ReadOnlySpan<(string, object)>));
		ClearAllNotAllowFightInputViewNames();
	}

	private void OnResetModuleByResetToBattleView()
	{
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]当回到主界面时，清理所有输入分发Tag", default(ReadOnlySpan<(string, object)>));
		ClearAllNotAllowFightInputViewNames();
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
		if (!InputDistributeConfig.Instance.IsViewAllowFightInput(viewName))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]当打开界面时, 记录不允许输入的界面", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			InputDistributeModel.Instance.AddNotAllowFightInputViewName(viewName);
		}
		EventSystem.Instance.Emit(EEventName.OnAddNotAllowFightInputViewName);
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (!InputDistributeConfig.Instance.IsViewAllowFightInput(viewName))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]当关闭界面时, 删除不允许输入的界面", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			InputDistributeModel.Instance.RemoveNotAllowFightInputViewName(viewName);
		}
		EventSystem.Instance.Emit(EEventName.OnRemoveNotAllowFightInputViewName);
	}

	private void OnOpenViewBegined(EUiViewName viewName)
	{
		if (!InputDistributeConfig.Instance.IsViewAllowFightInput(viewName))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]当打开界面开始时, 将界面添加至“不允许战斗输入”Set中", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			InputDistributeModel.Instance.AddNotAllowFightInputViewName(viewName);
		}
		EventSystem.Instance.Emit(EEventName.OnAddNotAllowFightInputViewName);
	}

	private void OnOpenViewFail(EUiViewName viewName)
	{
		if (!InputDistributeConfig.Instance.IsViewAllowFightInput(viewName))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]当打开界面结束时, 清理“不允许战斗输入”Set", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			InputDistributeModel.Instance.RemoveNotAllowFightInputViewName(viewName);
		}
		EventSystem.Instance.Emit(EEventName.OnRemoveNotAllowFightInputViewName);
	}

	private void OnFloatQueueCloseView(EUiViewName viewName, int viewId)
	{
		if (!InputDistributeConfig.Instance.IsViewAllowFightInput(viewName))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]当Float队列关闭界面时, 删除不允许输入的界面", new ReadOnlySpan<(string, object)>(("viewName", (object)viewName)));
			InputDistributeModel.Instance.RemoveNotAllowFightInputViewName(viewName);
		}
		EventSystem.Instance.Emit(EEventName.OnRemoveNotAllowFightInputViewName);
	}

	private void ClearAllNotAllowFightInputViewNames()
	{
		InputDistributeModel.Instance.ClearAllNotAllowFightInputViewNames();
		EventSystem.Instance.Emit(EEventName.OnClearNotAllowFightInputViewName);
	}

	public void RefreshInputTag()
	{
		InputDistributeModel.Instance.RefreshInputDistributeTag();
	}

	public void BindAction(string actionName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputDistributeModel.Instance.BindAction(actionName, actionCallback);
	}

	public void ExecuteDelayInputAction(string actionName)
	{
		InputDistributeModel.Instance.ExecuteDelayInputAction(actionName);
	}

	public void BindActions(IReadOnlyList<string> actionNames, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputDistributeModel.Instance.BindActions(actionNames, actionCallback);
	}

	public void UnBindAction(string actionName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputDistributeModel.Instance.UnBindAction(actionName, actionCallback);
	}

	public void UnBindActions(IReadOnlyList<string> actionNames, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputDistributeModel.Instance.UnBindActions(actionNames, actionCallback);
	}

	public void BindActionIgnoreLimit(string actionName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputDistributeModel.Instance.BindActionIgnoreLimit(actionName, actionCallback);
	}

	public void UnBindActionIgnoreLimit(string actionName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputDistributeModel.Instance.UnBindActionIgnoreLimit(actionName, actionCallback);
	}

	public void BindAxis(string axisName, TInputHandle<float> axisCallback)
	{
		InputDistributeModel.Instance.BindAxis(axisName, axisCallback);
	}

	public void BindAxes(IReadOnlyList<string> axisNames, TInputHandle<float> axisCallback)
	{
		InputDistributeModel.Instance.BindAxes(axisNames, axisCallback);
	}

	public void UnBindAxis(string axisName, TInputHandle<float> axisCallback)
	{
		InputDistributeModel.Instance.UnBindAxis(axisName, axisCallback);
	}

	public void UnBindAxes(IReadOnlyList<string> axisNames, TInputHandle<float> axisCallback)
	{
		InputDistributeModel.Instance.UnBindAxes(axisNames, axisCallback);
	}

	public bool HasAxisBind(string axisName)
	{
		return InputDistributeModel.Instance.HasAxisBind(axisName);
	}

	public bool HasActionBind(string actionName)
	{
		return InputDistributeModel.Instance.HasActionBind(actionName);
	}

	public bool IsActionRespondable(string actionName)
	{
		return InputDistributeModel.Instance.IsActionRespondable(actionName);
	}

	public void BindAxisIgnoreLimit(string axisName, TInputHandle<float> axisCallback)
	{
		InputDistributeModel.Instance.BindAxisIgnoreLimit(axisName, axisCallback);
	}

	public void UnBindAxisIgnoreLimit(string axisName, TInputHandle<float> axisCallback)
	{
		InputDistributeModel.Instance.UnBindAxisIgnoreLimit(axisName, axisCallback);
	}

	public void BindTouch(int touchId, TInputHandle<InputDistributeDefine.ITouchData> touchCallback)
	{
		InputDistributeModel.Instance.BindTouch(touchId, touchCallback);
	}

	public void BindTouches(int[] touchIdList, TInputHandle<InputDistributeDefine.ITouchData> touchCallback)
	{
		InputDistributeModel.Instance.BindTouches(touchIdList, touchCallback);
	}

	public void UnBindTouch(int touchId, TInputHandle<InputDistributeDefine.ITouchData> touchCallback)
	{
		InputDistributeModel.Instance.UnBindTouch(touchId, touchCallback);
	}

	public void UnBindTouches(IReadOnlyList<int> touchIdList, TInputHandle<InputDistributeDefine.ITouchData> touchCallback)
	{
		InputDistributeModel.Instance.UnBindTouches(touchIdList, touchCallback);
	}

	public void BindKey(string keyName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputDistributeModel.Instance.BindKey(keyName, actionCallback);
	}

	public void UnBindKey(string keyName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputDistributeModel.Instance.UnBindKey(keyName, actionCallback);
	}

	public void InputAxis(string axisName, float value, bool force = false)
	{
		if (Math.Abs(value) <= 0.02f)
		{
			InputDistributeModel.Instance.InputAxis(axisName, 0f, force);
		}
		else
		{
			InputDistributeModel.Instance.InputAxis(axisName, value, force);
		}
	}

	public bool IsAxisRespondable(string axisName)
	{
		return InputDistributeModel.Instance.IsAxisRespondable(axisName);
	}

	public bool InputAction(string actionName, bool bPress)
	{
		return InputDistributeModel.Instance.InputAction(actionName, bPress);
	}

	public void InputTouch(int touchId, InputDistributeDefine.ITouchData touchData)
	{
		InputDistributeModel.Instance.InputTouch(touchId, touchData);
	}

	public void InputKey(string keyName, bool bPress)
	{
		InputDistributeModel.Instance.InputKey(keyName, bPress);
	}

	public string? GetCurrentActionName()
	{
		return InputDistributeModel.Instance.GetCurrentActionName();
	}

	public string? GetCurrentAxisName()
	{
		return InputDistributeModel.Instance.GetCurrentAxisName();
	}

	public bool IsAllowFightInput()
	{
		return InputDistributeModel.Instance.IsAllowFightInput();
	}

	public bool IsAllowFightMoveInput()
	{
		return InputDistributeModel.Instance.IsAllowFightMoveInput();
	}

	public bool IsAllowFightActionInput()
	{
		return InputDistributeModel.Instance.IsAllowFightActionInput();
	}

	public bool IsAllowFightCameraRotationInput()
	{
		return InputDistributeModel.Instance.IsAllowFightCameraRotationInput();
	}

	public bool IsAllowFightCameraZoomInput()
	{
		return InputDistributeModel.Instance.IsAllowFightCameraZoomInput();
	}

	public bool IsAllowHeadRotation()
	{
		return InputDistributeModel.Instance.IsAllowHeadRotation();
	}

	public static InputDistributeController GetOrCreateInstance()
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
		_Instance = new InputDistributeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InputDistributeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
