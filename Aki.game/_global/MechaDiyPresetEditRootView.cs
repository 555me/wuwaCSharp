using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaDiyPresetEditRootView : UiViewBase, IUiViewCameraBehavior
{
	private enum EComponent
	{
		CaptionItem,
		DiyRoot,
		HideToggle,
		CameraItem,
		NumberArtText,
		IconSprite,
		NameText,
		ResetBtn,
		InfoPnl,
		SaveBtn,
		DragPnl,
		ReturnBtn,
		GamepadPnl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetEditRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetEditRootView mechaDiyPresetEditRootView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_019b;
					}
					mechaDiyPresetEditRootView.CaptionItem = new PopupCaptionItem();
					mechaDiyPresetEditRootView.PartSelectPanel = new MechaDiyPresetPartSelectPanel();
					mechaDiyPresetEditRootView.PaintPanel = new MechaDiyPresetPartPaintPanel();
					mechaDiyPresetEditRootView.CameraItem = new MechaPartCameraItem();
					val2 = UniTask.WhenAll(new UniTask[4]
					{
						mechaDiyPresetEditRootView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mechaDiyPresetEditRootView.GetItem(0)).GetOwner()),
						mechaDiyPresetEditRootView.PartSelectPanel.CreateThenShowByResourceIdAsync("UiItem_MechaPartsSelect", mechaDiyPresetEditRootView.GetItem(1)),
						mechaDiyPresetEditRootView.PaintPanel.CreateByResourceIdAsync("UiItem_MechaPartsDyeing", mechaDiyPresetEditRootView.GetItem(1)),
						mechaDiyPresetEditRootView.CameraItem.CreateThenShowByActorAsync(((UActorComponent)mechaDiyPresetEditRootView.GetItem(3)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				string diyCaptionIconPath = MechaSystemConfig.Instance.GetDiyCaptionIconPath();
				if (!string.IsNullOrEmpty(diyCaptionIconPath))
				{
					val2 = mechaDiyPresetEditRootView.CaptionItem.SetTitleIconAsync(diyCaptionIconPath);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_019b;
				}
				goto IL_01a2;
				IL_019b:
				val.GetResult();
				goto IL_01a2;
				IL_01a2:
				mechaDiyPresetEditRootView.CaptionItem.SetCloseCallBack(mechaDiyPresetEditRootView.CloseClick);
				mechaDiyPresetEditRootView.CaptionItem.SetHelpCallBack(mechaDiyPresetEditRootView.OnClickHelp);
				mechaDiyPresetEditRootView.CameraItem.SetSwitchCallback(mechaDiyPresetEditRootView.SwitchCamera);
				mechaDiyPresetEditRootView.CameraItem.SetBlockedCallback(mechaDiyPresetEditRootView.ShowPaintMultiCameraTips);
				mechaDiyPresetEditRootView.PartSelectPanel.SetPartTypeChangeCallback(mechaDiyPresetEditRootView.OnPartTypeChange);
				mechaDiyPresetEditRootView.PartSelectPanel.SetDiyEntranceCallback(mechaDiyPresetEditRootView.OpenPaintPanel);
				mechaDiyPresetEditRootView.PartSelectPanel.SetEditStateChangeCallback(mechaDiyPresetEditRootView.RefreshSaveState);
				mechaDiyPresetEditRootView.PartSelectPanel.SetSaveCallback(mechaDiyPresetEditRootView.OnClickSavePreset);
				mechaDiyPresetEditRootView.PaintPanel.SetPartTypeChangeCallback(mechaDiyPresetEditRootView.OnPartTypeChange);
				mechaDiyPresetEditRootView.PaintPanel.SetMultiSelectCallback(mechaDiyPresetEditRootView.OnPaintMultiSelectChange);
				mechaDiyPresetEditRootView.PaintPanel.SetEditStateChangeCallback(mechaDiyPresetEditRootView.RefreshSaveState);
				mechaDiyPresetEditRootView.PaintPanel.SetSaveCallback(mechaDiyPresetEditRootView.OnClickSavePreset);
				mechaDiyPresetEditRootView.PaintPanel.Hide();
				UUIButtonComponent? button = mechaDiyPresetEditRootView.GetButton(9);
				if (button != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)button).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
				}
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

	private const string PART_SELECT_RESOURCE_ID = "UiItem_MechaPartsSelect";

	private const string PAINT_RESOURCE_ID = "UiItem_MechaPartsDyeing";

	private MechaDiyPresetEditViewModel? ViewModel;

	private PopupCaptionItem? CaptionItem;

	private MechaDiyPresetPartSelectPanel? PartSelectPanel;

	private MechaDiyPresetPartPaintPanel? PaintPanel;

	private MechaPartCameraItem? CameraItem;

	private bool IsHideUi;

	private bool IsPaintPanelShown;

	private TsUiBlur? UiBlur;

	public MechaDiyPresetEditRootView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIItem)),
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
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickReset)),
			(11, new Action(CloseClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		if (ViewModel == null || !ViewModel.CameraComponent.PushViewCamera(MechaSystemUtil.GetMechaCameraId(ViewModel.ModelId, MechaSystemUtil.GetPartStateType(ViewModel.PartType), CameraItem?.IsOverviewCamera() ?? false, IsPaintMultiSelecting()), viewName.ToString(), viewId, operationType == EUiCameraHandleOperationType.Blend))
		{
			UiCameraController.Instance.PushCameraHandleByOpenView(viewName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView(viewName, nextViewName, closeViewId, operationType);
	}

	protected override void OnStart()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		ViewModel = OpenParam as MechaDiyPresetEditViewModel;
		if (ViewModel == null)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲Diy预设编辑界面参数错误", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaDiyPresetEditRootView")));
			return;
		}
		ViewModel.CameraComponent.Init(GetDraggable(10));
		MechaSystemUtil.CreateMecha(ref ViewModel.UiModelHandle);
		ViewModel.CameraComponent.SetModelHandle(ViewModel.UiModelHandle);
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnHideToggleChange);
		}
		MechaSystemUtil.LoadMechaByData(ViewModel.UiModelHandle, ViewModel.GetSuitData());
		PartSelectPanel?.RefreshByData(ViewModel);
		ResetPaintMultiSelect();
		CameraItem?.ResetState();
		ResetHideToggle();
		RefreshResetBtnVisible();
		RefreshReturnBtnVisible();
		RefreshSaveState();
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (ViewModel != null && MechaSystemUtil.CreateMecha(ref ViewModel.UiModelHandle))
		{
			MechaSystemUtil.AlignMechaToSceneCase(ViewModel.UiModelHandle);
			ViewModel.CameraComponent.SetModelHandle(ViewModel.UiModelHandle);
			MechaSystemUtil.LoadMechaByData(ViewModel.UiModelHandle, ViewModel.GetSuitData());
		}
	}

	protected override void OnBeforeShow()
	{
		if (ViewModel != null)
		{
			RefreshMechaInfo();
			MechaSystemUtil.ShowMecha(ViewModel.UiModelHandle, isShow: true);
			ApplyUiBlur((!IsPaintPanelShown) ? PartSelectPanel?.GetBlurRoot() : PaintPanel?.GetBlurRoot());
			SkeletalObserverHandle? uiModelHandle = ViewModel.UiModelHandle;
			MechaDiyPresetPartPaintPanel? paintPanel = PaintPanel;
			MechaSystemUtil.SetMechaState(uiModelHandle, (paintPanel != null && paintPanel.IsShowOrShowing && PaintPanel.IsMultiSelecting()) ? EPerformanceMechaState.MechaDiy : ((EPerformanceMechaState)MechaSystemUtil.GetPartStateType(ViewModel.PartType)));
			SwitchCamera(CameraItem?.IsOverviewCamera() ?? false);
		}
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (IsPaintPanelShown)
		{
			PaintPanel?.PlayStartSequence();
		}
		else
		{
			PartSelectPanel?.PlayStartSequence();
		}
		return UniTask.CompletedTask;
	}

	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (IsPaintPanelShown)
		{
			return PaintPanel?.PlayCloseSequenceAsync() ?? UniTask.CompletedTask;
		}
		return PartSelectPanel?.PlayCloseSequenceAsync() ?? UniTask.CompletedTask;
	}

	protected override void OnAfterHide()
	{
		ApplyUiBlur(null);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel?.CameraComponent.End();
		if (ViewModel != null)
		{
			MechaSystemUtil.DestroyMecha(ViewModel.UiModelHandle);
			ViewModel.UiModelHandle = null;
		}
		ViewModel = null;
		CaptionItem = null;
		PartSelectPanel = null;
		PaintPanel = null;
		CameraItem = null;
		UiBlur = null;
	}

	private void RefreshMechaInfo()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(ViewModel.ModelId);
			if (mechaModelConfig.HasValue)
			{
				MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
				LguiUtil.Instance.SetLocalTextNew(GetText(6), valueOrDefault.Name);
				TrySetSpriteByPath(valueOrDefault.Icon, GetSprite(5), setSize: false);
			}
		}
	}

	private void OnPartTypeChange(EMechaPartType partType)
	{
		if (ViewModel != null)
		{
			MechaSystemUtil.SetMechaState(ViewModel.UiModelHandle, (EPerformanceMechaState)MechaSystemUtil.GetPartStateType(partType));
			CameraItem?.ResetState();
			SwitchCamera(isOverview: false);
		}
	}

	private void OpenPaintPanel()
	{
		if (ViewModel != null && PaintPanel != null)
		{
			PaintPanel.RefreshByData(ViewModel);
			PartSelectPanel?.Hide();
			PaintPanel.Show();
			ApplyUiBlur(PaintPanel.GetBlurRoot());
			IsPaintPanelShown = true;
			RefreshResetBtnVisible();
			PlayResetBtnSequence();
			RefreshReturnBtnVisible();
			RefreshSaveState();
		}
	}

	private void ClosePaintPanel()
	{
		PaintPanel?.Hide();
		IsPaintPanelShown = false;
		PlayResetBtnSequence();
		RefreshReturnBtnVisible();
		if (ViewModel != null)
		{
			PartSelectPanel?.RefreshByData(ViewModel);
		}
		ResetPaintMultiSelect();
		if (ViewModel != null)
		{
			MechaSystemUtil.SetMechaState(ViewModel.UiModelHandle, (EPerformanceMechaState)MechaSystemUtil.GetPartStateType(ViewModel.PartType));
		}
		CameraItem?.ResetState();
		SwitchCamera(isOverview: false);
		PartSelectPanel?.Show();
		ApplyUiBlur(PartSelectPanel?.GetBlurRoot());
		RefreshSaveState();
	}

	private void ApplyUiBlur(UUIItem? overrideItem)
	{
		if (UiBlur != null)
		{
			UiBlur.OverrideItem = ((overrideItem != null) ? ((UActorComponent)overrideItem).GetOwner() : null);
			UiBlur.EnableUiBlur = overrideItem != null;
			RefreshUiBlurBehaviour();
		}
	}

	private void OnPaintMultiSelectChange(bool isMultiSelect)
	{
		if (isMultiSelect)
		{
			MechaSystemUtil.SetMechaState(ViewModel?.UiModelHandle, EPerformanceMechaState.MechaDiy);
		}
		CameraItem?.SetSwitchGate(!isMultiSelect);
		CameraItem?.SetOverview(isMultiSelect);
		SwitchCamera(isMultiSelect);
	}

	private void ResetPaintMultiSelect()
	{
		CameraItem?.SetSwitchGate(canSwitch: true);
	}

	private void ShowPaintMultiCameraTips()
	{
		ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_PaintMultiCameraTips");
	}

	private void SwitchCamera(bool isOverview)
	{
		if (ViewModel != null)
		{
			EMechaStateType partStateType = MechaSystemUtil.GetPartStateType(ViewModel.PartType);
			ViewModel.CameraComponent.SwitchCamera(MechaSystemUtil.GetMechaCameraId(ViewModel.ModelId, partStateType, isOverview, IsPaintMultiSelecting()));
		}
	}

	private bool IsPaintMultiSelecting()
	{
		if (IsPaintPanelShown)
		{
			return PaintPanel?.IsMultiSelecting() ?? false;
		}
		return false;
	}

	private void OnHideToggleChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		bool flag = (int)state == 1;
		if (IsHideUi != flag)
		{
			IsHideUi = flag;
			PlayHideUiSequence();
			RefreshDragInput();
		}
	}

	private void ResetHideToggle()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		bool isHideUi = IsHideUi;
		IsHideUi = false;
		RefreshDragInput();
		if (isHideUi)
		{
			PlayHideUiSequence();
		}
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
		ViewModel?.CameraComponent.SetHideUiMode(IsHideUi);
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

	private void PlayHideUiSequence()
	{
		UiViewSequence?.StopSequenceByKey(IsHideUi ? "UI_Show" : "UI_Hide");
		UiViewSequence?.PlayOrReplaySequenceByName(IsHideUi ? "UI_Hide" : "UI_Show");
	}

	private void PlayResetBtnSequence()
	{
		UiViewSequence?.StopSequenceByKey(IsPaintPanelShown ? "Reset_Hide" : "Reset_Show");
		UiViewSequence?.PlayOrReplaySequenceByName(IsPaintPanelShown ? "Reset_Show" : "Reset_Hide");
	}

	private void RefreshResetBtnVisible()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(IsPaintPanelShown);
			}
		}
	}

	private void RefreshReturnBtnVisible()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(11);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(IsPaintPanelShown);
			}
		}
		PopupCaptionItem? captionItem = CaptionItem;
		if (captionItem != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)captionItem.GetCloseBtn()).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(!IsPaintPanelShown);
			}
		}
	}

	private void RefreshSaveState()
	{
		bool canSave = ViewModel != null && !ViewModel.IsSaving && ViewModel.HasUnsavedChange();
		PartSelectPanel?.RefreshSaveButton(canSave);
		PaintPanel?.RefreshSaveButton(canSave);
	}

	private void OnClickSavePreset()
	{
		SavePreset(null);
	}

	private void SavePreset(Action? onSuccess)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null && !ViewModel.IsSaving)
		{
			MechaDiyPresetEditViewModel viewModel = ViewModel;
			MechaSuitData suitData = viewModel.GetSuitData().Clone();
			string name = MechaSystemModel.Instance.GetDiyData().GetPresetPlan(viewModel.PresetId)?.GetName() ?? string.Empty;
			viewModel.IsSaving = true;
			RefreshSaveState();
			UniTaskExtensions.Forget<ErrorCode>(MechaSystemController.Instance.RequestEditPresetAsync(viewModel.PresetId, name, suitData, (bool isSuccess) =>
			{
				OnSavePresetFinish(viewModel, suitData, isSuccess, onSuccess);
			}));
		}
	}

	private void OnSavePresetFinish(MechaDiyPresetEditViewModel viewModel, MechaSuitData suitData, bool isSuccess, Action? onSuccess)
	{
		viewModel.IsSaving = false;
		if (isSuccess)
		{
			viewModel.MarkSaved(suitData);
		}
		if (!IsDestroyOrDestroying && ViewModel == viewModel)
		{
			RefreshSaveState();
			if (isSuccess)
			{
				PartSelectPanel?.RefreshEditTagState();
				PaintPanel?.RefreshEditTagState();
				onSuccess?.Invoke();
			}
		}
	}

	private void OnClickReset()
	{
		if (ViewModel == null)
		{
			return;
		}
		MechaDiyPresetPartPaintPanel? paintPanel = PaintPanel;
		if (paintPanel != null && paintPanel.IsShowOrShowing)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((PaintPanel.GetCurPaintFunc() == EMechaPaintFunc.Chroma) ? EConfirmBoxConfigId.MechaDiyChromaResetConfirm : EConfirmBoxConfigId.MechaDiyDyeResetConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				PaintPanel?.ResetAllPartPaint(toDefault: true);
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				PaintPanel?.ResetAllPartPaint(toDefault: false);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(IsPaintPanelShown ? 728 : 727);
	}

	private void CloseClick()
	{
		MechaDiyPresetPartPaintPanel? paintPanel = PaintPanel;
		if (paintPanel != null && paintPanel.IsShowOrShowing)
		{
			ClosePaintPanel();
		}
		else if (ViewModel == null || !ViewModel.HasUnsavedChange())
		{
			CloseMe();
		}
		else
		{
			if (ViewModel.IsSaving)
			{
				return;
			}
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MechaDiyPresetEditExitConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				CloseMe();
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				SavePreset(() =>
				{
					CloseMe();
				});
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}
}
