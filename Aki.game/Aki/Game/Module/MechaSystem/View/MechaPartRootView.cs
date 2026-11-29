using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaPartRootView : UiViewBase, IUiViewCameraBehavior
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
		DragPnl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPartRootView mechaPartRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaPartRootView.CaptionItem = new PopupCaptionItem();
					mechaPartRootView.PartSelectPanel = new MechaPartSelectPanel();
					mechaPartRootView.PaintPanel = new MechaPartPaintPanel();
					mechaPartRootView.CameraItem = new MechaPartCameraItem();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						mechaPartRootView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)mechaPartRootView.GetItem(0)).GetOwner()),
						mechaPartRootView.PartSelectPanel.CreateThenShowByResourceIdAsync("UiItem_MechaPartsSelect", mechaPartRootView.GetItem(1)),
						mechaPartRootView.PaintPanel.CreateByResourceIdAsync("UiItem_MechaPartsDyeing", mechaPartRootView.GetItem(1)),
						mechaPartRootView.CameraItem.CreateThenShowByActorAsync(((UActorComponent)mechaPartRootView.GetItem(3)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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
				mechaPartRootView.CaptionItem.SetCloseCallBack(mechaPartRootView.CloseClick);
				mechaPartRootView.CaptionItem.SetHelpCallBack(mechaPartRootView.OnClickHelp);
				mechaPartRootView.CameraItem.SetSwitchCallback(mechaPartRootView.SwitchCamera);
				mechaPartRootView.CameraItem.SetBlockedCallback(mechaPartRootView.ShowPaintMultiCameraTips);
				mechaPartRootView.PartSelectPanel.SetPartTypeChangeCallback(mechaPartRootView.OnPartSelectTypeChange);
				mechaPartRootView.PartSelectPanel.SetDiyEntranceCallback(mechaPartRootView.OpenPaintPanel);
				mechaPartRootView.PartSelectPanel.SetPreviewStateChangeCallback(mechaPartRootView.RefreshSaveBtn);
				mechaPartRootView.PaintPanel.SetCloseCallback(mechaPartRootView.ClosePaintPanel);
				mechaPartRootView.PaintPanel.SetPartTypeChangeCallback(mechaPartRootView.OnPaintPartTypeChange);
				mechaPartRootView.PaintPanel.SetMultiSelectCallback(mechaPartRootView.OnPaintMultiSelectChange);
				mechaPartRootView.PaintPanel.SetPreviewStateChangeCallback(mechaPartRootView.RefreshSaveBtn);
				mechaPartRootView.PaintPanel.Hide();
				UUIButtonComponent? button = mechaPartRootView.GetButton(9);
				if (button != null)
				{
					((UUISelectableComponent)button).SetCanClickWhenDisable(true);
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

	private MechaPartRootViewModel? ViewModel;

	private PopupCaptionItem? CaptionItem;

	private MechaPartSelectPanel? PartSelectPanel;

	private MechaPartPaintPanel? PaintPanel;

	private MechaPartCameraItem? CameraItem;

	private bool IsHideUi;

	private bool IsPaintPanelShown;

	private TsUiBlur? UiBlur;

	public MechaPartRootView(UiViewInfo viewInfo)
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
			(10, typeof(UUIDraggableComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnClickReset)),
			(9, new Action(OnClickSave))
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
		if (ViewModel == null || !ViewModel.CameraComponent.PushViewCamera(ViewModel.MechaId, MechaSystemUtil.GetPartStateType(ViewModel.PartType), CameraItem?.IsOverviewCamera() ?? false, viewName.ToString(), viewId, operationType == EUiCameraHandleOperationType.Blend))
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
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		ViewModel = OpenParam as MechaPartRootViewModel;
		if (ViewModel == null)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "MechaPartRootViewModel为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaPartRootView")));
			return;
		}
		ViewModel.CameraComponent.Init(GetDraggable(10));
		ViewModel.ResetEditState();
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnHideToggleChange);
		}
		PartSelectPanel?.RefreshByData(ViewModel);
		ResetPaintMultiSelect();
		CameraItem?.ResetState();
		ResetHideToggle();
		RefreshResetBtnVisible();
	}

	protected override void OnBeforeShow()
	{
		if (ViewModel != null)
		{
			RefreshMechaInfo();
			ApplyUiBlur((!IsPaintPanelShown) ? PartSelectPanel?.GetBlurRoot() : PaintPanel?.GetBlurRoot());
			MechaPartPaintPanel? paintPanel = PaintPanel;
			MechaSystemUtil.SetMechaState((paintPanel != null && paintPanel.IsShowOrShowing && PaintPanel.IsMultiSelecting()) ? EMechaStateType.MechaDiy : MechaSystemUtil.GetPartStateType(ViewModel.PartType));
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
		EventSystem.Instance.Add(EEventName.MechaDiyRedDotChanged, (Action)OnMechaDiyRedDotChanged);
		EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyRedDotChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MechaDiyRedDotChanged, (Action)OnMechaDiyRedDotChanged);
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyRedDotChanged);
	}

	private void OnMechaDiyRedDotChanged()
	{
		PartSelectPanel?.RefreshRedDot();
		PaintPanel?.RefreshRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		ViewModel?.RestoreModelPerformance();
		ViewModel?.CameraComponent.End();
		ViewModel = null;
		CaptionItem = null;
		PartSelectPanel = null;
		PaintPanel = null;
		CameraItem = null;
		UiBlur = null;
	}

	private void RefreshMechaInfo()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel != null)
		{
			Nullable modelConfig = MechaSystemModel.Instance.GetMechaData(ViewModel.MechaId).GetModelConfig();
			if (modelConfig.HasValue)
			{
				MechaModel valueOrDefault = modelConfig.GetValueOrDefault();
				LguiUtil.Instance.SetLocalTextNew(GetText(6), valueOrDefault.Name);
				TrySetSpriteByPath(valueOrDefault.Icon, GetSprite(5), setSize: false);
			}
		}
	}

	private void OnPartSelectTypeChange(EMechaPartType partType)
	{
		OnPartTypeChange(partType);
	}

	private void OnPaintPartTypeChange(EMechaPartType partType)
	{
		OnPartTypeChange(partType);
	}

	private void OnPartTypeChange(EMechaPartType partType)
	{
		if (ViewModel != null)
		{
			MechaSystemUtil.SetMechaState(MechaSystemUtil.GetPartStateType(partType));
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
			RefreshSaveBtn();
		}
	}

	private void ClosePaintPanel()
	{
		PaintPanel?.Hide();
		IsPaintPanelShown = false;
		RefreshResetBtnVisible();
		if (ViewModel != null)
		{
			PartSelectPanel?.RefreshByData(ViewModel);
		}
		ResetPaintMultiSelect();
		if (ViewModel != null)
		{
			MechaSystemUtil.SetMechaState(MechaSystemUtil.GetPartStateType(ViewModel.PartType));
		}
		CameraItem?.ResetState();
		SwitchCamera(isOverview: false);
		PartSelectPanel?.Show();
		ApplyUiBlur(PartSelectPanel?.GetBlurRoot());
		RefreshSaveBtn();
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
			MechaSystemUtil.SetMechaState(EMechaStateType.MechaDiy);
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
			ViewModel.CameraComponent.SwitchCamera(ViewModel.MechaId, partStateType, isOverview);
		}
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
		ViewModel?.CameraComponent.SetInputEnabled(IsHideUi);
	}

	private void PlayHideUiSequence()
	{
		UiViewSequence?.StopSequenceByKey(IsHideUi ? "UI_Show" : "UI_Hide");
		UiViewSequence?.PlayOrReplaySequenceByName(IsHideUi ? "UI_Hide" : "UI_Show");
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

	private void RefreshSaveBtn()
	{
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(!HasUnownedPreview());
		}
	}

	private bool HasUnownedPreview()
	{
		MechaPartRootViewModel? viewModel = ViewModel;
		if (viewModel == null || !viewModel.HasPreviewedPart())
		{
			return PaintPanel?.HasPreviewedPaint() ?? false;
		}
		return true;
	}

	private void OnClickSave()
	{
		if (ViewModel != null)
		{
			if (HasUnownedPreview())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_PresetSaveUnownedTips");
			}
			else
			{
				MechaSystemController.Instance.OpenPresetView(EMechaDiyPresetViewMode.Simple, ViewModel.GetSuitData());
			}
		}
	}

	private void OnClickReset()
	{
		if (ViewModel == null)
		{
			return;
		}
		MechaPartPaintPanel? paintPanel = PaintPanel;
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
		MechaPartPaintPanel? paintPanel = PaintPanel;
		if (paintPanel != null && paintPanel.IsShowOrShowing)
		{
			ClosePaintPanel();
		}
		else
		{
			CloseMe();
		}
	}
}
