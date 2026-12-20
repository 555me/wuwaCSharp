using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.View;
using Aki.Game.Module.MechaSystem.View.Item;
using Aki.Game.Module.VehicleSystem;
using Aki.Game.Module.VehicleSystem.View.Item;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaRootView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo), IUiViewCameraBehavior
{
	private enum EComponent
	{
		SubViewRootItem,
		CaptionItem,
		SwitchButton,
		TestPnl,
		MechaList,
		HideToggle,
		DragPnl,
		GamepadPnl
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaRootView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaRootView mechaRootView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaRootView.SwitchButton = new VehicleSwitchButtonItem(EFunctionType.MechaDevelop);
					mechaRootView.MechaListComponent = new MechaListComponent();
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						MechaSystemController.Instance.RequestGrowthInfoAsync(),
						MechaSystemController.Instance.RequestDiyInfoAsync(),
						mechaRootView.SwitchButton.CreateThenShowByActorAsync(((UActorComponent)mechaRootView.GetItem(2)).GetOwner()),
						mechaRootView.MechaListComponent.CreateThenShowByActorAsync(((UActorComponent)mechaRootView.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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
				mechaRootView.MechaListComponent.SetSelectCallback(mechaRootView.OnMechaSelected);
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

	private SkeletalObserverHandle? VehicleSkeletalHandle;

	private List<UiDynamicTab> TabDataList = new List<UiDynamicTab>();

	private TabComponentWithCaptionItem<CommonTabItem>? CaptionItem;

	private VehicleSwitchButtonItem SwitchButton;

	private TabViewComponent<UiDynamicTab>? TabViewComponent;

	private MechaListComponent? MechaListComponent;

	private MechaRootViewModel? ViewModel;

	private bool IsHideUi;

	private double? LastClickTime;

	private bool IsEnterVoiceHandled;

	private TsUiBlur? UiBlur;

	private MechaTabViewBase? UiBlurTabView;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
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

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		EMechaStateType tabCameraState = GetTabCameraState();
		if (ViewModel == null || tabCameraState == EMechaStateType.None || !ViewModel.CameraComponent.PushViewCamera(MechaSystemUtil.GetMechaCameraId(ViewModel.GetCurSelectModelId(), tabCameraState), viewName.ToString(), viewId, operationType == EUiCameraHandleOperationType.Blend))
		{
			UiCameraController.Instance.PushCameraHandleByOpenView(viewName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		UiCameraController.Instance.PopCameraHandleByCloseView(viewName, nextViewName, closeViewId, operationType);
	}

	private EMechaStateType GetTabCameraState()
	{
		EUiTabViewName? preferredTabName = GetPreferredTabName();
		if (!preferredTabName.HasValue)
		{
			return EMechaStateType.None;
		}
		if (preferredTabName == EUiTabViewName.MechaDiyTabView)
		{
			return EMechaStateType.MechaDiy;
		}
		return EMechaStateType.MechaIdle;
	}

	private EUiTabViewName? GetPreferredTabName()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return null;
		}
		List<UiDynamicTab> list = ((TabDataList.Count > 0) ? TabDataList : ViewModel.GetMechaTabDataList());
		if (list.Count == 0)
		{
			return null;
		}
		EUiTabViewName? curSelectTabName = ViewModel.GetCurSelectTabName();
		int index = Math.Max(list.FindIndex((UiDynamicTab tabData) =>
		{
			EUiTabViewName value = (EUiTabViewName)tabData.ChildViewName;
			EUiTabViewName? eUiTabViewName = curSelectTabName;
			return value == eUiTabViewName;
		}), 0);
		UiDynamicTab val = list[index];
		return (EUiTabViewName)val.ChildViewName;
	}

	protected override void OnStart()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		ViewModel = OpenParam as MechaRootViewModel;
		if (ViewModel == null)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "MechaRootViewModel为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaRootView")));
			return;
		}
		ViewModel.CameraComponent.Init(GetDraggable(6));
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
		ApplyUiBlur(null);
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnHideToggleChange);
		}
		InitCaptionItem();
		RefreshMechaList();
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (MechaSystemUtil.CreateMecha(ref VehicleSkeletalHandle))
		{
			MechaSystemUtil.AlignMechaToSceneCase(VehicleSkeletalHandle);
			ViewModel.UiModelHandle = VehicleSkeletalHandle;
			ViewModel.CameraComponent.SetModelHandle(VehicleSkeletalHandle);
			MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(ViewModel.GetCurSelectMechaId());
			MechaSystemUtil.LoadMecha(VehicleSkeletalHandle, mechaData.BuildLoadParam());
		}
	}

	protected override void OnBeforeShow()
	{
		MechaSystemUtil.ShowMecha(VehicleSkeletalHandle, isShow: true);
		ResetHideToggle();
		RefreshTabList();
		RefreshTabRedDotBindings();
		TabViewComponent?.SetCurrentTabViewState(bShow: true);
		RefreshUiBlur();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MechaDiyRedDotChanged, (Action)RefreshTabRedDotBindings);
		EventSystem.Instance.Add(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyEquippedChange);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MechaDiyRedDotChanged, (Action)RefreshTabRedDotBindings);
		EventSystem.Instance.Remove(EEventName.MechaDiyEquippedChange, (Action)OnMechaDiyEquippedChange);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override UniTask OnPlayingCloseSequenceAsync()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (TabViewComponent?.GetCurrentTabView() is MechaTabViewBase mechaTabViewBase)
		{
			return mechaTabViewBase.PlayCloseSequenceAsync();
		}
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeHide()
	{
		if (ViewModel != null)
		{
			ViewModel.UiModelHandle = null;
			ViewModel.CameraComponent.SetInputEnabled(isEnabled: false);
		}
	}

	protected override void OnAfterHide()
	{
		TabViewComponent?.SetCurrentTabViewState(bShow: false);
		UiBlurTabView = null;
		ApplyUiBlur(null);
	}

	protected override void OnBeforeDestroy()
	{
		if (CaptionItem != null)
		{
			CaptionItem.Destroy();
			CaptionItem = null;
		}
		if (SwitchButton != null)
		{
			SwitchButton.Destroy();
			SwitchButton = null;
		}
		if (TabViewComponent != null)
		{
			TabViewComponent.DestroyTabViewComponent();
			TabViewComponent = null;
		}
		if (MechaListComponent != null)
		{
			MechaListComponent.Destroy();
			MechaListComponent = null;
		}
		ViewModel?.CameraComponent.End();
		if (ViewModel != null)
		{
			ViewModel.UiModelHandle = null;
		}
		ViewModel = null;
		UiBlurTabView = null;
		UiBlur = null;
		MechaSystemUtil.DestroyMecha(VehicleSkeletalHandle);
		VehicleSkeletalHandle = null;
	}

	protected override void OnTick(float delta)
	{
		RefreshUiBlur();
		if (TabViewComponent?.GetCurrentTabView() is MechaTabViewBase mechaTabViewBase)
		{
			mechaTabViewBase.OnTick(delta);
		}
	}

	public override string GetBlackScreenStyleOnOpen()
	{
		if (!VehicleSystemController.Instance.IsSwitchingVehicleFunction())
		{
			return base.GetBlackScreenStyleOnOpen();
		}
		return "VehicleSwitch";
	}

	private void RefreshUiBlur()
	{
		MechaTabViewBase mechaTabViewBase = TabViewComponent?.GetCurrentTabView() as MechaTabViewBase;
		if (mechaTabViewBase == null || !mechaTabViewBase.IsShowOrShowing)
		{
			mechaTabViewBase = null;
		}
		if (mechaTabViewBase != UiBlurTabView)
		{
			UiBlurTabView = mechaTabViewBase;
			ApplyUiBlur(mechaTabViewBase?.GetUiBlurOverrideItem());
		}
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

	private void InitCaptionItem()
	{
		CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(ProxyCreate, ToggleCallBack, GetCommonData);
		CaptionItem = new TabComponentWithCaptionItem<CommonTabItem>(GetItem(1), data, CloseClick);
		CaptionItem.SetHelpButtonCallBack(OnHelpBtnClick);
		LastClickTime = null;
		CaptionItem.SetCanChange(CanToggleChange);
		TabViewComponent = new TabViewComponent<UiDynamicTab>(GetItem(0));
	}

	private bool RefreshTabList()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> mechaTabDataList = ViewModel.GetMechaTabDataList();
		bool flag = TabDataList.Count != mechaTabDataList.Count;
		TabDataList = mechaTabDataList;
		if (!flag)
		{
			RefreshTabRedDotBindings();
			return false;
		}
		if (CaptionItem != null)
		{
			List<CommonTabItemData> list = CaptionItem.CreateTabItemDataByLength(TabDataList.Count);
			for (int i = 0; i < list.Count; i++)
			{
				CommonTabItemData commonTabItemData = list[i];
				UiDynamicTab val = TabDataList[i];
				commonTabItemData.RedDotName = GetTabRedDotName((EUiTabViewName)val.ChildViewName);
				list[i].RedDotUid = ViewModel.GetCurSelectMechaId();
				list[i].NeedUnBindAllRedDot = false;
			}
			CaptionItem.RefreshTabItem(list, OnTabItemRefreshed);
		}
		return true;
	}

	private void OnTabItemRefreshed()
	{
		if (ClosePromise == null && !WaitToDestroy && !IsDestroyOrDestroying && !IsPendingDestroy)
		{
			int index = Math.Max(TabDataList.FindIndex((UiDynamicTab tabData) =>
			{
				EUiTabViewName value = (EUiTabViewName)tabData.ChildViewName;
				EUiTabViewName? curSelectTabName = ViewModel.GetCurSelectTabName();
				return value == curSelectTabName;
			}), 0);
			CaptionItem?.SelectToggleByIndex(index, bIgnored: true);
			RefreshTabRedDotBindings();
		}
	}

	private ERedDotName? GetTabRedDotName(EUiTabViewName tabViewName)
	{
		if (ViewModel == null || ViewModel.GetMechaSystemMode() != EMechaSystemMode.Normal)
		{
			return null;
		}
		if (!MechaSystemModel.Instance.CanShowDevelopRedDot(ViewModel.GetMechaSystemMode(), ViewModel.GetCurSelectMechaId()))
		{
			return null;
		}
		if (tabViewName == EUiTabViewName.MechaAttributeTabView)
		{
			return ERedDotName.MechaAttributeTab;
		}
		if (tabViewName == EUiTabViewName.MechaDiyTabView)
		{
			return ERedDotName.MechaDiyTab;
		}
		if (tabViewName == EUiTabViewName.MechaSkillTabView)
		{
			return ERedDotName.MechaSkillTab;
		}
		if (tabViewName == EUiTabViewName.MechaStuntTabView)
		{
			return ERedDotName.MechaStuntTab;
		}
		return null;
	}

	private void RefreshTabRedDotBindings()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (CaptionItem == null || ViewModel == null)
		{
			return;
		}
		for (int i = 0; i < TabDataList.Count; i++)
		{
			CommonTabItem tabItemByIndex = CaptionItem.GetTabItemByIndex(i);
			if (tabItemByIndex != null)
			{
				tabItemByIndex.UnBindRedDot();
				UiDynamicTab val = TabDataList[i];
				ERedDotName? tabRedDotName = GetTabRedDotName((EUiTabViewName)val.ChildViewName);
				if (tabRedDotName.HasValue)
				{
					tabItemByIndex.BindRedDot(tabRedDotName.Value, ViewModel.GetCurSelectMechaId());
				}
				else
				{
					tabItemByIndex.SetRedDotState(bVisible: false);
				}
			}
		}
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new MechaRootViewTabItem();
	}

	private void RefreshMechaList()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		MechaListComponent? mechaListComponent = MechaListComponent;
		if (mechaListComponent != null)
		{
			UniTaskExtensions.Forget(mechaListComponent.RefreshByData(ViewModel.GetMechaIdList(), ViewModel.GetCurSelectMechaId()));
		}
	}

	private void OnMechaSelected(int modelId)
	{
		ViewModel.SetCurSelectMechaId(modelId);
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(modelId);
		MechaSystemUtil.LoadMecha(VehicleSkeletalHandle, mechaData.BuildLoadParam());
		if (!RefreshTabList())
		{
			(TabViewComponent?.GetCurrentTabView() as MechaTabViewBase)?.OnMechaChangedWhenShowing();
		}
	}

	private bool CanToggleChange(int index, bool? forceSwitch = false)
	{
		if (forceSwitch == true)
		{
			return true;
		}
		if (Info.Instance.IsInGamepad())
		{
			return true;
		}
		int? intConfig = ConfigCommonParamById.GetIntConfig("panel_interval_time");
		if (!LastClickTime.HasValue || Time.Instance.Now - LastClickTime.Value >= (double)intConfig.Value)
		{
			return true;
		}
		return false;
	}

	private void ToggleCallBack(int index)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (index < 0 || index >= TabDataList.Count)
		{
			return;
		}
		LastClickTime = Time.Instance.Now;
		UiDynamicTab data = TabDataList[index];
		EUiTabViewName eUiTabViewName = (EUiTabViewName)data.ChildViewName;
		CommonTabItem tabItem = CaptionItem?.GetTabItemByIndex(index);
		TabViewComponent?.ToggleCallBack(data, eUiTabViewName, tabItem, ViewModel);
		ViewModel.SetCurSelectTabName(eUiTabViewName);
		CaptionItem?.SetHelpButtonShowState(MechaSystemDefine.TabHelpIdMap?.ContainsKey(eUiTabViewName) ?? false);
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(ViewModel.CanShowHideToggle());
			}
		}
		RefreshUiVisible();
		if (!IsEnterVoiceHandled)
		{
			if (TabViewComponent?.GetCurrentTabView() is MechaTabViewBase { ShouldPlayVoiceOnEnter: not false })
			{
				MechaSystemController.Instance.PlayOnEnterVoice(ViewModel.GetCurSelectModelId());
			}
			IsEnterVoiceHandled = true;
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
			(TabViewComponent?.GetCurrentTabView() as MechaTabViewBase)?.OnHideUiChanged(IsHideUi);
		}
	}

	private void ResetHideToggle()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		bool isHideUi = IsHideUi;
		IsHideUi = false;
		RefreshDragInput();
		(TabViewComponent?.GetCurrentTabView() as MechaTabViewBase)?.OnHideUiChanged(IsHideUi);
		if (isHideUi)
		{
			PlayHideUiSequence();
		}
	}

	private void PlayHideUiSequence()
	{
		UiViewSequence?.StopSequenceByKey(IsHideUi ? "UiIn" : "UiOut");
		UiViewSequence?.PlayOrReplaySequenceByName(IsHideUi ? "UiOut" : "UiIn");
	}

	private void RefreshUiVisible()
	{
		MechaListComponent?.SetUiActive(ViewModel.CanShowMechaList());
		SwitchButton.SetUiActive(ViewModel.CanShowSwitchVehicle());
		RefreshDragInput();
		(TabViewComponent?.GetCurrentTabView() as MechaTabViewBase)?.OnHideUiChanged(IsHideUi);
	}

	private void RefreshDragInput()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent? draggable = GetDraggable(6);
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
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(IsHideUi && Info.Instance.IsInGamepad());
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshGamepadPnl();
	}

	private CommonTabData? GetCommonData(int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (index < 0 || index >= TabDataList.Count)
		{
			return null;
		}
		UiDynamicTab val = TabDataList[index];
		return new CommonTabData(val.Icon, new CommonTabTitleData(val.TabName));
	}

	private void OnHelpBtnClick()
	{
		EUiTabViewName? eUiTabViewName = ViewModel?.GetCurSelectTabName();
		if (eUiTabViewName.HasValue && MechaSystemDefine.TabHelpIdMap != null && MechaSystemDefine.TabHelpIdMap.TryGetValue(eUiTabViewName.Value, out var value))
		{
			HelpController.Instance.OpenHelpById(value);
		}
	}

	private void CloseClick()
	{
		CloseMe();
	}

	public void SetCaptionActive(bool isActive)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
	}

	public bool SwitchToTab(EUiTabViewName tabViewName)
	{
		int num = TabDataList.FindIndex((UiDynamicTab tabData) => (EUiTabViewName)tabData.ChildViewName == tabViewName);
		if (num < 0)
		{
			return false;
		}
		CaptionItem.SelectToggleByIndex(num, bIgnored: true);
		return true;
	}

	private void OnMechaDiyEquippedChange()
	{
		RefreshMechaList();
		RefreshTabRedDotBindings();
	}
}
