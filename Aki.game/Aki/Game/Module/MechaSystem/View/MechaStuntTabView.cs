using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.MechaSystem.Data;
using Aki.Game.Module.MechaSystem.View.Item;
using Aki.Game.Module.Roulette.Data;
using Aki.Game.Module.Roulette.RouletteComponent;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.MechaSystem.View;

public class MechaStuntTabView : MechaTabViewBase
{
	private static class EComponents
	{
		public const int TogTopTabItemL = 0;

		public const int TogTopTabItemR = 1;

		public const int PnlSkillSwitchingRoulette = 2;

		public const int PnlSkillTree = 3;

		public const int TxtControlTipsDynamic = 4;

		public const int PnlTips = 5;

		public const int LoopScrollView = 6;

		public const int UiItem_ItemBaseA = 7;

		public const int BtnConfirmB3 = 8;

		public const int PnlPathLink = 9;

		public const int PnlLinkLayout = 10;

		public const int PnlLinkItem = 11;

		public const int TxtControlTipsFree = 12;

		public const int UiItem_Commonhongdian_Prefab_L = 13;

		public const int UiItem_Commonhongdian_Prefab_R = 14;
	}

	private static class ETabIndex
	{
		public const int FreeStunts = 0;

		public const int DynamicStunts = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaStuntTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0200: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaStuntTabView mechaStuntTabView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0232;
				}
				if (mechaStuntTabView.ExtraParams is MechaRootViewModel viewModel)
				{
					mechaStuntTabView.ViewModel = viewModel;
					mechaStuntTabView.RouletteListData = new RouletteListDataStunt
					{
						GetRouletteIdListDelegate = mechaStuntTabView.GetRouletteIdList
					};
					mechaStuntTabView.RouletteListData.Init();
					mechaStuntTabView.RouletteComponent = new RouletteComponentMechaFreeStuntAssembly();
					mechaStuntTabView.RouletteComponent.BindData(mechaStuntTabView.RouletteListData);
					mechaStuntTabView.DynamicStuntPanel = new MechaDynamicStuntPanelItem(mechaStuntTabView.ViewModel, mechaStuntTabView.OnSelectedDynamicStuntTypeChanged);
					mechaStuntTabView.TipsItem = new MechaStuntTipsItem();
					UUILoopScrollViewComponent loopScrollView = mechaStuntTabView.LoopScrollView;
					AActor owner = ((UActorComponent)mechaStuntTabView.UiItem_ItemBaseA).GetOwner();
					mechaStuntTabView.StuntItemGridView = new LoopScrollView<MechaStuntItemGridItem, MechaStuntItemGridData>(loopScrollView, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), mechaStuntTabView.CreateMechaStuntItemGridProxy);
					UUIVerticalLayout pnlLinkLayout = mechaStuntTabView.PnlLinkLayout;
					Func<TipsGetWayItem> gridProxyCreateFunction = CreateGetWayGridProxy;
					AActor owner2 = ((UActorComponent)mechaStuntTabView.PnlLinkItem).GetOwner();
					mechaStuntTabView.GetWayLayout = new GenericLayout<TipsGetWayItem, IGetWayItemData>((UUILayoutBase)(object)pnlLinkLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
					mechaStuntTabView.SwitchButton = new ButtonItem();
					mechaStuntTabView.SwitchButton.SetFunction(mechaStuntTabView.OnSwitchButtonClick);
					UniTask val2 = UniTask.WhenAll(new UniTask[4]
					{
						mechaStuntTabView.RouletteComponent.CreateThenShowByActorAsync(((UActorComponent)mechaStuntTabView.PnlSkillSwitchingRoulette).GetOwner()),
						mechaStuntTabView.DynamicStuntPanel.CreateThenShowByActorAsync(((UActorComponent)mechaStuntTabView.PnlSkillTree).GetOwner()),
						mechaStuntTabView.TipsItem.CreateThenShowByActorAsync(((UActorComponent)mechaStuntTabView.PnlTips).GetOwner()),
						mechaStuntTabView.SwitchButton.CreateThenShowByActorAsync(((UActorComponent)mechaStuntTabView.BtnConfirmB3).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__67>(ref val, ref this);
						return;
					}
					goto IL_0232;
				}
				Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "MechaRootViewModel为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"MechaStuntTabView")));
				goto end_IL_000e;
				IL_0232:
				val.GetResult();
				end_IL_000e:;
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

	private RouletteInputBase InputManager;

	private const string SWITCH_01_EVENT = "Sequence_Switch01";

	private const string SWITCH_02_EVENT = "Sequence_Switch02";

	private const EInputBindingType StuntTipsBindingType = EInputBindingType.MeleeMecha;

	private RouletteComponentMechaFreeStuntAssembly RouletteComponent;

	private MechaDynamicStuntPanelItem DynamicStuntPanel;

	private MechaStuntTipsItem TipsItem;

	private LoopScrollView<MechaStuntItemGridItem, MechaStuntItemGridData> StuntItemGridView;

	private GenericLayout<TipsGetWayItem, IGetWayItemData> GetWayLayout;

	private ButtonItem SwitchButton;

	private new bool IsFirstShow = true;

	private bool IsTabShowing;

	private bool IsRouletteInitialized;

	private int SelectedTabIndex;

	private int StuntListRefreshVersion;

	private bool IsStuntListRefreshing;

	private int? DisplayedMechaId;

	private int? BoundStuntTabModelId;

	private EAssemblyState? AssemblyState;

	private RouletteData? SelectedRouletteGridData;

	private RouletteListDataStunt RouletteListData;

	private readonly List<MechaStuntItemGridData> GridDataList = new List<MechaStuntItemGridData>();

	private MechaStuntItemGridData? SelectedGridData;

	private bool NeedFocusGroup2AfterTabSwitch;

	private bool NeedFocusGroup3AfterRouletteConfirm;

	private readonly string[] NeedFocusGroup2GroupNameAllowlist = new string[3] { "Group2", "Group3", "GroupDetail" };

	private Action? OnSwitchButtonClickCallback;

	private UUIExtendToggle TogTopTabItemL => GetExtendToggle(0);

	private UUIExtendToggle TogTopTabItemR => GetExtendToggle(1);

	private UUIItem PnlSkillSwitchingRoulette => GetItem(2);

	private UUIItem PnlSkillTree => GetItem(3);

	private UUIText TxtControlTipsDynamic => GetText(4);

	private UUIItem PnlTips => GetItem(5);

	private UUILoopScrollViewComponent LoopScrollView => GetLoopScrollViewComponent(6);

	private UUIItem UiItem_ItemBaseA => GetItem(7);

	private UUIItem BtnConfirmB3 => GetItem(8);

	private UUIItem PnlPathLink => GetItem(9);

	private UUIVerticalLayout PnlLinkLayout => GetVerticalLayout(10);

	private UUIItem PnlLinkItem => GetItem(11);

	private UUIText TxtControlTipsFree => GetText(12);

	private UUIItem UiItem_Commonhongdian_Prefab_L => GetItem(13);

	private UUIItem UiItem_Commonhongdian_Prefab_R => GetItem(14);

	public override bool ShouldPlayVoiceOnEnter => false;

	private int SelectedDynamicStuntType => DynamicStuntPanel.SelectedDynamicStuntType;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogTopTabItemLStateChange));
		num++;
		span2[num] = (1, new Action<EToggleState>(OnTogTopTabItemRStateChange));
		BtnBindInfo = list2;
	}

	private void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		EventSystem.Instance.Add(EEventName.UpdateNavigationListener, (Action)SyncAssemblyStateWithNavigation);
		EventSystem.Instance.Add(EEventName.ResetNavigationListener, (Action)SyncAssemblyStateWithNavigation);
		EventSystem.Instance.Add(EEventName.OnRouletteItemSelect, (Delegate)new Action<RouletteData>(OnRouletteItemSelect));
		EventSystem.Instance.Add(EEventName.OnRouletteItemUnlock, (Action)OnRouletteItemUnlock);
		EventSystem.Instance.Add(EEventName.RouletteNavigationComponentEmit, (Action)OnRouletteNavigationComponentEmit);
		EventSystem.Instance.Add(EEventName.MechaFreeStuntWheelSlotsChanged, (Delegate)new Action<int>(OnMechaFreeStuntWheelSlotsChanged));
		EventSystem.Instance.Add(EEventName.MechaDynamicStuntMapChanged, (Delegate)new Action<int, int>(OnMechaDynamicStuntMapChanged));
		EventSystem.Instance.Add(EEventName.MechaStuntUnlockChanged, (Delegate)new Action<EMechaStuntType, IReadOnlyList<int>>(OnMechaStuntUnlockChanged));
	}

	private void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.UpdateNavigationListener, (Action)SyncAssemblyStateWithNavigation);
		EventSystem.Instance.Remove(EEventName.ResetNavigationListener, (Action)SyncAssemblyStateWithNavigation);
		EventSystem.Instance.Remove(EEventName.OnRouletteItemSelect, (Delegate)new Action<RouletteData>(OnRouletteItemSelect));
		EventSystem.Instance.Remove(EEventName.OnRouletteItemUnlock, (Action)OnRouletteItemUnlock);
		EventSystem.Instance.Remove(EEventName.RouletteNavigationComponentEmit, (Action)OnRouletteNavigationComponentEmit);
		EventSystem.Instance.Remove(EEventName.MechaFreeStuntWheelSlotsChanged, (Delegate)new Action<int>(OnMechaFreeStuntWheelSlotsChanged));
		EventSystem.Instance.Remove(EEventName.MechaDynamicStuntMapChanged, (Delegate)new Action<int, int>(OnMechaDynamicStuntMapChanged));
		EventSystem.Instance.Remove(EEventName.MechaStuntUnlockChanged, (Delegate)new Action<EMechaStuntType, IReadOnlyList<int>>(OnMechaStuntUnlockChanged));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__67))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__67 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__67>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		OnAddEventListener();
		RootActor.OnSequencePlayEvent.Bind((Action<string, string>)OnSequencePlayEvent);
	}

	protected override void OnBeforeShow()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (ViewModel == null)
		{
			return;
		}
		IsTabShowing = true;
		NeedFocusGroup2AfterTabSwitch = false;
		NeedFocusGroup3AfterRouletteConfirm = false;
		RefreshControlTips(Info.Instance.InputControllerMainType);
		RefreshStuntTabRedDotBindings();
		if (IsFirstShow)
		{
			SetToggleSelected(TogTopTabItemL, isSelected: true);
			HotKeyComponentUtil.SetupComponents(RootItem, EHotKeyCacheKey.RouletteNavigationCallback, (RouletteNavigationComponent component) =>
			{
				component.SetGetActiveGroupCallback(GetRouletteNavigationActiveGroup);
			});
			IsFirstShow = false;
		}
		else
		{
			SetTabIndex(SelectedTabIndex);
		}
		SetAssemblyState(AssemblyState.GetValueOrDefault());
	}

	protected override void OnBeforeHide()
	{
		IsTabShowing = false;
		AssemblyState = null;
		NeedFocusGroup2AfterTabSwitch = false;
		NeedFocusGroup3AfterRouletteConfirm = false;
		StuntListRefreshVersion++;
		IsStuntListRefreshing = false;
		UnbindStuntTabRedDots();
		if (InputManager != null)
		{
			InputManager.Destroy();
			InputManager = null;
		}
		RouletteComponent.SetRingVisible(bVisible: false);
		TipsItem.Refresh(null);
	}

	protected override void OnBeforeDestroy()
	{
		IsTabShowing = false;
		AssemblyState = null;
		NeedFocusGroup2AfterTabSwitch = false;
		NeedFocusGroup3AfterRouletteConfirm = false;
		UnbindStuntTabRedDots();
		if (InputManager != null)
		{
			InputManager.Destroy();
			InputManager = null;
		}
		if (RouletteComponent != null)
		{
			RouletteComponent.DeactivateGridToggleChangeEvent();
			RouletteComponent.Destroy();
			RouletteComponent = null;
		}
		if (RouletteListData != null)
		{
			RouletteListData.GetRouletteIdListDelegate = null;
			RouletteListData.Clear();
			RouletteListData = null;
		}
		SelectedRouletteGridData = null;
		SelectedGridData = null;
		GridDataList.Clear();
		ViewModel = null;
		if (DynamicStuntPanel != null)
		{
			DynamicStuntPanel.Destroy();
			DynamicStuntPanel = null;
		}
		if (TipsItem != null)
		{
			TipsItem.Destroy();
			TipsItem = null;
		}
		if (StuntItemGridView != null)
		{
			StuntItemGridView.ClearGridProxies();
			StuntItemGridView = null;
		}
		if (GetWayLayout != null)
		{
			GetWayLayout.ClearChildren();
		}
		OnRemoveEventListener();
		((FScriptDelegate)RootActor.OnSequencePlayEvent).Unbind();
	}

	public override void OnMechaChangedWhenShowing()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (IsTabShowing)
		{
			NeedFocusGroup3AfterRouletteConfirm = false;
			RefreshStuntTabRedDotBindings();
			if (SelectedTabIndex == 0)
			{
				InitInputManager(Info.Instance.InputControllerMainType);
			}
			Refresh();
			PlayShowSequence();
		}
	}

	public override void OnTick(float delta)
	{
		if (IsTabShowing)
		{
			SyncAssemblyStateWithNavigation();
			TryFocusGroup3AfterRouletteConfirm();
			if (SelectedTabIndex == 0 && InputManager != null && !IsStuntListRefreshing && !NeedFocusGroup2AfterTabSwitch && !NeedFocusGroup3AfterRouletteConfirm && SelectedRouletteGridData != null && AssemblyState == EAssemblyState.RouletteGridChoose && (!Info.Instance.IsInGamepad() || !(UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GroupName != "Group2")))
			{
				var (newAreaIndex, newAngle) = InputManager.Tick(delta);
				RouletteComponent.Refresh(newAreaIndex, newAngle);
			}
		}
	}

	private List<int> GetRouletteIdList()
	{
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		return MechaSystemModel.Instance.GetFreeStuntRouletteIdList(curSelectMechaId);
	}

	private void InitInputManager(EInputControllerMainType inputControllerMainType)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (InputManager != null)
		{
			InputManager.Destroy();
		}
		FVector lGUISpaceAbsolutePosition = PnlSkillSwitchingRoulette.GetLGUISpaceAbsolutePosition();
		Vector2D beginPos = AngleCalculator.ConvertLguiPosToScreenPos(lGUISpaceAbsolutePosition.X, lGUISpaceAbsolutePosition.Y);
		InputManager = RouletteInputManager.CreateInput(inputControllerMainType, ERouletteType.Stunt, beginPos, ERouletteViewType.Assembly, null, ConfigCommonParamById.GetFloatConfig("Roulette_Assembly_Gamepad_DeadLimit"));
		InputManager.BindEvent();
		InputManager.OnInit();
		InputManager.SetIsNeedEmpty(canEmpty: true);
	}

	private void Refresh()
	{
		if (!IsTabShowing)
		{
			return;
		}
		int refreshVersion = ++StuntListRefreshVersion;
		IsStuntListRefreshing = true;
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(curSelectMechaId);
		bool flag = DisplayedMechaId == curSelectMechaId;
		int slotIndex = (flag ? (SelectedRouletteGridData?.GridIndex ?? 0) : 0);
		EMechaStuntType? selectedStuntType = SelectedGridData?.StuntType;
		int? selectedStuntId = ((!flag) ? ((int?)null) : SelectedGridData?.Id);
		SelectedRouletteGridData = null;
		SelectedGridData = null;
		StuntItemGridView.DeselectCurrentGridProxy();
		switch (SelectedTabIndex)
		{
		case 0:
			InputManager.ActivateInput(isOn: false);
			RouletteComponent.RefreshRouletteInputType();
			mechaData.FillFreeStuntItemGridDataList(GridDataList);
			break;
		case 1:
			DynamicStuntPanel.Refresh();
			mechaData.FillDynamicStuntItemGridDataList(GridDataList, SelectedDynamicStuntType);
			break;
		}
		bool canShowRedDot = MechaSystemModel.Instance.CanShowDevelopRedDot(ViewModel.GetMechaSystemMode(), curSelectMechaId);
		foreach (MechaStuntItemGridData gridData in GridDataList)
		{
			gridData.CanShowRedDot = canShowRedDot;
		}
		StuntItemGridView.RefreshByData(GridDataList, keepContentPosition: false, () =>
		{
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			if (IsTabShowing && refreshVersion == StuntListRefreshVersion)
			{
				DisplayedMechaId = curSelectMechaId;
				MechaStuntData stuntData = mechaData.GetStuntData();
				int? preferredId;
				switch (SelectedTabIndex)
				{
				case 0:
					RefreshRouletteGrids();
					SelectRouletteGrid(slotIndex);
					if (selectedStuntType == EMechaStuntType.FreeStunt && selectedStuntId.HasValue)
					{
						preferredId = selectedStuntId.Value;
					}
					else
					{
						int equippedFreeStunt = stuntData.GetEquippedFreeStunt(slotIndex + 1);
						preferredId = ((equippedFreeStunt != 0) ? new int?(equippedFreeStunt) : ((int?)null));
					}
					SelectStuntListItem(preferredId);
					break;
				case 1:
					{
						if (selectedStuntType == EMechaStuntType.DynamicStunt && selectedStuntId.HasValue)
						{
							Nullable dynamicStuntConfig = MechaSystemConfig.Instance.GetDynamicStuntConfig(selectedStuntId.Value);
							if (dynamicStuntConfig.HasValue)
							{
								MechaDynamicStunt valueOrDefault = dynamicStuntConfig.GetValueOrDefault();
								if (valueOrDefault.Type == SelectedDynamicStuntType)
								{
									preferredId = selectedStuntId.Value;
									goto IL_0177;
								}
							}
						}
						preferredId = stuntData.GetEquippedDynamicStunt(SelectedDynamicStuntType);
						goto IL_0177;
					}
					IL_0177:
					SelectStuntListItem(preferredId);
					break;
				}
				IsStuntListRefreshing = false;
				if (NeedFocusGroup2AfterTabSwitch)
				{
					NeedFocusGroup2AfterTabSwitch = false;
					UUIItem val = ((SelectedTabIndex != 0) ? DynamicStuntPanel.GetSelectedStuntRootItem() : RouletteComponent.GetGridByIndex(SelectedRouletteGridData?.GridIndex ?? 0)?.GetRootItem());
					if (val != null)
					{
						UiNavigationNewController.Instance.SetNavigationFocusForViewByRootItem(val, "Group2", checkDirty: true);
					}
				}
				SetAssemblyState(EAssemblyState.ScrollViewChoose);
				TryFocusGroup3AfterRouletteConfirm();
			}
		});
	}

	private void SetTabIndex(int tabIndex)
	{
		NeedFocusGroup3AfterRouletteConfirm = false;
		NeedFocusGroup2AfterTabSwitch = ShouldFocusGroup2AfterTabSwitch(tabIndex);
		SelectedTabIndex = tabIndex;
		switch (tabIndex)
		{
		case 0:
			MechaSystemModel.Instance.MarkEquippedStuntsViewed(EMechaStuntType.FreeStunt, ViewModel.GetCurSelectMechaId());
			break;
		case 1:
			MechaSystemModel.Instance.MarkEquippedStuntsViewed(EMechaStuntType.DynamicStunt, ViewModel.GetCurSelectMechaId());
			break;
		}
		SyncAssemblyStateWithNavigation();
		UiViewSequence.PlayOrReplaySequenceByName("Switch01");
	}

	private void RefreshControlTips(EInputControllerMainType inputControllerMainType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected I4, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected I4, but got Unknown
		LguiUtil instance = LguiUtil.Instance;
		string text = (inputControllerMainType - 1) switch
		{
			0 => "Mecha_StuntUI_003", 
			1 => "Mecha_StuntUI_006", 
			2 => "Mecha_StuntUI_008", 
			_ => string.Empty, 
		};
		if (!string.IsNullOrWhiteSpace(text))
		{
			instance.SetLocalTextNew(TxtControlTipsFree, text);
			instance.ReplaceWildCard(TxtControlTipsFree, EInputBindingType.MeleeMecha);
			((UUIItem)TxtControlTipsFree).SetUIActive(true);
		}
		else
		{
			((UUIItem)TxtControlTipsFree).SetUIActive(false);
		}
		string text2 = (inputControllerMainType - 1) switch
		{
			0 => "Mecha_StuntUI_004", 
			1 => "Mecha_StuntUI_007", 
			2 => "Mecha_StuntUI_009", 
			_ => string.Empty, 
		};
		if (!string.IsNullOrWhiteSpace(text2))
		{
			instance.SetLocalTextNew(TxtControlTipsDynamic, text2);
			instance.ReplaceWildCard(TxtControlTipsDynamic, EInputBindingType.MeleeMecha);
			((UUIItem)TxtControlTipsDynamic).SetUIActive(true);
		}
		else
		{
			((UUIItem)TxtControlTipsDynamic).SetUIActive(false);
		}
	}

	private void RefreshStuntTabRedDotBindings()
	{
		UnbindStuntTabRedDots();
		int curSelectMechaId = ViewModel.GetCurSelectMechaId();
		if (MechaSystemModel.Instance.CanShowDevelopRedDot(ViewModel.GetMechaSystemMode(), curSelectMechaId))
		{
			BoundStuntTabModelId = curSelectMechaId;
			RedDotController.Instance.BindRedDot(ERedDotName.MechaFreeStunt, UiItem_Commonhongdian_Prefab_L, null, curSelectMechaId);
			RedDotController.Instance.BindRedDot(ERedDotName.MechaDynamicStunt, UiItem_Commonhongdian_Prefab_R, null, curSelectMechaId);
		}
		else
		{
			UiItem_Commonhongdian_Prefab_L.SetUIActive(false);
			UiItem_Commonhongdian_Prefab_R.SetUIActive(false);
		}
	}

	private void UnbindStuntTabRedDots()
	{
		if (BoundStuntTabModelId.HasValue)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.MechaFreeStunt, UiItem_Commonhongdian_Prefab_L, BoundStuntTabModelId.Value);
			RedDotController.Instance.UnBindGivenUi(ERedDotName.MechaDynamicStunt, UiItem_Commonhongdian_Prefab_R, BoundStuntTabModelId.Value);
			BoundStuntTabModelId = null;
		}
	}

	private bool ShouldFocusGroup2AfterTabSwitch(int tabIndex)
	{
		if (!Info.Instance.IsInGamepad() || IsFirstShow || SelectedTabIndex == tabIndex)
		{
			return false;
		}
		string text = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener()?.GroupName;
		string[] needFocusGroup2GroupNameAllowlist = NeedFocusGroup2GroupNameAllowlist;
		for (int i = 0; i < needFocusGroup2GroupNameAllowlist.Length; i++)
		{
			if (needFocusGroup2GroupNameAllowlist[i] == text)
			{
				return true;
			}
		}
		return false;
	}

	private static string GetRouletteNavigationActiveGroup()
	{
		return "Group2";
	}

	private void RefreshRouletteGrids()
	{
		RouletteComponent.RefreshRoulettePlatformType();
		if (!IsRouletteInitialized)
		{
			RouletteComponent.RefreshRouletteType();
			RouletteComponent.AddAllGridToggleCanExecuteChangeEvent(OnCanRouletteToggleExecuteChange);
			IsRouletteInitialized = true;
		}
		else
		{
			List<int> rouletteIdList = GetRouletteIdList();
			for (int i = 0; i < 4; i++)
			{
				RouletteGridBase gridByIndex = RouletteComponent.GetGridByIndex(i);
				if (gridByIndex?.Data != null)
				{
					RouletteData rouletteData = gridByIndex.Data.DeepCopy();
					rouletteData.Id = ((i < rouletteIdList.Count) ? rouletteIdList[i] : 0);
					rouletteData.Name = null;
					gridByIndex.SetGridToggleState(bSelect: false, bFireEvent: false);
					gridByIndex.SetGridEquipped(bSelect: false);
					RouletteComponent.SetCurrentGridByData(rouletteData);
					RouletteComponent.RefreshCurrentGridData(rouletteData);
				}
			}
		}
		RouletteComponent.SetAllGridToggleSelfInteractive(bActive: true);
	}

	private void SelectRouletteGrid(int index)
	{
		RouletteGridBase rouletteGridBase = RouletteComponent.GetGridByIndex(index) ?? RouletteComponent.GetGridByIndex(0);
		if (rouletteGridBase?.Data != null)
		{
			RouletteComponent.Reset();
			rouletteGridBase.SetGridToggleState(bSelect: true, bFireEvent: false);
			SetRouletteData(rouletteGridBase.Data, shouldPlaySwitchSequence: false);
		}
	}

	private void SetRouletteData(RouletteData data, bool shouldPlaySwitchSequence)
	{
		if (IsCurrentRouletteData(data))
		{
			int? num = SelectedRouletteGridData?.GridIndex;
			SelectedRouletteGridData = data;
			if (num.HasValue && num.Value != data.GridIndex)
			{
				RouletteGridBase? gridByIndex = RouletteComponent.GetGridByIndex(num.Value);
				gridByIndex?.SetGridToggleState(bSelect: false, bFireEvent: false);
				gridByIndex?.SetGridEquipped(bSelect: false);
			}
			RouletteComponent.GetGridByIndex(data.GridIndex)?.SetGridEquipped(bSelect: true);
			RouletteComponent.SetCurrentGridByData(data);
			if (shouldPlaySwitchSequence)
			{
				UiViewSequence.PlayOrReplaySequenceByName("Switch02");
			}
			else
			{
				OnAfterRouletteDataSet();
			}
		}
	}

	private void OnAfterRouletteDataSet()
	{
		if (IsTabShowing && SelectedRouletteGridData != null)
		{
			SelectStuntListItem(SelectedRouletteGridData.Id);
			SetAssemblyState(EAssemblyState.ScrollViewChoose);
			TryFocusGroup3AfterRouletteConfirm();
		}
	}

	private bool IsCurrentRouletteData(RouletteData data)
	{
		if (IsTabShowing && SelectedTabIndex == 0)
		{
			return RouletteComponent.GetGridByIndex(data.GridIndex)?.Data == data;
		}
		return false;
	}

	private bool OnCanRouletteToggleExecuteChange(RouletteData data, EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if (!IsCurrentRouletteData(data))
		{
			return false;
		}
		if ((int)state == 1 && SelectedRouletteGridData?.GridIndex == data.GridIndex)
		{
			return false;
		}
		return true;
	}

	private EAssemblyState? GetNavigationAssemblyState()
	{
		if (!IsTabShowing || !IsUiActiveInHierarchy())
		{
			return null;
		}
		TsUiNavigationBehaviorListener currentNavigationFocusListener = UiNavigationNewController.Instance.GetCurrentNavigationFocusListener();
		string text = currentNavigationFocusListener?.GroupName;
		if ((!(text == "Group2") && !(text == "Group3")) || 1 == 0)
		{
			return null;
		}
		UUIItem val = RootItem;
		if (currentNavigationFocusListener.GroupName == "Group2")
		{
			val = ((SelectedTabIndex == 0) ? PnlSkillSwitchingRoulette : PnlSkillTree);
		}
		AActor owner = ((UActorComponent)val).GetOwner();
		for (AActor val2 = ((UActorComponent)currentNavigationFocusListener).GetOwner(); val2 != null; val2 = val2.GetAttachParentActor())
		{
			if (val2 == owner)
			{
				return (!(currentNavigationFocusListener.GroupName == "Group2")) ? EAssemblyState.ScrollViewChoose : EAssemblyState.RouletteGridChoose;
			}
		}
		return null;
	}

	private void SyncAssemblyStateWithNavigation()
	{
		if (IsTabShowing && Info.Instance.IsInGamepad())
		{
			EAssemblyState? navigationAssemblyState = GetNavigationAssemblyState();
			if (navigationAssemblyState != EAssemblyState.RouletteGridChoose)
			{
				NeedFocusGroup3AfterRouletteConfirm = false;
			}
			if (AssemblyState != navigationAssemblyState)
			{
				SetAssemblyState(navigationAssemblyState);
			}
		}
	}

	private void SetAssemblyState(EAssemblyState? state)
	{
		if (Info.Instance.IsInGamepad())
		{
			state = GetNavigationAssemblyState();
		}
		else if (state == EAssemblyState.ScrollViewChoose && GridDataList.Count == 0)
		{
			state = EAssemblyState.RouletteGridChoose;
		}
		AssemblyState = state;
		bool flag = IsTabShowing && !IsStuntListRefreshing && SelectedTabIndex == 0 && SelectedRouletteGridData != null && state == EAssemblyState.RouletteGridChoose;
		if (InputManager != null)
		{
			InputManager.ActivateInput(flag);
		}
		RouletteComponent.SetTipsActive(flag);
		RouletteComponent.SetRingVisible(flag && Info.Instance.IsInGamepad());
		RouletteComponent.SetNameVisible(!flag || !Info.Instance.IsInTouch());
		if (flag)
		{
			RouletteComponent.RefreshTipsByText(Info.Instance.IsInTouch() ? "Text_ExploreToolsChooseMobile_Text" : "Text_ExploreToolsChoosePC_Text");
		}
		RefreshOperationArea();
	}

	private void OnRouletteSelectionAreaSwitch()
	{
		if (IsTabShowing && SelectedTabIndex == 0 && SelectedRouletteGridData != null)
		{
			if (Info.Instance.IsInGamepad())
			{
				SyncAssemblyStateWithNavigation();
			}
			else
			{
				SetAssemblyState((AssemblyState == EAssemblyState.RouletteGridChoose) ? EAssemblyState.ScrollViewChoose : EAssemblyState.RouletteGridChoose);
			}
		}
	}

	private void OnSelectedDynamicStuntTypeChanged(int dynamicStuntType)
	{
		UiViewSequence.PlayOrReplaySequenceByName("Switch02");
	}

	private static void SetToggleSelected(UUIExtendToggle toggle, bool isSelected)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		toggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), true, false, false);
	}

	private MechaStuntItemGridItem CreateMechaStuntItemGridProxy()
	{
		MechaStuntItemGridItem mechaStuntItemGridItem = new MechaStuntItemGridItem();
		mechaStuntItemGridItem.BindOnExtendToggleStateChanged(OnMechaStuntItemGridExtendToggleStateChanged);
		mechaStuntItemGridItem.BindOnExtendToggleClicked(OnMechaStuntItemGridExtendToggleClicked);
		return mechaStuntItemGridItem;
	}

	private void RefreshTips()
	{
		TipsItem.Refresh(SelectedGridData);
	}

	private void SelectStuntListItem(int? preferredId)
	{
		SelectedGridData = null;
		StuntItemGridView.DeselectCurrentGridProxy();
		if (GridDataList.Count > 0)
		{
			int num = (preferredId.HasValue ? GridDataList.FindIndex((MechaStuntItemGridData data) => data.Id == preferredId.Value) : (-1));
			if (num < 0)
			{
				num = 0;
			}
			SelectedGridData = GridDataList[num];
			StuntItemGridView.ScrollToGridIndex(num);
			StuntItemGridView.SelectGridProxy(num);
		}
		RefreshTips();
		RefreshOperationArea();
	}

	private void OnMechaStuntItemGridExtendToggleStateChanged(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (IsTabShowing && callbackParameter.Data is MechaStuntItemGridData mechaStuntItemGridData && GridDataList.Contains(mechaStuntItemGridData) && (int)callbackParameter.State == 1)
		{
			bool num = !IsStuntListRefreshing && SelectedGridData != mechaStuntItemGridData;
			int selectedGridIndex = StuntItemGridView.GetSelectedGridIndex();
			SelectedGridData = mechaStuntItemGridData;
			StuntItemGridView.DeselectCurrentGridProxy();
			StuntItemGridView.SelectGridProxy(mechaStuntItemGridData.GridIndex);
			StuntItemGridView.RefreshGridProxy(selectedGridIndex);
			if (SelectedTabIndex == 0)
			{
				SetAssemblyState(EAssemblyState.ScrollViewChoose);
			}
			RefreshOperationArea();
			RefreshTips();
			if (num)
			{
				MarkStuntGridViewed(mechaStuntItemGridData);
			}
		}
	}

	private void OnMechaStuntItemGridExtendToggleClicked(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (IsTabShowing && (int)callbackParameter.State == 1 && callbackParameter.Data is MechaStuntItemGridData mechaStuntItemGridData && GridDataList.Contains(mechaStuntItemGridData))
		{
			MarkStuntGridViewed(mechaStuntItemGridData);
		}
	}

	private void MarkStuntGridViewed(MechaStuntItemGridData gridData)
	{
		EMechaStuntType eMechaStuntType = ((SelectedTabIndex != 0) ? EMechaStuntType.DynamicStunt : EMechaStuntType.FreeStunt);
		if (!IsStuntListRefreshing && gridData.IsUnlocked && gridData.StuntType == eMechaStuntType && DisplayedMechaId == ViewModel.GetCurSelectMechaId() && ViewModel.GetMechaSystemMode() == EMechaSystemMode.Normal && MechaSystemModel.Instance.IsMechaOwned(ViewModel.GetCurSelectMechaId()))
		{
			MechaSystemModel.Instance.MarkStuntViewed(gridData.StuntType, gridData.Id);
		}
	}

	private void RefreshOperationArea()
	{
		if (!IsTabShowing || SelectedGridData == null)
		{
			ShowGetWay(show: false);
			ShowSwitchButton(show: false);
		}
		else if (!MechaSystemModel.Instance.IsMechaOwned(ViewModel.GetCurSelectMechaId()))
		{
			ShowGetWay(show: false);
			ShowSwitchButton(show: false);
		}
		else if (!SelectedGridData.IsUnlocked)
		{
			ShowGetWay(show: true);
			ShowSwitchButton(show: false);
		}
		else
		{
			ShowGetWay(show: false);
			ShowSwitchButton(show: true);
		}
	}

	private void ShowGetWay(bool show)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		PnlPathLink.SetUIActive(false);
		if (!show || SelectedGridData == null)
		{
			return;
		}
		List<IGetWayItemData> list = new List<IGetWayItemData>();
		switch (SelectedGridData.StuntType)
		{
		case EMechaStuntType.FreeStunt:
		{
			Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(SelectedGridData.Id);
			if (!exploreConfigById.HasValue)
			{
				break;
			}
			ExploreTools valueOrDefault2 = exploreConfigById.GetValueOrDefault();
			if (valueOrDefault2.AccessPathLength <= 0)
			{
				break;
			}
			foreach (int item in valueOrDefault2.AccessPathIter())
			{
				AddGetWayItemData(list, item, SelectedGridData.Id);
			}
			break;
		}
		case EMechaStuntType.DynamicStunt:
		{
			Nullable dynamicStuntConfig = MechaSystemConfig.Instance.GetDynamicStuntConfig(SelectedGridData.Id);
			if (!dynamicStuntConfig.HasValue)
			{
				break;
			}
			MechaDynamicStunt valueOrDefault = dynamicStuntConfig.GetValueOrDefault();
			if (valueOrDefault.AccessPathLength <= 0)
			{
				break;
			}
			foreach (int item2 in valueOrDefault.AccessPathIter())
			{
				AddGetWayItemData(list, item2, SelectedGridData.Id);
			}
			break;
		}
		}
		if (list.Count != 0)
		{
			list.Sort(GetWayItemDataComparison);
			GetWayLayout.RefreshByData(list, ShowPnlPathLink);
		}
	}

	private void ShowSwitchButton(bool show)
	{
		if (show)
		{
			if (SelectedRouletteGridData != null)
			{
				MechaStuntItemGridData selectedGridData = SelectedGridData;
				if (selectedGridData != null && selectedGridData.IsUnlocked)
				{
					switch (SelectedGridData.StuntType)
					{
					case EMechaStuntType.FreeStunt:
						if (SelectedGridData.EquippedSlotNumber == 0)
						{
							SwitchButton.SetLocalTextNew("Text_PhantomPutOn_Text");
							OnSwitchButtonClickCallback = EquipFreeStunt;
						}
						else if (SelectedGridData.Id != SelectedRouletteGridData.Id)
						{
							SwitchButton.SetLocalTextNew("Text_PhantomReplace_Text");
							OnSwitchButtonClickCallback = EquipFreeStunt;
						}
						else
						{
							SwitchButton.SetLocalTextNew("Text_PhantomTakeOff_Text");
							OnSwitchButtonClickCallback = UnequipFreeStunt;
						}
						SwitchButton.SetUiActive(visibility: true);
						SwitchButton.SetEnableClick(state: true);
						break;
					case EMechaStuntType.DynamicStunt:
						if (SelectedGridData.IsSelected)
						{
							SwitchButton.SetLocalTextNew("PrefabTextItem_3505239760_Text");
							SwitchButton.SetEnableClick(state: false);
							OnSwitchButtonClickCallback = null;
						}
						else
						{
							SwitchButton.SetLocalTextNew("Text_PhantomReplace_Text");
							SwitchButton.SetEnableClick(state: true);
							OnSwitchButtonClickCallback = EquipDynamicStunt;
						}
						SwitchButton.SetUiActive(visibility: true);
						break;
					}
					return;
				}
			}
			SwitchButton.SetUiActive(visibility: false);
		}
		else
		{
			SwitchButton.SetUiActive(visibility: false);
		}
	}

	private static void AddGetWayItemData(IList<IGetWayItemData> getWayItemDataList, int getWayId, int stuntId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable configById = GetWayConfig.Instance.GetConfigById(getWayId);
		if (configById.HasValue)
		{
			AccessPath valueOrDefault = configById.GetValueOrDefault();
			int id = getWayId;
			getWayItemDataList.Add(new GetWayItemData(getWayId, (EGetWayItemType)valueOrDefault.Type, valueOrDefault.Description, valueOrDefault.SortIndex, () =>
			{
				SkipTaskManager.RunByConfigId(id, stuntId);
			}));
		}
	}

	private void ShowPnlPathLink()
	{
		PnlPathLink.SetUIActive(true);
	}

	private static TipsGetWayItem CreateGetWayGridProxy()
	{
		return new TipsGetWayItem();
	}

	private static int GetWayItemDataComparison(IGetWayItemData x, IGetWayItemData y)
	{
		if (x.SortIndex != y.SortIndex)
		{
			return y.SortIndex - x.SortIndex;
		}
		return x.Id - y.Id;
	}

	private void EquipFreeStunt()
	{
		int? displayedMechaId = DisplayedMechaId;
		if (!displayedMechaId.HasValue)
		{
			return;
		}
		int valueOrDefault = displayedMechaId.GetValueOrDefault();
		RouletteData selectedRouletteGridData = SelectedRouletteGridData;
		if (selectedRouletteGridData != null)
		{
			int gridIndex = selectedRouletteGridData.GridIndex;
			MechaStuntItemGridData selectedGridData = SelectedGridData;
			if (selectedGridData != null && selectedGridData.StuntType == EMechaStuntType.FreeStunt)
			{
				int id = selectedGridData.Id;
				MechaSystemController.Instance.RequestEquipFreeStunt(valueOrDefault, gridIndex + 1, id);
			}
		}
	}

	private void UnequipFreeStunt()
	{
		int? displayedMechaId = DisplayedMechaId;
		if (!displayedMechaId.HasValue)
		{
			return;
		}
		int valueOrDefault = displayedMechaId.GetValueOrDefault();
		RouletteData selectedRouletteGridData = SelectedRouletteGridData;
		if (selectedRouletteGridData != null)
		{
			int gridIndex = selectedRouletteGridData.GridIndex;
			MechaStuntItemGridData selectedGridData = SelectedGridData;
			if (selectedGridData != null && selectedGridData.StuntType == EMechaStuntType.FreeStunt)
			{
				MechaSystemController.Instance.RequestEquipFreeStunt(valueOrDefault, gridIndex + 1, 0);
			}
		}
	}

	private void EquipDynamicStunt()
	{
		int? displayedMechaId = DisplayedMechaId;
		if (!displayedMechaId.HasValue)
		{
			return;
		}
		int valueOrDefault = displayedMechaId.GetValueOrDefault();
		MechaStuntItemGridData selectedGridData = SelectedGridData;
		if (selectedGridData != null && selectedGridData.StuntType == EMechaStuntType.DynamicStunt)
		{
			int id = selectedGridData.Id;
			if (id != MechaSystemModel.Instance.GetMechaData(ViewModel.GetCurSelectMechaId()).GetStuntData().GetEquippedDynamicStunt(SelectedDynamicStuntType))
			{
				MechaSystemController.Instance.RequestReplaceDynamicStunt(valueOrDefault, SelectedDynamicStuntType, id);
			}
		}
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (IsTabShowing)
		{
			NeedFocusGroup2AfterTabSwitch = false;
			NeedFocusGroup3AfterRouletteConfirm = false;
			RefreshControlTips(now);
			if (SelectedTabIndex == 0 && IsRouletteInitialized)
			{
				InitInputManager(now);
				RouletteComponent.RefreshRouletteInputType();
				SelectRouletteGrid(SelectedRouletteGridData?.GridIndex ?? 0);
			}
			SetAssemblyState(EAssemblyState.ScrollViewChoose);
		}
	}

	private void OnRouletteItemSelect(RouletteData data)
	{
		SetRouletteData(data, shouldPlaySwitchSequence: true);
	}

	private void OnRouletteItemUnlock()
	{
		OnRouletteSelectionAreaSwitch();
	}

	private void OnRouletteNavigationComponentEmit()
	{
		if (IsTabShowing && Info.Instance.IsInGamepad() && SelectedTabIndex == 0 && !NeedFocusGroup2AfterTabSwitch && SelectedRouletteGridData != null)
		{
			SyncAssemblyStateWithNavigation();
			if (AssemblyState == EAssemblyState.RouletteGridChoose)
			{
				NeedFocusGroup3AfterRouletteConfirm = true;
				TryFocusGroup3AfterRouletteConfirm();
			}
		}
	}

	private void TryFocusGroup3AfterRouletteConfirm()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		if (!NeedFocusGroup3AfterRouletteConfirm)
		{
			return;
		}
		EAssemblyState? navigationAssemblyState = GetNavigationAssemblyState();
		if (!Info.Instance.IsInGamepad() || SelectedTabIndex != 0 || NeedFocusGroup2AfterTabSwitch || navigationAssemblyState != EAssemblyState.RouletteGridChoose)
		{
			NeedFocusGroup3AfterRouletteConfirm = false;
			return;
		}
		bool flag = UiViewSequence.HasSequenceNameInPlaying("Switch02");
		if (IsStuntListRefreshing | flag)
		{
			return;
		}
		if (SelectedGridData == null || GridDataList.Count == 0)
		{
			NeedFocusGroup3AfterRouletteConfirm = false;
			return;
		}
		int selectedGridIndex = StuntItemGridView.GetSelectedGridIndex();
		if (selectedGridIndex >= 0 && StuntItemGridView.IsGridDisplaying(selectedGridIndex))
		{
			UUIItem val = StuntItemGridView.UnsafeGetGridProxy(selectedGridIndex)?.GetRootItem();
			object obj;
			if (val == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)val).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
			}
			if (obj is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener && !(tsUiNavigationBehaviorListener.GroupName != "Group3") && tsUiNavigationBehaviorListener.IsCanFocus() && UiNavigationNewController.Instance.SetNavigationFocusForView(val))
			{
				SyncAssemblyStateWithNavigation();
			}
		}
	}

	private void OnMechaFreeStuntWheelSlotsChanged(int modelId)
	{
		if (DisplayedMechaId == modelId && SelectedTabIndex == 0)
		{
			MechaSystemModel.Instance.GetMechaData(modelId).RefreshFreeStuntItemGridDataListEquipSlotNumber(GridDataList);
			Refresh();
		}
	}

	private void OnMechaDynamicStuntMapChanged(int modelId, int typeId)
	{
		if (DisplayedMechaId == modelId && SelectedTabIndex == 1 && SelectedDynamicStuntType == typeId)
		{
			MechaSystemModel.Instance.GetMechaData(modelId).RefreshDynamicStuntItemGridDataListIsSelected(GridDataList, typeId);
			Refresh();
		}
	}

	private void OnMechaStuntUnlockChanged(EMechaStuntType stuntType, IReadOnlyList<int> stuntIds)
	{
		if (IsTabShowing && ((stuntType == EMechaStuntType.FreeStunt && SelectedTabIndex == 0) || (stuntType == EMechaStuntType.DynamicStunt && SelectedTabIndex == 1)))
		{
			Refresh();
		}
	}

	private void OnSwitchButtonClick(int _)
	{
		OnSwitchButtonClickCallback?.Invoke();
	}

	private void OnTogTopTabItemLStateChange(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			SetToggleSelected(TogTopTabItemR, isSelected: false);
			SetTabIndex(0);
		}
	}

	private void OnTogTopTabItemRStateChange(EToggleState toggleState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)toggleState == 1)
		{
			SetToggleSelected(TogTopTabItemL, isSelected: false);
			SetTabIndex(1);
		}
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsTabShowing || !(sequenceName == string.Empty))
		{
			return;
		}
		if (!(eventName == "Sequence_Switch01"))
		{
			if (eventName == "Sequence_Switch02")
			{
				switch (SelectedTabIndex)
				{
				case 0:
					OnAfterRouletteDataSet();
					break;
				case 1:
					Refresh();
					break;
				}
			}
			return;
		}
		switch (SelectedTabIndex)
		{
		case 0:
			InitInputManager(Info.Instance.InputControllerMainType);
			RouletteComponent.SetUiActive(visibility: true);
			DynamicStuntPanel.SetUiActive(visibility: false);
			break;
		case 1:
			if (InputManager != null)
			{
				InputManager.Destroy();
				InputManager = null;
			}
			RouletteComponent.SetRingVisible(bVisible: false);
			RouletteComponent.SetUiActive(visibility: false);
			DynamicStuntPanel.SetUiActive(visibility: true);
			break;
		}
		Refresh();
	}
}
