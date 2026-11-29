using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public abstract class RoverlikeOutsideTabViewBase : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeOutsideTabViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeOutsideTabViewBase roverlikeOutsideTabViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIMultiTemplateScrollViewComponent multiTemplateScrollViewComponent = roverlikeOutsideTabViewBase.GetMultiTemplateScrollViewComponent(roverlikeOutsideTabViewBase.SlotIndex(EOutsideSlot.SvMulti));
					roverlikeOutsideTabViewBase.MultiList = new MultiTemplateScrollView(multiTemplateScrollViewComponent);
					AUIBaseActor content = ((UUIScrollViewComponent)multiTemplateScrollViewComponent).GetContent();
					UActorComponent obj = ((content != null) ? ((AActor)content).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
					roverlikeOutsideTabViewBase.MultiListAnimController = (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
					UniTask val = roverlikeOutsideTabViewBase.CreateDetailCardAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	protected MultiTemplateScrollView? MultiList;

	private UUIInturnAnimController? MultiListAnimController;

	protected readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	protected int SelectedGridIndex = -1;

	private LoopScrollView<RoverlikeOutsideRoleItem, RoverlikeOutsideRoleData>? RoleList;

	private List<RoverlikeOutsideRoleData> RoleDataList = new List<RoverlikeOutsideRoleData>();

	private int SelectedRoleId;

	private bool ShowAllChecked;

	private readonly Dictionary<EOutsideSlot, int> SlotIndexMap = new Dictionary<EOutsideSlot, int>();

	protected RoverlikeActivityData? ActivityData => RoverlikeActivityController.Instance?.GetCurrentActivityData();

	protected abstract IReadOnlyList<(EOutsideSlot Slot, Type Type)> Layout { get; }

	protected override void OnRegisterComponent()
	{
		List<(int, Type)> list = new List<(int, Type)>();
		SlotIndexMap.Clear();
		for (int i = 0; i < Layout.Count; i++)
		{
			list.Add((i, Layout[i].Type));
			SlotIndexMap[Layout[i].Slot] = i;
		}
		ComponentRegisterInfos = new List<(int, Type)>(list);
	}

	protected int SlotIndex(EOutsideSlot slot)
	{
		if (!SlotIndexMap.TryGetValue(slot, out var value))
		{
			return -1;
		}
		return value;
	}

	protected UUIItem? GetSlotItem(EOutsideSlot slot)
	{
		return GetItem(SlotIndex(slot));
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetupChromeVisibility();
		HideOtherDetailCards();
		if (ShouldShowToggle())
		{
			SetupToggle();
		}
		if (ShouldShowRoleList())
		{
			BuildRoleList();
		}
		RefreshList();
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		if (MultiList != null)
		{
			PlaySequence("Start");
			if (ShouldShowRoleList())
			{
				RefreshRoleListData();
			}
			RefreshList();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (ShouldShowToggle())
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(SlotIndex(EOutsideSlot.ToggleTick));
			if (extendToggle != null)
			{
				extendToggle.OnStateChange.Remove((Action<EToggleState>)OnToggleStateChanged);
			}
		}
		MultiList = null;
		MultiListAnimController = null;
		RoleList = null;
		ScrollDataList.Clear();
		RoleDataList = new List<RoverlikeOutsideRoleData>();
	}

	private void SetupChromeVisibility()
	{
		UUIItem? slotItem = GetSlotItem(EOutsideSlot.PnlRole);
		if (slotItem != null)
		{
			slotItem.SetUIActive(ShouldShowRoleList());
		}
		UUIItem? slotItem2 = GetSlotItem(EOutsideSlot.PnlToggle);
		if (slotItem2 != null)
		{
			slotItem2.SetUIActive(ShouldShowToggle());
		}
		UUIItem? slotItem3 = GetSlotItem(EOutsideSlot.PnlProgress);
		if (slotItem3 != null)
		{
			slotItem3.SetUIActive(ShouldShowCollectProgress());
		}
		SetRoleEmptyActive(active: false);
		UUIItem? slotItem4 = GetSlotItem(EOutsideSlot.PnlRoleLock);
		if (slotItem4 != null)
		{
			slotItem4.SetUIActive(false);
		}
	}

	private void SetRoleEmptyActive(bool active)
	{
		UUIItem? slotItem = GetSlotItem(EOutsideSlot.PnlRoleEmpty);
		if (slotItem != null)
		{
			slotItem.SetUIActive(active);
		}
		UUIItem? slotItem2 = GetSlotItem(EOutsideSlot.PnlRight);
		if (slotItem2 != null)
		{
			slotItem2.SetUIActive(!active);
		}
	}

	private void BuildRoleList()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(SlotIndex(EOutsideSlot.SvRole));
		UUIExtendToggle? extendToggle = GetExtendToggle(SlotIndex(EOutsideSlot.TogRole));
		AActor obj = ((extendToggle != null) ? ((UActorComponent)extendToggle).GetOwner() : null);
		AUIBaseActor val = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
		if (loopScrollViewComponent != null && val != null)
		{
			RoleList = new LoopScrollView<RoverlikeOutsideRoleItem, RoverlikeOutsideRoleData>(loopScrollViewComponent, val, CreateRoleProxy);
			RefreshRoleListData();
		}
	}

	private RoverlikeOutsideRoleItem CreateRoleProxy()
	{
		return new RoverlikeOutsideRoleItem
		{
			OnClickCb = OnRoleClick,
			IsGridSelected = IsRoleSelected,
			GetHasRedDot = IsRoleRedDotVisible
		};
	}

	private void RefreshRoleListData()
	{
		RoleDataList = BuildRoleDataList();
		if (RoleDataList.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (RoverlikeOutsideRoleData roleData in RoleDataList)
		{
			if (roleData.RoleId == SelectedRoleId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			SelectedRoleId = RoleDataList[0].RoleId;
		}
		RoleList?.RefreshByData(RoleDataList);
	}

	protected virtual List<RoverlikeOutsideRoleData> BuildRoleDataList()
	{
		return new List<RoverlikeOutsideRoleData>();
	}

	private void OnRoleClick(RoverlikeOutsideRoleData data, int gridIndex)
	{
		OnRoleRedDotClear(data.RoleId);
		if (data.RoleId == SelectedRoleId)
		{
			RoleList?.RefreshAllGridProxies();
			return;
		}
		SelectedRoleId = data.RoleId;
		RoleList?.RefreshAllGridProxies();
		OnRoleSelected();
		RefreshList();
	}

	protected virtual void OnRoleSelected()
	{
	}

	protected virtual bool IsRoleRedDotVisible(RoverlikeOutsideRoleData data, int gridIndex)
	{
		return data.HasRedDot;
	}

	protected virtual void OnRoleRedDotClear(int roleId)
	{
	}

	protected void RefreshRoleGrids()
	{
		RoleList?.RefreshAllGridProxies();
	}

	private bool IsRoleSelected(RoverlikeOutsideRoleData data, int gridIndex)
	{
		return data.RoleId == SelectedRoleId;
	}

	protected bool IsSelectedRoleUnlocked()
	{
		RoverlikeOutsideRoleData roverlikeOutsideRoleData = null;
		foreach (RoverlikeOutsideRoleData roleData in RoleDataList)
		{
			if (roleData.RoleId == SelectedRoleId)
			{
				roverlikeOutsideRoleData = roleData;
				break;
			}
		}
		return roverlikeOutsideRoleData?.Unlocked ?? true;
	}

	protected int GetSelectedRoleId()
	{
		return SelectedRoleId;
	}

	private void SetupToggle()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(SlotIndex(EOutsideSlot.ToggleTick));
		if (extendToggle != null)
		{
			ShowAllChecked = false;
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChanged);
		}
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		ShowAllChecked = (int)state == 1;
		RefreshList();
	}

	protected bool IsShowAllChecked()
	{
		return ShowAllChecked;
	}

	private void RefreshCollectProgress()
	{
		if (ShouldShowCollectProgress())
		{
			(int, int) tuple = ActivityData?.GetItemUnlockProgress() ?? (0, 0);
			UUIText? text = GetText(SlotIndex(EOutsideSlot.TxtProgress));
			if (text != null)
			{
				text.SetText($"{tuple.Item1}/{tuple.Item2}", true);
			}
		}
	}

	protected void RefreshList()
	{
		ScrollDataList.Clear();
		SelectedGridIndex = -1;
		if (ShouldShowRoleList() && !IsSelectedRoleUnlocked())
		{
			ShowRoleLocked();
			return;
		}
		SetRoleEmptyActive(active: false);
		UUIItem? slotItem = GetSlotItem(EOutsideSlot.PnlItem);
		if (slotItem != null)
		{
			slotItem.SetUIActive(true);
		}
		int num = BuildScrollDataList();
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = 0;
		MultiList.RefreshByData(multiTemplateScrollViewRefreshContext);
		PlayListInturnAnimation();
		RefreshCollectProgress();
		if (num >= 0)
		{
			SelectByGridIndex(num);
		}
		else
		{
			ShowEmptyDetail();
		}
	}

	private void ShowRoleLocked()
	{
		RoverlikeOutsideRoleData roverlikeOutsideRoleData = null;
		foreach (RoverlikeOutsideRoleData roleData in RoleDataList)
		{
			if (roleData.RoleId == SelectedRoleId)
			{
				roverlikeOutsideRoleData = roleData;
				break;
			}
		}
		UUIItem? slotItem = GetSlotItem(EOutsideSlot.PnlItem);
		if (slotItem != null)
		{
			slotItem.SetUIActive(false);
		}
		SetRoleEmptyActive(active: true);
		MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(ScrollDataList);
		MultiList.RefreshByData(context);
		ShowEmptyDetail();
		string unlockDesc = ((!string.IsNullOrEmpty(roverlikeOutsideRoleData?.UnlockDesc)) ? roverlikeOutsideRoleData.UnlockDesc : "RoverRogue_SystemShow_RoleLocked");
		OnRefreshRoleLockedDesc(unlockDesc);
	}

	protected virtual void OnRefreshRoleLockedDesc(string unlockDesc)
	{
	}

	protected void PushTitle(string titleKey)
	{
		RoverlikeOutsideTitleTemplateData roverlikeOutsideTitleTemplateData = new RoverlikeOutsideTitleTemplateData();
		roverlikeOutsideTitleTemplateData.Data = new RoverlikeOutsideTitleData
		{
			TitleKey = titleKey
		};
		ScrollDataList.Add(roverlikeOutsideTitleTemplateData);
	}

	protected void PushTitleIcon(string iconPath)
	{
		RoverlikeOutsideTitleTemplateData roverlikeOutsideTitleTemplateData = new RoverlikeOutsideTitleTemplateData();
		roverlikeOutsideTitleTemplateData.Data = new RoverlikeOutsideTitleData
		{
			IconPath = iconPath
		};
		ScrollDataList.Add(roverlikeOutsideTitleTemplateData);
	}

	protected void PushTitleIconWithText(string iconPath, string titleKey)
	{
		RoverlikeOutsideTitleTemplateData roverlikeOutsideTitleTemplateData = new RoverlikeOutsideTitleTemplateData();
		roverlikeOutsideTitleTemplateData.Data = new RoverlikeOutsideTitleData
		{
			IconPath = iconPath,
			TitleKey = titleKey
		};
		ScrollDataList.Add(roverlikeOutsideTitleTemplateData);
	}

	protected int PushGrid(RoverlikeGainEntry entry)
	{
		RoverlikeOutsideEntryGridItemTemplateData roverlikeOutsideEntryGridItemTemplateData = new RoverlikeOutsideEntryGridItemTemplateData();
		roverlikeOutsideEntryGridItemTemplateData.Data = entry;
		roverlikeOutsideEntryGridItemTemplateData.OnClickCb = OnGridClick;
		roverlikeOutsideEntryGridItemTemplateData.IsSelected = IsGridSelected;
		roverlikeOutsideEntryGridItemTemplateData.GetLockState = IsGridLocked;
		ScrollDataList.Add(roverlikeOutsideEntryGridItemTemplateData);
		return ScrollDataList.Count - 1;
	}

	private void SelectByGridIndex(int gridIndex)
	{
		int selectedGridIndex = SelectedGridIndex;
		SelectedGridIndex = gridIndex;
		if (selectedGridIndex >= 0 && selectedGridIndex != gridIndex)
		{
			MultiList.RefreshProxyDirectly(selectedGridIndex);
		}
		MultiList.RefreshProxyDirectly(gridIndex);
		RoverlikeGainEntry entry = ScrollDataList[gridIndex].Data as RoverlikeGainEntry;
		RefreshDetail(entry);
	}

	private void RefreshDetail(RoverlikeGainEntry? entry)
	{
		if (entry == null || entry.ConfigId <= 0)
		{
			ShowEmptyDetail();
			return;
		}
		UUIItem? detailItemComponent = GetDetailItemComponent();
		if (detailItemComponent != null)
		{
			detailItemComponent.SetUIActive(true);
		}
		RefreshDetailCard(entry);
	}

	private void ShowEmptyDetail()
	{
		UUIItem? detailItemComponent = GetDetailItemComponent();
		if (detailItemComponent != null)
		{
			detailItemComponent.SetUIActive(false);
		}
	}

	private void HideOtherDetailCards()
	{
		UUIItem detailItemComponent = GetDetailItemComponent();
		EOutsideSlot[] array = new EOutsideSlot[3]
		{
			EOutsideSlot.ItemBlessDetail,
			EOutsideSlot.ItemPropDetail,
			EOutsideSlot.ItemReinforceDetail
		};
		foreach (EOutsideSlot slot in array)
		{
			UUIItem slotItem = GetSlotItem(slot);
			if (slotItem != null && slotItem != detailItemComponent)
			{
				slotItem.SetUIActive(false);
			}
		}
	}

	private void OnGridClick(RoverlikeGainEntry data, int gridIndex)
	{
		if (gridIndex != SelectedGridIndex)
		{
			PlaySequence("Switch");
			SelectByGridIndex(gridIndex);
		}
	}

	private bool IsGridSelected(RoverlikeGainEntry data, int gridIndex)
	{
		return gridIndex == SelectedGridIndex;
	}

	private bool IsGridLocked(RoverlikeGainEntry data, int gridIndex)
	{
		return IsEntryLocked(data);
	}

	protected void PlaySequence(string sequenceName)
	{
		UiViewSequence?.PlayOrReplaySequenceByName(sequenceName);
	}

	private void PlayListInturnAnimation()
	{
		UUIInturnAnimController? multiListAnimController = MultiListAnimController;
		if (multiListAnimController != null)
		{
			multiListAnimController.Play("", -1, true);
		}
	}

	protected abstract UniTask CreateDetailCardAsync();

	protected abstract void RefreshDetailCard(RoverlikeGainEntry entry);

	protected abstract UUIItem? GetDetailItemComponent();

	protected abstract int BuildScrollDataList();

	protected abstract bool IsEntryLocked(RoverlikeGainEntry entry);

	protected virtual bool ShouldShowRoleList()
	{
		return false;
	}

	protected virtual bool ShouldShowToggle()
	{
		return false;
	}

	protected virtual bool ShouldShowCollectProgress()
	{
		return false;
	}
}
