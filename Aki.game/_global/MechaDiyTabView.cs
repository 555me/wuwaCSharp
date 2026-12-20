using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaDiyTabView : MechaTabViewBase
{
	private enum EComponent
	{
		NameText,
		IconSprite,
		NumberArtText,
		PartEntranceItem1,
		PartEntranceItem2,
		PartEntranceItem3,
		PartEntranceItem4,
		PartEntranceItem5,
		ChangeSceneButton,
		ChangePresetButton,
		EntranceRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePartEntranceItems_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyTabView _003C_003E4__this;

		private int _003Cindex_003E5__2;

		private MechaDiyEntranceItem _003Citem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyTabView mechaDiyTabView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Cindex_003E5__2 = 0;
					goto IL_013b;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00f3;
				IL_00f3:
				val.GetResult();
				_003Citem_003E5__3.SetPartClickCallback(mechaDiyTabView.OnPartClick);
				mechaDiyTabView.PartEntranceItems.Add(_003Citem_003E5__3);
				_003Citem_003E5__3 = null;
				goto IL_0129;
				IL_0129:
				_003Cindex_003E5__2++;
				goto IL_013b;
				IL_013b:
				if (_003Cindex_003E5__2 < mechaDiyTabView.PartEntranceSlots.Length)
				{
					UUIItem? item = mechaDiyTabView.GetItem((int)mechaDiyTabView.PartEntranceSlots[_003Cindex_003E5__2]);
					AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					if (val2 == null)
					{
						Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲Diy部件入口节点缺失", new ReadOnlySpan<(string, object)>(("槽位", (object)_003Cindex_003E5__2)));
						goto IL_0129;
					}
					_003Citem_003E5__3 = new MechaDiyEntranceItem();
					UniTask val3 = _003Citem_003E5__3.CreateByActorAsync(val2, _003Cindex_003E5__2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePartEntranceItems_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00f3;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyTabView mechaDiyTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (mechaDiyTabView.ExtraParams is MechaRootViewModel viewModel)
					{
						mechaDiyTabView.ViewModel = viewModel;
					}
					else
					{
						Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "MechaRootViewModel为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaDiyTabView")));
					}
					mechaDiyTabView.ChangeSceneButton = new MechaFunctionButtonItem();
					mechaDiyTabView.ChangeSceneButton.SetClickCallback(mechaDiyTabView.ChangeSceneClick);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						mechaDiyTabView.ChangeSceneButton.CreateThenShowByActorAsync(((UActorComponent)mechaDiyTabView.GetItem(8)).GetOwner()),
						mechaDiyTabView.CreatePartEntranceItems()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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

	private MechaRootViewModel ViewModel;

	private const int LEFT_PART_ENTRANCE_SLOT_COUNT = 2;

	private readonly EComponent[] PartEntranceSlots = new EComponent[5]
	{
		EComponent.PartEntranceItem1,
		EComponent.PartEntranceItem2,
		EComponent.PartEntranceItem3,
		EComponent.PartEntranceItem4,
		EComponent.PartEntranceItem5
	};

	private readonly List<MechaDiyEntranceItem> PartEntranceItems = new List<MechaDiyEntranceItem>();

	private int BoundModelId;

	private bool PartEntranceSlotSorted;

	private int? BoundSceneRedDotModelId;

	private MechaFunctionButtonItem? ChangeSceneButton;

	private bool PartPosComputed;

	private int ComputedCameraHandleId;

	private bool PartEntranceVisible;

	private bool PartEntranceTagReceived;

	private bool PartEntranceFollowing;

	private bool IsHideUi;

	private MechaPartRootViewModel? PartRootViewModel;

	public override bool ShouldPlayVoiceOnEnter => false;

	public override UUIItem? GetUiBlurOverrideItem()
	{
		return GetItem(10);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIArtText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(ChangePresetClick)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UiViewSequence?.AddSequenceFinishEvent("Start_2", OnPartEntranceSequenceFinish);
	}

	private void OnPartEntranceSequenceFinish(string sequenceName)
	{
		if (!IsDestroyOrDestroying && PartPosComputed && PartEntranceVisible)
		{
			PartEntranceFollowing = true;
			for (int i = 0; i < PartEntranceItems.Count; i++)
			{
				PartEntranceItems[i].StartFollow();
			}
		}
	}

	private void StopPartEntranceFollow()
	{
		if (PartEntranceFollowing)
		{
			PartEntranceFollowing = false;
			for (int i = 0; i < PartEntranceItems.Count; i++)
			{
				PartEntranceItems[i].StopFollow();
			}
		}
	}

	[AsyncStateMachine(typeof(_003CCreatePartEntranceItems_003Ed__24))]
	private UniTask CreatePartEntranceItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePartEntranceItems_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePartEntranceItems_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPartClick(EMechaPartType partType)
	{
		if (CanEnterDiy())
		{
			if (MechaSystemUtil.IsMechaDiyForbidden())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_ForbidTips");
				return;
			}
			PartRootViewModel = new MechaPartRootViewModel
			{
				PartType = partType,
				MechaId = ViewModel.GetCurSelectMechaId()
			};
			UiManager.Instance.OpenView(EUiViewName.MechaPartRootView, PartRootViewModel);
		}
	}

	protected override void OnShowUiTabViewFromView()
	{
		if (PartRootViewModel != null)
		{
			if (PartRootViewModel.HasSavedModification())
			{
				MechaSystemController.Instance.PlayOnDiySuccessVoice(PartRootViewModel.MechaId);
			}
			PartRootViewModel = null;
		}
	}

	protected override void OnBeforeShow()
	{
		ResetPartEntrancePos();
		Refresh();
	}

	protected override void OnAfterShow()
	{
		ApplyMechaPerformance();
	}

	public override void OnMechaChangedWhenShowing()
	{
		ResetPartEntrancePos();
		Refresh();
		ApplyMechaPerformance();
	}

	public override void OnHideUiChanged(bool isHideUi)
	{
		if (IsHideUi != isHideUi)
		{
			IsHideUi = isHideUi;
			PartPosComputed = false;
			UpdatePartEntranceVisible(isVisible: false);
			UiViewSequence?.StopSequenceByKey(IsHideUi ? "UI_Show" : "UI_Hide");
			UiViewSequence?.PlayOrReplaySequenceByName(IsHideUi ? "UI_Hide" : "UI_Show");
		}
	}

	private void ApplyMechaPerformance()
	{
		MechaSystemUtil.SetMechaState(ViewModel.UiModelHandle, EPerformanceMechaState.MechaDiy);
		int curSelectModelId = ViewModel.GetCurSelectModelId();
		ViewModel.CameraComponent.SwitchCamera(MechaSystemUtil.GetMechaCameraId(curSelectModelId, EMechaStateType.MechaDiy));
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MechaSceneChanged, (Action)OnMechaSceneChanged);
		EventSystem.Instance.Add(EEventName.MechaDiyRedDotChanged, (Action)OnMechaDiyRedDotChanged);
		EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyRedDotChanged);
		EventSystem.Instance.Add(EEventName.MechaShowPartEntrance, (Action)OnMechaShowPartEntrance);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MechaSceneChanged, (Action)OnMechaSceneChanged);
		EventSystem.Instance.Remove(EEventName.MechaDiyRedDotChanged, (Action)OnMechaDiyRedDotChanged);
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyRedDotChanged);
		EventSystem.Instance.Remove(EEventName.MechaShowPartEntrance, (Action)OnMechaShowPartEntrance);
	}

	private void OnMechaShowPartEntrance()
	{
		PartEntranceTagReceived = true;
		PartPosComputed = false;
	}

	private void OnMechaDiyRedDotChanged()
	{
		RefreshPartEntranceData(MechaSystemModel.Instance.GetMechaData(ViewModel.GetCurSelectMechaId()));
	}

	private void OnMechaSceneChanged()
	{
		MechaSystemUtil.AlignMechaToSceneCase(ViewModel.UiModelHandle);
		ApplyMechaPerformance();
		ResetPartEntrancePos();
	}

	protected override void OnBeforeDestroy()
	{
		PartEntranceItems.Clear();
		PartEntranceFollowing = false;
		PartRootViewModel = null;
		BoundModelId = 0;
		if (ChangeSceneButton != null && BoundSceneRedDotModelId.HasValue)
		{
			ChangeSceneButton.UnBindGivenUid(BoundSceneRedDotModelId.Value);
		}
		BoundSceneRedDotModelId = null;
		ChangeSceneButton = null;
	}

	private void Refresh()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(curSelectMechaId);
		Nullable modelConfig = mechaData.GetModelConfig();
		if (modelConfig.HasValue)
		{
			MechaModel valueOrDefault = modelConfig.GetValueOrDefault();
			LguiUtil.Instance.SetLocalTextNew(GetText(0), valueOrDefault.Name);
			SetSpriteByPath(valueOrDefault.Icon, GetSprite(1), setSize: false);
		}
		BindPartEntranceSlots(mechaData.GetModelId());
		RefreshPartEntranceData(mechaData);
		RefreshFuncButtons();
	}

	private void BindPartEntranceSlots(int modelId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (BoundModelId == modelId)
		{
			return;
		}
		BoundModelId = modelId;
		PartEntranceSlotSorted = false;
		Nullable mechaModelConfig = MechaSystemConfig.Instance.GetMechaModelConfig(modelId);
		int num;
		MechaModel val;
		if (!mechaModelConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			val = mechaModelConfig.GetValueOrDefault();
			num = val.PartEntranceSlotsLength;
		}
		int num2 = num;
		for (int i = 0; i < PartEntranceItems.Count; i++)
		{
			MechaDiyEntranceItem mechaDiyEntranceItem = PartEntranceItems[i];
			int slotIndex = mechaDiyEntranceItem.GetSlotIndex();
			int num3;
			if (slotIndex >= num2)
			{
				num3 = 0;
			}
			else
			{
				val = mechaModelConfig.Value;
				num3 = val.PartEntranceSlots(slotIndex);
			}
			int num4 = num3;
			mechaDiyEntranceItem.SetPartType((num4 > 0) ? new EMechaPartType?((EMechaPartType)num4) : ((EMechaPartType?)null));
		}
	}

	private void SortPartEntranceSlots()
	{
		bool flag = SortPartEntranceSide(isLeft: true);
		bool flag2 = SortPartEntranceSide(isLeft: false);
		if (flag | flag2)
		{
			RefreshPartEntranceData(MechaSystemModel.Instance.GetMechaData(ViewModel.GetCurSelectMechaId()));
		}
	}

	private bool SortPartEntranceSide(bool isLeft)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		List<MechaDiyEntranceItem> list = new List<MechaDiyEntranceItem>();
		List<(EMechaPartType, float)> list2 = new List<(EMechaPartType, float)>();
		for (int i = 0; i < PartEntranceItems.Count; i++)
		{
			MechaDiyEntranceItem mechaDiyEntranceItem = PartEntranceItems[i];
			if (mechaDiyEntranceItem.GetSlotIndex() < 2 == isLeft)
			{
				list.Add(mechaDiyEntranceItem);
				EMechaPartType? partType = mechaDiyEntranceItem.GetPartType();
				if (partType.HasValue)
				{
					EMechaPartType valueOrDefault = partType.GetValueOrDefault();
					float item = MechaSystemUtil.GetPartLguiPos(ViewModel.UiModelHandle, (int)valueOrDefault)?.Y ?? float.MinValue;
					list2.Add((valueOrDefault, item));
				}
			}
		}
		list2.Sort(((EMechaPartType PartType, float PosY) a, (EMechaPartType PartType, float PosY) b) => b.PosY.CompareTo(a.PosY));
		bool result = false;
		for (int num = 0; num < list.Count; num++)
		{
			EMechaPartType? eMechaPartType = ((num < list2.Count) ? new EMechaPartType?(list2[num].Item1) : ((EMechaPartType?)null));
			if (list[num].GetPartType() != eMechaPartType)
			{
				list[num].SetPartType(eMechaPartType);
				result = true;
			}
		}
		return result;
	}

	private void RefreshFuncButtons()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		MechaSystemUiParams mechaSystemUiParams = ViewModel.GetMechaSystemUiParams();
		ChangeSceneButton?.SetUiActive(mechaSystemUiParams?.SwitchScene ?? false);
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(mechaSystemUiParams?.PresetEntrance ?? false);
			}
		}
		RefreshSceneButtonRedDot();
	}

	private void RefreshSceneButtonRedDot()
	{
		if (ChangeSceneButton != null)
		{
			if (BoundSceneRedDotModelId.HasValue)
			{
				ChangeSceneButton.UnBindGivenUid(BoundSceneRedDotModelId.Value);
				BoundSceneRedDotModelId = null;
			}
			int curSelectMechaId = ViewModel.GetCurSelectMechaId();
			if (MechaSystemModel.Instance.CanShowDevelopRedDot(ViewModel.GetMechaSystemMode(), curSelectMechaId))
			{
				BoundSceneRedDotModelId = curSelectMechaId;
				ChangeSceneButton.BindGivenUid(ERedDotName.MechaSceneButton, curSelectMechaId);
			}
			else
			{
				ChangeSceneButton.SetRedDotVisible(isVisible: false);
			}
		}
	}

	private void RefreshPartEntranceData(MechaBaseData mechaData)
	{
		bool clickable = CanEnterDiy();
		for (int i = 0; i < PartEntranceItems.Count; i++)
		{
			PartEntranceItems[i].RefreshByData(mechaData, ViewModel.UiModelHandle);
			PartEntranceItems[i].SetClickable(clickable);
		}
	}

	public void SetPartEntranceVisible(bool isVisible)
	{
		for (int i = 0; i < PartEntranceItems.Count; i++)
		{
			PartEntranceItems[i].SetUiActive(isVisible && PartEntranceItems[i].IsSlotUsed());
		}
	}

	public void RefreshPartEntrancePos()
	{
		if (!IsDestroyOrDestroying)
		{
			for (int i = 0; i < PartEntranceItems.Count; i++)
			{
				PartEntranceItems[i].RefreshPos();
			}
		}
	}

	protected override void OnTickUiTabViewBase(float deltaTime)
	{
		if (IsDestroyOrDestroying || ViewModel == null || PartEntranceItems.Count <= 0 || IsHideUi)
		{
			return;
		}
		int num = UiCameraModel.Instance.GetLastHandleData()?.GetHandleId() ?? 0;
		if (PartPosComputed && num != ComputedCameraHandleId)
		{
			PartPosComputed = false;
		}
		if (PartPosComputed)
		{
			UpdatePartEntranceLine();
			return;
		}
		UpdatePartEntranceVisible(isVisible: false);
		if (IsCameraSettled() && IsPoseSettled())
		{
			if (!PartEntranceSlotSorted)
			{
				PartEntranceSlotSorted = true;
				SortPartEntranceSlots();
			}
			RefreshPartEntrancePos();
			PartPosComputed = true;
			ComputedCameraHandleId = num;
			UpdatePartEntranceVisible(isVisible: true);
		}
	}

	private static bool IsCameraSettled()
	{
		if (!UiCameraModel.Instance.IsPlayingAnimation())
		{
			return !UiCameraModel.Instance.IsPlayingBlendInSequence();
		}
		return false;
	}

	private bool IsPoseSettled()
	{
		if (!PartEntranceTagReceived)
		{
			return MechaSystemUtil.IsMechaDiyLooping(ViewModel.UiModelHandle);
		}
		return true;
	}

	private void ResetPartEntrancePos()
	{
		PartPosComputed = false;
		PartEntranceTagReceived = false;
		UpdatePartEntranceVisible(isVisible: false);
	}

	private void UpdatePartEntranceVisible(bool isVisible)
	{
		if (PartEntranceVisible != isVisible)
		{
			PartEntranceVisible = isVisible;
			SetPartEntranceVisible(isVisible);
			if (isVisible)
			{
				UiViewSequence?.PlayOrReplaySequenceByName("Start_2");
				UiViewSequence?.PlayOrReplaySequenceByName("Start_3");
			}
			else
			{
				StopPartEntranceFollow();
			}
		}
	}

	private void UpdatePartEntranceLine()
	{
		for (int i = 0; i < PartEntranceItems.Count; i++)
		{
			PartEntranceItems[i].UpdateLine();
		}
	}

	private bool CanEnterDiy()
	{
		if (ViewModel != null)
		{
			return ViewModel.GetMechaSystemUiParams()?.DiyEntrance ?? false;
		}
		return false;
	}

	private void ChangeSceneClick()
	{
		UiManager.Instance.OpenView(EUiViewName.MechaScenePopupView);
	}

	private void ChangePresetClick()
	{
		if (MechaSystemUtil.IsMechaDiyForbidden())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_ForbidTips");
		}
		else
		{
			MechaSystemController.Instance.OpenPresetView(EMechaDiyPresetViewMode.Full, MechaSystemModel.Instance.GetMechaData(ViewModel.GetCurSelectMechaId()).GetSuitData());
		}
	}
}
