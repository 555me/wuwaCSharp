using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoAttach;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaDiyPresetFullView : MechaDiyPresetViewBase
{
	private enum EApplyState
	{
		Idle,
		WaitingResponse,
		WaitingEquipped,
		EquippedBeforeResponse
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadRecommendedPresetCurvesAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<(UCurveFloat, UCurveFloat)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<(UCurveFloat, UCurveFloat)> val;
				if (num != 0)
				{
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Curve_MechaCard_Scale"), (EResourceLoadPriority)100);
					LoadAsyncPromise<UCurveFloat> loadAsyncPromise2 = new LoadAsyncPromise<UCurveFloat>(UiResourceConfig.Instance.GetResourcePath("Curve_MechaCard_Alpha"), (EResourceLoadPriority)100);
					val = UniTask.WhenAll<UCurveFloat, UCurveFloat>(loadAsyncPromise.Promise, loadAsyncPromise2.Promise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(UCurveFloat, UCurveFloat)>, _003CLoadRecommendedPresetCurvesAsync_003Ed__31>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				(MechaDiyRecommendedPresetItem.ScaleCurve, MechaDiyRecommendedPresetItem.AlphaCurve) = val.GetResult();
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyPresetFullView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyPresetFullView mechaDiyPresetFullView = _003C_003E4__this;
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
						goto IL_00ca;
					}
					val2 = ((MechaDiyPresetViewBase)mechaDiyPresetFullView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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
				val2 = mechaDiyPresetFullView.LoadRecommendedPresetCurvesAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_00ca;
				IL_00ca:
				val.GetResult();
				mechaDiyPresetFullView.InitRecommendedPresetList();
				EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)mechaDiyPresetFullView.OnEquippedChangedWhileApplying);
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

	private const int RECOMMENDED_PRESET_SHOW_NUM = 5;

	private const float RECOMMENDED_PRESET_GAP = -265f;

	private const float APPLY_RESPONSE_TIMEOUT_MS = 5000f;

	private const float APPLY_FINALIZE_TIMEOUT_MS = 5000f;

	private EApplyState ApplyState;

	private int ApplyModelId;

	private TimerHandle? ApplyTimeoutTimer;

	private readonly MechaDiyRecommendedPresetData RecommendedPresetData = new MechaDiyRecommendedPresetData();

	private NoCircleAttachView<MechaPresetPlanData, MechaDiyRecommendedPresetItem>? RecommendedPresetList;

	private readonly List<MechaDiyRecommendedPresetItem> HierarchySortBuffer = new List<MechaDiyRecommendedPresetItem>();

	private int LastSelectedRecommendedIndex = -1;

	private bool IsApplying => ApplyState != EApplyState.Idle;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		BtnBindInfo.AddRange(new _003C_003Ez__ReadOnlyArray<(int, Delegate)>(new (int, Delegate)[3]
		{
			(16, new Action(OnClickRecommendedPresetLeft)),
			(15, new Action(OnClickRecommendedPresetRight)),
			(19, new Action(OpenRecommendedPresetExpandView))
		}));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		RefreshModeToggleState();
	}

	protected override void OnBeforeHide()
	{
		CloseRecommendedPresetExpandView();
		base.OnBeforeHide();
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)OnEquippedChangedWhileApplying);
		EndApplyPending();
		CloseRecommendedPresetExpandView();
		RecommendedPresetList?.Clear();
		RecommendedPresetList = null;
		base.OnBeforeDestroy();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (!IsShowOrShowing || IsDestroyOrDestroying || configParams == null || configParams.Length != 1 || configParams[0] != "Recommend")
		{
			return null;
		}
		UUIItem item = GetItem(1);
		if (item == null || !item.IsUIActiveInHierarchy())
		{
			return null;
		}
		return new UUIItem[2] { item, item };
	}

	protected override void OnPresetTabClicked(EMechaDiyPresetMode mode)
	{
		if (CurrentMode != mode)
		{
			SwitchPresetMode(mode);
			if (mode == EMechaDiyPresetMode.Recommended)
			{
				PlaySwitch1Sequence();
				PlayScrollSequence();
			}
			else
			{
				PlaySwitch1Sequence();
				PlayScrollSequence(left: false);
			}
		}
	}

	protected override void RefreshData()
	{
		base.RefreshData();
		RecommendedPresetData.SetBaseSuit(CurrentSuitData);
		RecommendedPresetData.Refresh(CurrentSuitData.GetModelId());
	}

	protected override void RefreshView()
	{
		base.RefreshView();
		RefreshModeToggleState();
		ReloadRecommendedPresetList();
		RefreshPresetModeState();
		RefreshRecommendedArrowVisibility();
		RefreshRecommendedButtonVisibility();
	}

	protected override MechaDiyPresetDataBase GetCurrentPresetData()
	{
		if (CurrentMode != EMechaDiyPresetMode.Recommended)
		{
			return base.GetCurrentPresetData();
		}
		return RecommendedPresetData;
	}

	protected override MechaSuitData? GetCurrentPreviewSuitData()
	{
		if (CurrentMode != EMechaDiyPresetMode.Recommended)
		{
			return base.GetCurrentPreviewSuitData();
		}
		return RecommendedPresetData.GetCurrentPreset()?.GetSuitData();
	}

	protected override bool ShouldShowPresetModel(MechaPresetPlanData? preset)
	{
		if (CurrentMode == EMechaDiyPresetMode.Recommended)
		{
			return RecommendedPresetData.ShouldShowModel(preset);
		}
		return true;
	}

	protected override EMechaDiyPresetActionButtonState GetActionButtonState(bool hasPreset)
	{
		if (CurrentMode != EMechaDiyPresetMode.Recommended)
		{
			return base.GetActionButtonState(hasPreset);
		}
		MechaPresetPlanData selectedPreset = GetSelectedPreset();
		if (!hasPreset || selectedPreset == null)
		{
			return EMechaDiyPresetActionButtonState.Hidden;
		}
		if (!MechaSystemUtil.HasAnyApplicablePresetContent(selectedPreset))
		{
			return EMechaDiyPresetActionButtonState.NotApplicable;
		}
		return EMechaDiyPresetActionButtonState.Apply;
	}

	protected override bool CanDeleteSelectedPreset(bool hasPreset)
	{
		if (CurrentMode == EMechaDiyPresetMode.Custom)
		{
			return base.CanDeleteSelectedPreset(hasPreset);
		}
		return false;
	}

	protected override bool IsPresetEditEntranceEnabled()
	{
		return true;
	}

	protected override void ApplySelectedPreset()
	{
		MechaPresetPlanData preset = GetSelectedPreset();
		if (preset == null || IsApplying)
		{
			return;
		}
		bool flag = CurrentMode == EMechaDiyPresetMode.Recommended;
		int officialPresetId = (flag ? preset.GetId() : 0);
		int playerPresetId = ((!flag) ? preset.GetId() : 0);
		int modelId = CurrentSuitData?.GetModelId() ?? preset.GetModelId();
		if (MechaSystemUtil.HasUnownedPresetContent(preset.GetSuitData()))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MechaDiyPresetApplyIncompleteConfirm);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				StartApplyPreset(officialPresetId, playerPresetId, modelId, preset.GetSuitData());
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			StartApplyPreset(officialPresetId, playerPresetId, modelId, preset.GetSuitData());
		}
	}

	private void StartApplyPreset(int officialPresetId, int playerPresetId, int modelId, MechaSuitData? presetSuitData)
	{
		if (IsDestroyOrDestroying || IsApplying)
		{
			return;
		}
		ApplyState = EApplyState.WaitingResponse;
		ApplyModelId = modelId;
		StartApplyTimeout(5000f);
		SetRequesting(requesting: true);
		RefreshCurrentActionButtonState();
		MechaSystemController.Instance.RequestApplyPreset(officialPresetId, playerPresetId, (bool success, IReadOnlyList<int>? _) =>
		{
			if (!IsDestroyOrDestroying && IsApplying)
			{
				if (!success)
				{
					EndApplyPending();
					SetRequesting(requesting: false);
					RefreshCurrentActionButtonState();
				}
				else
				{
					MarkPresetApplied();
					MechaSystemModel.Instance.MarkSuitItemsViewed(presetSuitData);
					if (ApplyState == EApplyState.EquippedBeforeResponse)
					{
						FinalizeApply();
					}
					else
					{
						ApplyState = EApplyState.WaitingEquipped;
						StartApplyTimeout(5000f);
					}
				}
			}
		});
	}

	[AsyncStateMachine(typeof(_003CLoadRecommendedPresetCurvesAsync_003Ed__31))]
	private UniTask LoadRecommendedPresetCurvesAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadRecommendedPresetCurvesAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadRecommendedPresetCurvesAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitRecommendedPresetList()
	{
		RecommendedPresetList = new NoCircleAttachView<MechaPresetPlanData, MechaDiyRecommendedPresetItem>(((UActorComponent)GetItem(17)).GetOwner());
		RecommendedPresetList.SetItemSelectMode(EAttachMode.EndMove);
		RecommendedPresetList.CreateItems(((UActorComponent)GetItem(18)).GetOwner(), -265f, CreateRecommendedPresetItem);
		RecommendedPresetList.SetShowItemNum(5);
		RecommendedPresetList.SetMoveItemsCallback(RefreshRecommendedPresetHierarchy);
		GetItem(18).SetUIActive(false);
	}

	private void RefreshRecommendedPresetHierarchy()
	{
		List<MechaDiyRecommendedPresetItem> list = RecommendedPresetList?.GetItems();
		if (list != null && list.Count > 1)
		{
			HierarchySortBuffer.Clear();
			HierarchySortBuffer.AddRange(list);
			HierarchySortBuffer.Sort((MechaDiyRecommendedPresetItem a, MechaDiyRecommendedPresetItem b) =>
			{
				float value = Math.Abs(a.GetMovePercentage() - 0.5f);
				int num2 = Math.Abs(b.GetMovePercentage() - 0.5f).CompareTo(value);
				return (num2 == 0) ? b.GetMovePercentage().CompareTo(a.GetMovePercentage()) : num2;
			});
			for (int num = 0; num < HierarchySortBuffer.Count; num++)
			{
				HierarchySortBuffer[num].SetHierarchyIndex(num);
			}
		}
	}

	private MechaDiyRecommendedPresetItem CreateRecommendedPresetItem(AActor actor, int index, int showNum)
	{
		MechaDiyRecommendedPresetItem mechaDiyRecommendedPresetItem = new MechaDiyRecommendedPresetItem(actor);
		mechaDiyRecommendedPresetItem.SetClickCallback(OnRecommendedPresetClicked);
		mechaDiyRecommendedPresetItem.SetSelectCallback(OnRecommendedPresetSelected);
		return mechaDiyRecommendedPresetItem;
	}

	private void ReloadRecommendedPresetList()
	{
		if (RecommendedPresetList != null)
		{
			IReadOnlyList<MechaPresetPlanData> presetPlans = RecommendedPresetData.GetPresetPlans();
			if (presetPlans.Count == 0)
			{
				LastSelectedRecommendedIndex = -1;
				GetItem(14).SetUIActive(false);
				RefreshRecommendedArrowVisibility();
			}
			else
			{
				GetItem(14).SetUIActive(CurrentMode == EMechaDiyPresetMode.Recommended);
				LastSelectedRecommendedIndex = RecommendedPresetData.GetCurIndex();
				RecommendedPresetList.ReloadView(presetPlans.Count, NoLinq.ToArray<MechaPresetPlanData>((IEnumerable<MechaPresetPlanData>)presetPlans), RecommendedPresetData.GetCurIndex());
			}
		}
	}

	private void SwitchPresetMode(EMechaDiyPresetMode mode)
	{
		if (CurrentMode != mode)
		{
			CurrentMode = mode;
			RefreshView();
			PreviewCurrentSelection();
		}
	}

	private void RefreshPresetModeState()
	{
		bool flag = CurrentMode == EMechaDiyPresetMode.Recommended;
		bool flag2 = RecommendedPresetData.GetPresetPlans().Count > 0;
		GetItem(13).SetUIActive(!flag);
		GetItem(14).SetUIActive(flag & flag2);
		if (flag)
		{
			MechaPresetPlanData currentPreset = RecommendedPresetData.GetCurrentPreset();
			RefreshCurrentPresetState(currentPreset);
			RefreshActionButtonState(currentPreset != null);
		}
	}

	private void RefreshModeToggleState()
	{
		bool flag = CurrentMode == EMechaDiyPresetMode.Recommended;
		CustomPresetTab.SetUiActive(visibility: true);
		RecommendedPresetTab.SetUiActive(visibility: true);
		SinglePresetTab.SetUiActive(visibility: false);
		CustomPresetTab.Refresh(EMechaDiyPresetMode.Custom, !flag);
		RecommendedPresetTab.Refresh(EMechaDiyPresetMode.Recommended, flag);
	}

	private void RefreshRecommendedArrowVisibility()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaPresetPlanData> presetPlans = RecommendedPresetData.GetPresetPlans();
		int curIndex = RecommendedPresetData.GetCurIndex();
		bool flag = CurrentMode == EMechaDiyPresetMode.Recommended && presetPlans.Count > 1;
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(flag && curIndex > 0);
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(flag && curIndex >= 0 && curIndex < presetPlans.Count - 1);
	}

	private void RefreshRecommendedButtonVisibility()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = CurrentMode == EMechaDiyPresetMode.Recommended && RecommendedPresetData.GetPresetPlans().Count > 0;
		((ULGUIBehaviour)GetButton(19)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void OpenRecommendedPresetExpandView()
	{
		if (RecommendedPresetData.GetPresetPlans().Count == 0)
		{
			return;
		}
		MechaDiyRecommendedPresetExpandViewData mechaDiyRecommendedPresetExpandViewData = new MechaDiyRecommendedPresetExpandViewData(RecommendedPresetData, OnExpandRecommendedPresetSelected);
		if (UiManager.Instance.IsViewOpen(EUiViewName.MechaDiyRecommendedPresetExpandView))
		{
			if (UiManager.Instance.GetViewByName(EUiViewName.MechaDiyRecommendedPresetExpandView) is MechaDiyRecommendedPresetExpandView mechaDiyRecommendedPresetExpandView)
			{
				mechaDiyRecommendedPresetExpandView.Refresh(mechaDiyRecommendedPresetExpandViewData);
			}
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.MechaDiyRecommendedPresetExpandView, mechaDiyRecommendedPresetExpandViewData);
		}
	}

	private void CloseRecommendedPresetExpandView()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.MechaDiyRecommendedPresetExpandView))
		{
			UiManager.Instance.CloseView(EUiViewName.MechaDiyRecommendedPresetExpandView);
		}
	}

	private void OnExpandRecommendedPresetSelected(int index, int presetId)
	{
		UiManager.Instance.CloseView(EUiViewName.MechaDiyRecommendedPresetExpandView, (bool success) =>
		{
			if (success)
			{
				IReadOnlyList<MechaPresetPlanData> presetPlans = RecommendedPresetData.GetPresetPlans();
				if (index >= 0 && index < presetPlans.Count && presetPlans[index].GetId() == presetId && RecommendedPresetList != null)
				{
					RecommendedPresetList.AttachToIndex(index);
				}
			}
		});
	}

	private void OnRecommendedPresetClicked(int index)
	{
		if (index >= 0 && index < RecommendedPresetData.GetPresetPlans().Count && RecommendedPresetList != null && !RecommendedPresetList.MovingState() && !RecommendedPresetList.IsVelocityMoveState())
		{
			RecommendedPresetList.AttachToIndex(index);
		}
	}

	private void OnRecommendedPresetSelected(int index)
	{
		if (RecommendedPresetData.GetCurIndex() != index && index >= 0 && index < RecommendedPresetData.GetPresetPlans().Count && RecommendedPresetData.TrySetCurIndex(index) && CurrentMode == EMechaDiyPresetMode.Recommended)
		{
			RefreshCurrentPresetState(RecommendedPresetData.GetCurrentPreset());
			RefreshCurrentActionButtonState();
			RefreshRecommendedArrowVisibility();
			PreviewCurrentSelection();
			if (index != LastSelectedRecommendedIndex)
			{
				LastSelectedRecommendedIndex = index;
				PlaySwitch2Sequence();
			}
		}
	}

	private void OnClickRecommendedPresetLeft()
	{
		if (RecommendedPresetData.GetCurIndex() > 0 && RecommendedPresetList != null && !RecommendedPresetList.MovingState() && !RecommendedPresetList.IsVelocityMoveState())
		{
			RecommendedPresetList.AttachToNextItem(-1);
		}
	}

	private void OnClickRecommendedPresetRight()
	{
		int curIndex = RecommendedPresetData.GetCurIndex();
		if (curIndex >= 0 && curIndex < RecommendedPresetData.GetPresetPlans().Count - 1 && RecommendedPresetList != null && !RecommendedPresetList.MovingState() && !RecommendedPresetList.IsVelocityMoveState())
		{
			RecommendedPresetList.AttachToNextItem(1);
		}
	}

	private void OnEquippedChangedWhileApplying()
	{
		switch (ApplyState)
		{
		case EApplyState.WaitingResponse:
			ApplyState = EApplyState.EquippedBeforeResponse;
			break;
		case EApplyState.WaitingEquipped:
			FinalizeApply();
			break;
		}
	}

	private void FinalizeApply()
	{
		if (!IsApplying)
		{
			return;
		}
		EndApplyPending();
		if (!IsPreviewModelActive)
		{
			SetRequesting(requesting: false);
			return;
		}
		MechaModelLoadParam param = MechaSystemModel.Instance.GetMechaData(ApplyModelId).BuildLoadParam();
		MechaSystemUtil.LoadMecha(PreviewModelHandle, param, (UiModelBase _) =>
		{
			if (!IsDestroyOrDestroying && IsPreviewModelActive)
			{
				CloseRootView();
			}
		});
	}

	private void EndApplyPending()
	{
		ApplyState = EApplyState.Idle;
		StopApplyTimeout();
	}

	private void StartApplyTimeout(float intervalMs)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		StopApplyTimeout();
		ApplyTimeoutTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnApplyTimeout();
		}), intervalMs, (Stat)null, (string)null, true, 1f);
	}

	private void StopApplyTimeout()
	{
		if (ApplyTimeoutTimer != null && TimerSystem.Instance.Has(ApplyTimeoutTimer))
		{
			TimerSystem.Instance.Remove(ApplyTimeoutTimer);
		}
		ApplyTimeoutTimer = null;
	}

	private void OnApplyTimeout()
	{
		ApplyTimeoutTimer = null;
		if (!IsDestroyOrDestroying)
		{
			switch (ApplyState)
			{
			case EApplyState.WaitingResponse:
			case EApplyState.EquippedBeforeResponse:
				EndApplyPending();
				SetRequesting(requesting: false);
				RefreshCurrentActionButtonState();
				break;
			case EApplyState.WaitingEquipped:
				FinalizeApply();
				break;
			}
		}
	}
}
