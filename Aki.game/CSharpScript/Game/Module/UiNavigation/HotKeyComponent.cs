using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class HotKeyComponent : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotKeyComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotKeyComponent hotKeyComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					hotKeyComponent.IsLongPress = hotKeyComponent.GetIsLongPress();
					hotKeyComponent.CurComponent = new HotKeyCombineComponent();
					hotKeyComponent.CurComponent.SetConfig(hotKeyComponent.GetHotKeyConfig().Value);
					hotKeyComponent.CurComponent.SetIsNeedLongPress(hotKeyComponent.IsLongPress);
					UniTask val = hotKeyComponent.CurComponent.BeforeStartAsync((AActor)(object)hotKeyComponent.RootActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				hotKeyComponent.FullPath = UiNavigationUtil.GetFullPathOfActor(hotKeyComponent.CurComponent.GetRootActor());
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	protected int HotKeyMapIndex;

	protected HotKeyCombineComponent? CurComponent;

	protected bool IsPress;

	private readonly Nullable HotKeyConfig;

	private HotKeyViewDefine.ELogicMode LogicMode;

	protected string? HotKeyTextId;

	private string? FunctionType;

	private string? FullPath;

	private TsUiHotKeyLinkListener? LinkComponent;

	private bool ForceRefreshVisibleMode;

	private bool IsStartInputAxis;

	private bool IsLongPress;

	public HotKeyComponent(int hotKeyMapIndex)
	{
		HotKeyMapIndex = hotKeyMapIndex;
		HotKeyConfig = UiNavigationConfig.Instance.GetHotKeyMapConfig(HotKeyMapIndex);
	}

	protected override void OnBeforeCreateImplement()
	{
		OnInit();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool GetLogic()
	{
		return LogicMode == HotKeyViewDefine.ELogicMode.Min;
	}

	private void OnSetVisible(bool bVisible)
	{
		if (bVisible)
		{
			OnRefreshMode();
		}
		else if (IsPress)
		{
			ReleaseWithoutCheck();
		}
		CurComponent.SetVisible(bVisible);
	}

	protected virtual void OnRefreshMode()
	{
		RefreshKeyIcon();
		RefreshHotKeyNameText();
	}

	private void RefreshKeyIcon()
	{
		CurComponent.RefreshKeyIcon();
	}

	private void RefreshKeyIconWithoutActive()
	{
		CurComponent.RefreshKeyIconWithoutActive();
	}

	protected Nullable GetHotKeyConfig()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return HotKeyConfig.Value;
	}

	private void SetLogicMode(HotKeyViewDefine.ELogicMode logicMode, bool isActive)
	{
		bool logic = GetLogic();
		if (UiNavigationModel.Instance.IsOpenLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("配置id", HotKeyMapIndex);
			buffer[1] = ("Tag", GetBindButtonTag());
			buffer[2] = ("模式", HotKeyViewDefine.LogicModeLogString[logicMode]);
			buffer[3] = ("值", isActive);
			instance.Info((ELogModule)153, (ELogAuthor)10, "[LogicMode]模式设置", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (isActive)
		{
			if ((LogicMode & logicMode) != 0)
			{
				LogicMode ^= logicMode;
			}
		}
		else
		{
			LogicMode |= logicMode;
		}
		if (logic != GetLogic())
		{
			OnHotKeyActiveChanged(GetLogic());
		}
	}

	protected void RefreshHotKeyNameText()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		object obj = HotKeyTextId;
		if (obj == null)
		{
			Nullable hotKeyConfig = GetHotKeyConfig();
			if (!hotKeyConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
				obj = valueOrDefault.TextId;
			}
		}
		string textId = (string)obj;
		CurComponent.RefreshNameText(textId);
	}

	protected virtual void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		string bindButtonTag = GetBindButtonTag();
		if (!StringUtils.IsEmpty(bindButtonTag))
		{
			TsUiNavigationBehaviorListener activeListenerByTag = viewHandle.GetActiveListenerByTag(bindButtonTag);
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, activeListenerByTag != null);
		}
	}

	protected virtual void OnRefreshHotKeyText(UiNavigationViewHandle viewHandle)
	{
	}

	protected virtual void OnRefreshHotKeyTextId(UiNavigationViewHandle viewHandle)
	{
		if (!CurComponent.GetIsForceSetText())
		{
			string bindButtonTag = GetBindButtonTag();
			if (!StringUtils.IsEmpty(bindButtonTag))
			{
				string hotKeyTextId = viewHandle.GetActiveListenerByTag(bindButtonTag)?.GetTipsTextIdByState();
				SetHotKeyTextId(hotKeyTextId);
				RefreshHotKeyNameText();
			}
		}
	}

	protected virtual void OnRefreshHotKeyShield(UiNavigationViewHandle viewHandle)
	{
		TsUiNavigationBehaviorListener focusListener = viewHandle.GetFocusListener();
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerNotifyShield, focusListener == null || !focusListener.ShieldHotKeyIndexArray.Contains(HotKeyMapIndex));
	}

	private void RefreshConfigShield(bool isForce = false)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem == null || !((UnrealObject)RootItem).IsValid())
		{
			return;
		}
		HotKeyMap value = HotKeyConfig.Value;
		switch ((HotKeyViewDefine.EHotKeyApplicableType)value.ApplicableType)
		{
		case HotKeyViewDefine.EHotKeyApplicableType.KeyboardAndHandle:
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ConfigShield, isActive: true, isForce: true);
			break;
		case HotKeyViewDefine.EHotKeyApplicableType.OnlyKeyboard:
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ConfigShield, Info.Instance.IsInKeyBoard(), isForce);
			break;
		case HotKeyViewDefine.EHotKeyApplicableType.OnlyHandle:
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ConfigShield, Info.Instance.IsInGamepad(), isForce);
			break;
		case HotKeyViewDefine.EHotKeyApplicableType.OnlyKeyboardTransparent:
		{
			bool flag5 = Info.Instance.IsInKeyBoard();
			RootItem.SetAlpha((float)((!flag5) ? 1 : 0));
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ConfigShield, isActive: true, isForce);
			if (UiNavigationModel.Instance.IsOpenLog)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("配置id", HotKeyMapIndex);
				buffer4[1] = ("Tag", GetBindButtonTag());
				instance4.Info((ELogModule)153, (ELogAuthor)10, "仅键鼠透明", (ReadOnlySpan<(string, object)>)buffer4);
			}
			break;
		}
		case HotKeyViewDefine.EHotKeyApplicableType.OnlyHandleTransparent:
		{
			bool flag2 = Info.Instance.IsInGamepad();
			RootItem.SetAlpha((float)((!flag2) ? 1 : 0));
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ConfigShield, isActive: true, isForce);
			if (UiNavigationModel.Instance.IsOpenLog)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("配置id", HotKeyMapIndex);
				buffer2[1] = ("Tag", GetBindButtonTag());
				instance2.Info((ELogModule)153, (ELogAuthor)10, "仅手柄透明", (ReadOnlySpan<(string, object)>)buffer2);
			}
			break;
		}
		case HotKeyViewDefine.EHotKeyApplicableType.KeyboardAndHandleTransparent:
		{
			bool flag3 = Info.Instance.IsInKeyBoard();
			bool flag4 = Info.Instance.IsInGamepad();
			RootItem.SetAlpha((float)((!(flag3 | flag4)) ? 1 : 0));
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ConfigShield, isActive: true, isForce: true);
			if (UiNavigationModel.Instance.IsOpenLog)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("配置id", HotKeyMapIndex);
				buffer3[1] = ("Tag", GetBindButtonTag());
				instance3.Info((ELogModule)153, (ELogAuthor)10, "键盘和手柄透明", (ReadOnlySpan<(string, object)>)buffer3);
			}
			break;
		}
		case HotKeyViewDefine.EHotKeyApplicableType.OnlyKeyboardTransparentExceptLongPress:
		{
			bool flag = Info.Instance.IsInKeyBoard();
			RootItem.SetAlpha((float)((!flag) ? 1 : 0));
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ConfigShield, flag, isForce);
			if (UiNavigationModel.Instance.IsOpenLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("配置id", HotKeyMapIndex);
				buffer[1] = ("Tag", GetBindButtonTag());
				instance.Info((ELogModule)153, (ELogAuthor)88, "仅键鼠可用且透明,长按时不透明", (ReadOnlySpan<(string, object)>)buffer);
			}
			break;
		}
		}
	}

	public void InitHotKeyLogicMode()
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.LogicByNoController, !Info.Instance.IsInTouch());
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false, isForce: true);
		RefreshConfigShield();
	}

	public void RegisterMe()
	{
		AddEventListener();
		RefreshConfigShield(isForce: true);
		CurComponent?.RefreshPcAndGamepad();
		RefreshKeyIconWithoutActive();
	}

	public void UnRegisterMe()
	{
		RemoveEventListener();
		OnUnRegisterMe();
		HandleFinishInputAxis(GetAxisName());
	}

	private void AddEventListener()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		InputActionKeyChangeBatch.AddDisplayListener(OnActionKeyChanged);
		EventSystem.Instance.Add(EEventName.OnActionKeysChangedBatch, (Delegate)new Action<InputActionKeysChangedBatch>(OnActionKeysChangedBatch));
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		if (hotKeyConfig.HasValue)
		{
			HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
			if (valueOrDefault.HideInShowMouse)
			{
				EventSystem.Instance.Add(EEventName.OnShowMouseCursor, (Delegate)new Action<bool>(OnShowMouseCursorChanged));
				OnShowMouseCursorChanged(InputManager.Instance.IsShowMouseCursor());
			}
		}
		OnAddEventListener();
	}

	private void RemoveEventListener()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		InputActionKeyChangeBatch.RemoveDisplayListener(OnActionKeyChanged);
		EventSystem.Instance.Remove(EEventName.OnActionKeysChangedBatch, (Delegate)new Action<InputActionKeysChangedBatch>(OnActionKeysChangedBatch));
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		if (hotKeyConfig.HasValue)
		{
			HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
			if (valueOrDefault.HideInShowMouse)
			{
				EventSystem.Instance.Remove(EEventName.OnShowMouseCursor, (Delegate)new Action<bool>(OnShowMouseCursorChanged));
			}
		}
		OnRemoveEventListener();
	}

	private void OnShowMouseCursorChanged(bool bShowMouseCursor)
	{
		SetVisibleMode(HotKeyViewDefine.ELogicMode.ShowMouseShield, !bShowMouseCursor);
	}

	private void OnActionKeysChangedBatch(InputActionKeysChangedBatch batch)
	{
		string actionName = GetActionName();
		if (batch.Contains(actionName))
		{
			OnActionKeyChanged(actionName);
		}
	}

	private void OnActionKeyChanged(string notifyActionName)
	{
		string actionName = GetActionName();
		if (!StringUtils.IsEmpty(actionName) && actionName == notifyActionName)
		{
			RefreshKeyIconWithoutActive();
		}
	}

	public void SetVisibleMode(HotKeyViewDefine.ELogicMode logicMode, bool isActive, bool isForce = false)
	{
		HotKeyViewDefine.ELogicMode logicMode2 = LogicMode;
		SetLogicMode(logicMode, isActive);
		if (((LogicMode != logicMode2) | isForce) || ForceRefreshVisibleMode)
		{
			ForceRefreshVisibleMode = false;
			OnSetVisible(GetLogic());
		}
	}

	public void OnlySetVisibleMode(HotKeyViewDefine.ELogicMode logicMode, bool isActive)
	{
		ForceRefreshVisibleMode = true;
		SetLogicMode(logicMode, isActive);
	}

	public void SetHotKeyDescTextForce(string text)
	{
		CurComponent.SetNameTextForce(value: true);
		CurComponent.SetNameText(text);
	}

	public void ResetHotKeyDescTextForce()
	{
		CurComponent.SetNameTextForce(value: false);
	}

	public void SetHotKeyTextId(string? textId)
	{
		if (StringUtils.IsEmpty(textId))
		{
			HotKeyTextId = null;
		}
		else
		{
			HotKeyTextId = textId;
		}
	}

	public bool IsHotKeyActive()
	{
		return LogicMode == HotKeyViewDefine.ELogicMode.Min;
	}

	public bool IsAllowTickContinue()
	{
		if (LogicMode != HotKeyViewDefine.ELogicMode.Min)
		{
			return IsStartInputAxis;
		}
		return true;
	}

	public void RefreshMode()
	{
		Log.Instance.Info((ELogModule)153, (ELogAuthor)10, "切换了控制器,强制刷新表现", default(ReadOnlySpan<(string, object)>));
		RefreshConfigShield(isForce: true);
		CurComponent?.RefreshPcAndGamepad();
		OnRefreshByControllerChange();
	}

	public void Press()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (GetLogic())
		{
			IsPress = true;
			Nullable hotKeyConfig = GetHotKeyConfig();
			if (hotKeyConfig.HasValue)
			{
				OnPress(hotKeyConfig.Value);
			}
		}
	}

	public void Release()
	{
		if (GetLogic() && IsPress)
		{
			ReleaseWithoutCheck();
		}
	}

	protected void ReleaseWithoutCheck()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IsPress = false;
		Nullable hotKeyConfig = GetHotKeyConfig();
		if (hotKeyConfig.HasValue)
		{
			OnRelease(hotKeyConfig.Value);
		}
	}

	public void InputAxis(string axisName, float value)
	{
		if (!GetLogic())
		{
			HandleFinishInputAxis(axisName);
			return;
		}
		HandleStartInputAxis(axisName);
		OnInputAxis(axisName, value);
	}

	private void HandleStartInputAxis(string axisName)
	{
		if (!IsStartInputAxis)
		{
			IsStartInputAxis = true;
			OnStartInputAxis(axisName);
		}
	}

	private void HandleFinishInputAxis(string axisName)
	{
		if (IsStartInputAxis)
		{
			IsStartInputAxis = false;
			OnFinishInputAxis(axisName);
		}
	}

	public string? GetBindButtonTag()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		if (!hotKeyConfig.HasValue)
		{
			return null;
		}
		HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
		return valueOrDefault.BindButtonTag;
	}

	public string? GetActionName()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		if (!hotKeyConfig.HasValue)
		{
			return null;
		}
		HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
		return valueOrDefault.ActionName;
	}

	public string? GetAxisName()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		if (!hotKeyConfig.HasValue)
		{
			return null;
		}
		HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
		return valueOrDefault.AxisName;
	}

	public bool IsAxisAllDirection()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		int? num;
		if (!hotKeyConfig.HasValue)
		{
			num = null;
		}
		else
		{
			HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
			num = valueOrDefault.AxisDirection;
		}
		int? num2 = num;
		return num2.Value == 0;
	}

	public bool IsAxisPositive()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		int? num;
		if (!hotKeyConfig.HasValue)
		{
			num = null;
		}
		else
		{
			HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
			num = valueOrDefault.AxisDirection;
		}
		int? num2 = num;
		return num2.Value != 1;
	}

	public bool IsAxisReverse()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		int? num;
		if (!hotKeyConfig.HasValue)
		{
			num = null;
		}
		else
		{
			HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
			num = valueOrDefault.AxisDirection;
		}
		int? num2 = num;
		return num2.Value != 2;
	}

	public void SetHotKeyFunctionType(string functionType)
	{
		FunctionType = functionType;
	}

	public string GetHotKeyFunctionType()
	{
		return FunctionType;
	}

	public bool IsOccupancyFightInput()
	{
		return OnIsOccupancyFightInput();
	}

	public void RefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		OnRefreshHotKeyShield(viewHandle);
		OnRefreshSelfHotKeyState(viewHandle);
		RefreshConfigShield();
		HandleLogicAfterRefresh(viewHandle);
	}

	public void RefreshSelfHotKeyText(UiNavigationViewHandle viewHandle)
	{
		OnRefreshHotKeyText(viewHandle);
		OnRefreshHotKeyTextId(viewHandle);
	}

	public void SetHotKeyType(HotKeyTypeBase hotKeyType)
	{
		CurComponent.SetHotKeyType(hotKeyType);
	}

	public void SetLinkComponent(TsUiHotKeyLinkListener linkComponent)
	{
		LinkComponent = linkComponent;
	}

	public bool IsLinkListener(AActor? actor)
	{
		if (LinkComponent == null)
		{
			return true;
		}
		if (actor == null)
		{
			return false;
		}
		return LinkComponent.ActorList?.Contains(actor) ?? false;
	}

	public int GetHotKeyMapIndex()
	{
		return HotKeyMapIndex;
	}

	public void Clear()
	{
		OnClear();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnRefreshByControllerChange()
	{
	}

	protected virtual void OnHotKeyActiveChanged(bool isActive)
	{
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected virtual void OnUnRegisterMe()
	{
	}

	protected virtual void OnClear()
	{
	}

	protected virtual void HandleLogicAfterRefresh(UiNavigationViewHandle viewHandle)
	{
	}

	protected virtual bool OnIsOccupancyFightInput()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable hotKeyConfig = ref HotKeyConfig;
		if (!hotKeyConfig.HasValue)
		{
			return true;
		}
		HotKeyMap valueOrDefault = hotKeyConfig.GetValueOrDefault();
		return valueOrDefault.IsOccupancyFightInput;
	}

	protected virtual void OnPress(HotKeyMap config)
	{
	}

	protected virtual void OnRelease(HotKeyMap config)
	{
	}

	protected virtual void OnInputAxis(string axisName, float value)
	{
	}

	protected virtual void OnStartInputAxis(string axisName)
	{
	}

	protected virtual void OnFinishInputAxis(string axisName)
	{
	}

	protected virtual bool GetIsLongPress()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (HotKeyConfig.HasValue)
		{
			HotKeyMap value = HotKeyConfig.Value;
			return value.LongPressTime > 0;
		}
		return false;
	}

	public void ResetPressState()
	{
		if (!IsLongPress && IsPress)
		{
			IsPress = false;
		}
	}
}
