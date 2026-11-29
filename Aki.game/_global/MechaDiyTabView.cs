using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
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
	private struct _003CCreatePartEntranceItems_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyTabView _003C_003E4__this;

		private int _003Cindex_003E5__2;

		private MechaDiyEntranceItem _003Citem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaDiyTabView mechaDiyTabView = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Cindex_003E5__2 = 0;
					goto IL_0149;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0101;
				IL_0101:
				val.GetResult();
				_003Citem_003E5__3.SetPartClickCallback(mechaDiyTabView.OnPartClick);
				mechaDiyTabView.PartEntranceItems.Add(_003Citem_003E5__3);
				_003Citem_003E5__3 = null;
				goto IL_0137;
				IL_0137:
				_003Cindex_003E5__2++;
				goto IL_0149;
				IL_0149:
				if (_003Cindex_003E5__2 < mechaDiyTabView.PartEntranceInfos.Length)
				{
					(EComponent Component, EMechaPartType PartType) tuple = mechaDiyTabView.PartEntranceInfos[_003Cindex_003E5__2];
					EComponent item = tuple.Component;
					EMechaPartType item2 = tuple.PartType;
					UUIItem? item3 = mechaDiyTabView.GetItem((int)item);
					AActor val2 = ((item3 != null) ? ((UActorComponent)item3).GetOwner() : null);
					if (val2 == null)
					{
						Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲Diy部件入口节点缺失", new ReadOnlySpan<(string, object)>(("部位", (object)item2)));
						goto IL_0137;
					}
					_003Citem_003E5__3 = new MechaDiyEntranceItem();
					UniTask val3 = _003Citem_003E5__3.CreateByActorAsync(val2, item2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreatePartEntranceItems_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_0101;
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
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
					UniTask val = mechaDiyTabView.CreatePartEntranceItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	private readonly (EComponent Component, EMechaPartType PartType)[] PartEntranceInfos = new (EComponent, EMechaPartType)[5]
	{
		(EComponent.PartEntranceItem1, EMechaPartType.Head),
		(EComponent.PartEntranceItem2, EMechaPartType.Weapon),
		(EComponent.PartEntranceItem3, EMechaPartType.UpperBody),
		(EComponent.PartEntranceItem4, EMechaPartType.LowerBody),
		(EComponent.PartEntranceItem5, EMechaPartType.Propeller)
	};

	private readonly List<MechaDiyEntranceItem> PartEntranceItems = new List<MechaDiyEntranceItem>();

	private bool PartPosComputed;

	private int ComputedCameraHandleId;

	private bool PartEntranceVisible;

	private bool PartEntranceTagReceived;

	private bool PartEntranceFollowing;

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
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(8, new Action(ChangeSceneClick)),
			(9, new Action(ChangePresetClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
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

	[AsyncStateMachine(typeof(_003CCreatePartEntranceItems_003Ed__18))]
	private UniTask CreatePartEntranceItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreatePartEntranceItems_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreatePartEntranceItems_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnPartClick(EMechaPartType partType)
	{
		if (CanEnterDiy())
		{
			if (MechaSystemUtil.IsMechaSummoned())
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
			if (PartRootViewModel.HasModified())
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

	private void ApplyMechaPerformance()
	{
		MechaSystemUtil.SetMechaState(EMechaStateType.MechaDiy);
		int curSelectModelId = ViewModel.GetCurSelectModelId();
		ViewModel.CameraComponent.SwitchCamera(curSelectModelId, EMechaStateType.MechaDiy);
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
		MechaSystemUtil.AlignMechaToSceneCase();
		ApplyMechaPerformance();
		ResetPartEntrancePos();
	}

	protected override void OnBeforeDestroy()
	{
		PartEntranceItems.Clear();
		PartEntranceFollowing = false;
		PartRootViewModel = null;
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
		RefreshPartEntranceData(mechaData);
		RefreshFuncButtons();
	}

	private void RefreshFuncButtons()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		MechaSystemUiParams mechaSystemUiParams = ViewModel.GetMechaSystemUiParams();
		UUIButtonComponent? button = GetButton(8);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(mechaSystemUiParams?.SwitchScene ?? false);
			}
		}
		UUIButtonComponent? button2 = GetButton(9);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(mechaSystemUiParams?.PresetEntrance ?? false);
			}
		}
	}

	private void RefreshPartEntranceData(MechaBaseData mechaData)
	{
		bool clickable = CanEnterDiy();
		for (int i = 0; i < PartEntranceItems.Count; i++)
		{
			PartEntranceItems[i].RefreshByData(mechaData);
			PartEntranceItems[i].SetClickable(clickable);
		}
	}

	public void SetPartEntranceVisible(bool isVisible)
	{
		for (int i = 0; i < PartEntranceItems.Count; i++)
		{
			PartEntranceItems[i].SetUiActive(isVisible);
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
		if (IsDestroyOrDestroying || ViewModel == null || PartEntranceItems.Count <= 0)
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
			return MechaSystemUtil.IsMechaDiyLooping();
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
		if (MechaSystemUtil.IsMechaSummoned())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("MechaDiy_ForbidTips");
		}
		else
		{
			MechaSystemController.Instance.OpenPresetView(EMechaDiyPresetViewMode.Full, MechaSystemModel.Instance.GetMechaData(ViewModel.GetCurSelectMechaId()).GetSuitData());
		}
	}
}
