using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Render;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View;

public class RouletteMainView : UiTickViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteMainView rouletteMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					rouletteMainView.RouletteUiItem = rouletteMainView.GetItem(0);
					UniTask val = rouletteMainView.ViewProxy.BeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private RouletteInputBase? InputManager;

	public UUIItem? RouletteUiItem;

	private RouletteMainViewProxyBase ViewProxy;

	private RouletteComponentMain RouletteComponent => ViewProxy.GetRouletteComponent();

	public RouletteMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		if (OpenParam == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)38, "[Roulette] 轮盘打开时未获取到参数", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ViewProxy = (RouletteMainViewProxyBase)OpenParam;
		}
		ViewProxy.RegisterView(this);
		EOperationType operationType = Info.Instance.OperationType;
		if ((int)operationType != 1)
		{
			if ((int)operationType == 2)
			{
				int num = 6;
				List<(int, Type)> list = new List<(int, Type)>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
				int num2 = 0;
				span[num2] = (0, typeof(UUIItem));
				num2++;
				span[num2] = (1, typeof(UUIItem));
				num2++;
				span[num2] = (2, typeof(UUIExtendToggle));
				num2++;
				span[num2] = (3, typeof(UUIExtendToggle));
				num2++;
				span[num2] = (4, typeof(UUIText));
				num2++;
				span[num2] = (5, typeof(UUIItem));
				ComponentRegisterInfos = list;
				num2 = 2;
				List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
				CollectionsMarshal.SetCount(list2, num2);
				Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
				num = 0;
				span2[num] = (2, new Action<EToggleState>(OnRouletteTypeSwitch));
				num++;
				span2[num] = (3, new Action<EToggleState>(OnRouletteTypeSwitch));
				BtnBindInfo = list2;
			}
		}
		else
		{
			int num = 1;
			List<(int, Type)> list3 = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list3, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list3);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			ComponentRegisterInfos = list3;
		}
	}

	protected override void OnBeforeCreate()
	{
		UiInteractLogReport.RecordRouletteOpen();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		ViewProxy.Start();
		RefreshRouletteType();
		if ((int)Info.Instance.OperationType == 2)
		{
			bool panelSwitchOpen = ViewProxy.GetPanelSwitchOpen();
			GetItem(1).SetUIActive(panelSwitchOpen);
			SetTips();
		}
		SetRouletteParam();
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("Roulette_Main_Gamepad_DeadLimit");
		Vector2D beginPos = (Info.Instance.IsInKeyBoard() ? Vector2D.Create((IVector2D)(object)GetRootItem().GetPositionInScreen(true)) : null);
		InputManager = RouletteInputManager.CreateInput(Info.Instance.InputControllerMainType, beginPos, null, ViewProxy.TouchId, floatConfig);
		InputManager.BindEvent();
		InputManager.OnInit();
		InputManager.RouletteViewType = ERouletteViewType.Main;
		InputManager.SetEndInputEvent(() =>
		{
			CloseSelf();
		});
		BlockOperation();
		InputManager.ActivateInput(isOn: true);
		ViewProxy.AddEventListenerByStart();
	}

	protected override void OnBeforeShow()
	{
		ViewProxy.BeforeShow();
		RenderModuleController.Instance.GlobalTimeDilation = 0.1f;
	}

	private void BlockOperation()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.ExploreRoulette, new EBattleUiChild[1] { EBattleUiChild.InteractionHint }, bVisible: false);
		EventSystem.Instance.Emit(EEventName.OnRouletteViewVisibleChanged, p1: true);
	}

	protected override void OnBeforeDestroy()
	{
		ViewProxy.RemoveEventListenerByStart();
		RouletteUiItem = null;
		ViewProxy.Destroy();
		if (InputManager != null)
		{
			InputManager.Destroy();
			InputManager = null;
		}
	}

	protected override void OnAfterDestroy()
	{
		RenderModuleController.Instance.GlobalTimeDilation = 1f;
		FreeOperation();
		UiInteractLogReport.RecordRouletteClose();
	}

	private void FreeOperation()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.ExploreRoulette, new EBattleUiChild[1] { EBattleUiChild.InteractionHint }, bVisible: true);
		EventSystem.Instance.Emit(EEventName.OnRouletteViewVisibleChanged, p1: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, InputControllerMainTypeChange);
		EventSystem.Instance.Add<IReadOnlyList<InputDistributeTag>>(EEventName.OnInputDistributeTagChanged, OnCheckDisableInput);
		EventSystem.Instance.Add(EEventName.OpenRouletteSetView, (Action)OnOpenRouletteSetView);
		EventSystem.Instance.Add(EEventName.RouletteSwitchToggleComponentEmit, (Action)OnRouletteSwitchToggleComponentEmit);
		string actionName = ViewProxy.GetActionName();
		InputDistributeController.Instance.BindAction(actionName, OnInputRouletteAction);
		ViewProxy.AddEventListener();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(InputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.OnInputDistributeTagChanged, (Delegate)new Action<IReadOnlyList<InputDistributeTag>>(OnCheckDisableInput));
		EventSystem.Instance.Remove(EEventName.OpenRouletteSetView, (Action)OnOpenRouletteSetView);
		EventSystem.Instance.Remove(EEventName.RouletteSwitchToggleComponentEmit, (Action)OnRouletteSwitchToggleComponentEmit);
		string actionName = ViewProxy.GetActionName();
		InputDistributeController.Instance.UnBindAction(actionName, OnInputRouletteAction);
		ViewProxy.RemoveEventListener();
	}

	public void CloseSelf(bool emitSelectOn = true)
	{
		if (emitSelectOn)
		{
			RouletteComponent.TryEmitCurrentGridSelectOn();
		}
		CloseMe();
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (!IsHideOrHiding)
		{
			var (newAreaIndex, newAngle) = InputManager.Tick(delta);
			RouletteComponent.Refresh(newAreaIndex, newAngle);
		}
	}

	private void SetRouletteParam()
	{
		SetRouletteInputType();
		SetRoulettePlatformType();
		SetRouletteType();
		RouletteComponent.SetAllGridToggleSelfInteractive(bActive: false);
	}

	private void SetRouletteType()
	{
		RouletteComponent.RefreshRouletteType();
	}

	private void SetRoulettePlatformType()
	{
		RouletteComponent.RefreshRoulettePlatformType();
	}

	private void SetRouletteInputType()
	{
		RouletteComponent.RefreshRouletteInputType();
	}

	private void RefreshRouletteType()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if ((int)Info.Instance.OperationType == 2)
		{
			bool canOpenAssembly = ViewProxy.GetCanOpenAssembly(ViewProxy.RouletteType);
			GetItem(5).SetUIActive(canOpenAssembly);
			GetExtendToggle(2).SetToggleState(ViewProxy.GetToggle1State().GetValueOrDefault(), false, false, false);
			GetExtendToggle(3).SetToggleState(ViewProxy.GetToggle2State().GetValueOrDefault(), false, false, false);
		}
	}

	private void OnRouletteTypeSwitch(EToggleState toggleState)
	{
		if (ViewProxy.CanSwitchType)
		{
			var (value, value2) = RouletteComponent.GetCurrentIndexAndAngle();
			ViewProxy.RouletteTypeSwitch();
			RefreshRouletteType();
			SetRouletteParam();
			RouletteComponent.Refresh(value, value2);
		}
	}

	private void InputControllerMainTypeChange(EInputControllerMainType eInputControllerMainType, EInputControllerMainType inputControllerMainType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)59, (ELogAuthor)38, "检测到轮盘输入变化,关闭自身", new ReadOnlySpan<(string, object)>(("新输入类型", (object)Info.Instance.InputControllerType)));
		CloseSelf(emitSelectOn: false);
	}

	private void OnCheckDisableInput(IReadOnlyList<InputDistributeTag> inputDistributeTags)
	{
		if (!InputDistributeModel.Instance.IsTagMatchAnyCurrentInputTag("UiInputRoot.ShortcutKeyTag"))
		{
			CloseSelf(emitSelectOn: false);
		}
	}

	private void SetTips()
	{
		string actionName = ViewProxy.GetActionName();
		UUIText text = GetText(4);
		((UUIItem)text).SetUIActive(Info.Instance.IsInGamepad());
		LguiUtil.Instance.SetLocalTextNew(text, "Text_ToolsClosePC_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(RouletteModel.Instance.GetRouletteKeyRichText(actionName)));
	}

	private void OnInputRouletteAction(string name, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (actionType == InputDistributeDefine.EActionType.Release)
		{
			CloseSelf();
		}
	}

	private void OnOpenRouletteSetView()
	{
		RouletteController.Instance.OpenAssemblyView(ViewProxy.RouletteType);
		CloseSelf(emitSelectOn: false);
	}

	private void OnRouletteSwitchToggleComponentEmit()
	{
		OnRouletteTypeSwitch((EToggleState)0);
	}
}
