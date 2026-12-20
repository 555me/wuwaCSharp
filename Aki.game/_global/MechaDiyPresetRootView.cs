using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaDiyPresetRootView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		CaptionItem,
		DynContentItem,
		EyeToggle,
		FunctionHBtn,
		MechaNumArtText,
		TitleHeadSprite,
		MechaNameTxt,
		ResetBtn,
		MechaNamePnl,
		SaveBtn,
		DragPnl,
		ReturnBtn,
		GamepadPnl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetRootView _003C_003E4__this;

		private MechaDiyPresetRootData _003CviewData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetRootView mechaDiyPresetRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014b;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c6;
				}
				object openParam = mechaDiyPresetRootView.OpenParam;
				_003CviewData_003E5__2 = openParam as MechaDiyPresetRootData;
				UniTask val2;
				if (_003CviewData_003E5__2 != null)
				{
					mechaDiyPresetRootView.CaptionItem = new PopupCaptionItem();
					mechaDiyPresetRootView.PresetView = ((_003CviewData_003E5__2.Mode == EMechaDiyPresetViewMode.Full) ? ((MechaDiyPresetViewBase)new MechaDiyPresetFullView()) : ((MechaDiyPresetViewBase)new MechaDiyPresetSimpleView()));
					mechaDiyPresetRootView.PresetView.SetCloseCallback(mechaDiyPresetRootView.OnClickClose);
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						mechaDiyPresetRootView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mechaDiyPresetRootView.GetItem(0)).GetOwner()),
						mechaDiyPresetRootView.PresetView.CreateThenShowByResourceIdAsync("UiItem_MechaDIYPreset", mechaDiyPresetRootView.GetItem(1))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_014b;
				}
				Log.Instance.Error((ELogModule)357, (ELogAuthor)113, "机甲Diy预设界面参数错误", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaDiyPresetRootView")));
				goto end_IL_000e;
				IL_014b:
				val.GetResult();
				string diyCaptionIconPath = MechaSystemConfig.Instance.GetDiyCaptionIconPath();
				if (!string.IsNullOrEmpty(diyCaptionIconPath))
				{
					val2 = mechaDiyPresetRootView.CaptionItem.SetTitleIconAsync(diyCaptionIconPath);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01c6;
				}
				goto IL_01cd;
				IL_01cd:
				mechaDiyPresetRootView.CaptionItem.SetCloseCallBack(mechaDiyPresetRootView.OnClickClose);
				mechaDiyPresetRootView.CaptionItem.SetHelpCallBack(mechaDiyPresetRootView.OnClickHelp);
				mechaDiyPresetRootView.HideUnusedComponents();
				mechaDiyPresetRootView.PresetView.InitPreviewModel();
				mechaDiyPresetRootView.PresetView.Refresh(_003CviewData_003E5__2.SuitData);
				mechaDiyPresetRootView.GetExtendToggle(2).SetToggleState((EToggleState)0, false, false, false);
				mechaDiyPresetRootView.PresetView.SetUiActive(visibility: true);
				mechaDiyPresetRootView.SwitchCamera(_003CviewData_003E5__2.SuitData.GetModelId());
				mechaDiyPresetRootView.RefreshDragInput();
				goto end_IL_000e;
				IL_01c6:
				val.GetResult();
				goto IL_01cd;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CviewData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CviewData_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingCloseSequenceAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetRootView mechaDiyPresetRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						((UiViewBase)mechaDiyPresetRootView).OnPlayingCloseSequenceAsync(),
						mechaDiyPresetRootView.PresetView.PlayCloseSequenceAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingCloseSequenceAsync_003Ed__13>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetRootView mechaDiyPresetRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						((UiViewBase)mechaDiyPresetRootView).OnPlayingStartSequenceAsync(),
						mechaDiyPresetRootView.PresetView.PlayStartSequenceAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnPlayingStartSequenceAsync_003Ed__12>(ref val2, ref this);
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

	private PopupCaptionItem? CaptionItem;

	private MechaDiyPresetViewBase? PresetView;

	private readonly MechaCameraComponent CameraComponent = new MechaCameraComponent();

	private bool HasShown;

	private bool IsHideUi;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIArtText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIDraggableComponent)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIItem))
		};
		int num = 1;
		List<(int, Delegate)> list = new List<(int, Delegate)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Delegate)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (2, new Action<EToggleState>(OnEyeToggleChanged));
		BtnBindInfo = list;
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

	private void SwitchCamera(int modelId)
	{
		CameraComponent.Init(GetDraggable(10));
		CameraComponent.SetModelHandle(PresetView?.ModelHandle);
		CameraComponent.SwitchCamera(MechaSystemUtil.GetDiyPresetCameraId(modelId), blend: true, "1001008");
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		MechaDiyPresetViewBase? presetView = PresetView;
		if (presetView != null && presetView.InitPreviewModel())
		{
			MechaSystemUtil.AlignMechaToSceneCase(PresetView.ModelHandle);
			CameraComponent.SetModelHandle(PresetView.ModelHandle);
		}
	}

	protected override void OnBeforeShow()
	{
		MechaSystemUtil.ShowMecha(PresetView?.ModelHandle, isShow: true);
		MechaSystemUtil.SetMechaState(PresetView?.ModelHandle, EPerformanceMechaState.MechaDiy);
		if (HasShown)
		{
			ResetEyeToggle();
			PresetView?.RefreshFromModel();
		}
		HasShown = true;
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__12))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnPlayingCloseSequenceAsync_003Ed__13))]
	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingCloseSequenceAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingCloseSequenceAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		if (LastHide)
		{
			PresetView?.RestoreInitialPreview();
		}
		PresetView?.SuspendPreviewModel();
		CameraComponent.SetInputEnabled(isEnabled: false);
	}

	protected override void OnBeforeDestroy()
	{
		CameraComponent.End();
		CaptionItem = null;
		PresetView = null;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (!IsShowOrShowing || IsDestroyOrDestroying || !(PresetView is MechaDiyPresetFullView mechaDiyPresetFullView))
		{
			return null;
		}
		return mechaDiyPresetFullView.GetGuideUiItemAndUiItemForShowEx(configParams);
	}

	private void OnEyeToggleChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		if (IsHideUi != flag)
		{
			IsHideUi = flag;
			PresetView?.SetUiActive(!flag);
			PlayHideUiSequence();
			RefreshDragInput();
		}
	}

	private void ResetEyeToggle()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		bool isHideUi = IsHideUi;
		IsHideUi = false;
		PresetView?.SetUiActive(visibility: true);
		RefreshDragInput();
		if (isHideUi)
		{
			PlayHideUiSequence();
		}
	}

	private void PlayHideUiSequence()
	{
		UiViewSequence?.StopSequenceByKey(IsHideUi ? "UI_Show" : "UI_Hide");
		UiViewSequence?.PlayOrReplaySequenceByName(IsHideUi ? "UI_Hide" : "UI_Show");
	}

	private void RefreshDragInput()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent? draggable = GetDraggable(10);
		if (draggable != null)
		{
			UUIItem val = ((ULGUIBehaviour)draggable).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(IsHideUi);
			}
		}
		CameraComponent.SetHideUiMode(IsHideUi);
		RefreshGamepadPnl();
	}

	private void RefreshGamepadPnl()
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(IsHideUi && Info.Instance.IsInGamepad());
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshGamepadPnl();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	private void OnClickClose()
	{
		PresetView?.RestoreInitialPreview();
		CloseMe();
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(789);
	}

	private void HideUnusedComponents()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
		((UUIItem)GetArtText(4)).SetUIActive(false);
		((UUIItem)GetSprite(5)).SetUIActive(false);
		((UUIItem)GetText(6)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(false);
		GetItem(8).SetUIActive(false);
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
		AUIBaseActor? rootActor = RootActor;
		(((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur).EnableUiBlur = false;
		RefreshUiBlurBehaviour();
	}
}
