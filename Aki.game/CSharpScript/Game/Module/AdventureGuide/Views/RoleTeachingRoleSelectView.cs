using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class RoleTeachingRoleSelectView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponent
	{
		RoleScroll = 1,
		ConfirmText = 2,
		ConfirmButton = 3,
		CloseButton = 4,
		BottomGroup = 5,
		FilterSortEntrance = 8,
		TipsText = 9,
		RoleItem = 10,
		NoneRoleTips = 11,
		DetailButton = 12,
		LoadingItem = 13,
		DisableClickMask = 14,
		BottomTipsText = 15,
		YellowTipPanel = 16
	}

	private RoleTeachingRoleSelectViewData? Data;

	private LoopScrollView<RoleTeachingSelectGrid, RoleDataBase>? RoleScroll;

	private FilterSortEntrance<RoleDataBase>? FilterSort;

	private readonly Dictionary<int, RoleTeachingData> TeachingData = new Dictionary<int, RoleTeachingData>();

	private List<RoleDataBase> VisibleRoles = new List<RoleDataBase>();

	private int SelectedRoleId;

	private int RefreshVersion;

	private bool IsRefreshing;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(ConfirmSelection));
		num++;
		span2[num] = (4, new Action(CancelSelection));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Data = OpenParam as RoleTeachingRoleSelectViewData;
		SelectedRoleId = Data?.SelectedRoleId ?? 0;
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(10)).GetOwner();
		RoleScroll = new LoopScrollView<RoleTeachingSelectGrid, RoleDataBase>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateRoleGrid);
		GetItem(5).SetUIActive(false);
		((UUIItem)GetText(9)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(12)).RootUIComp.Get().SetUIActive(false);
		GetItem(13).SetUIActive(false);
		GetItem(14).SetUIActive(false);
		((UUIItem)GetText(15)).SetUIActive(false);
		GetItem(16).SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "FastFormation_Finish");
		List<RoleDataBase> list = new List<RoleDataBase>();
		if (Data != null)
		{
			foreach (RoleTeachingData roleData in Data.RoleDataList)
			{
				TeachingData[roleData.RoleInfo.Id] = new RoleTeachingData(roleData.RoleData, in roleData.Config)
				{
					IsComplete = AdventureGuideModel.Instance.IsRoleTeachingComplete(in roleData.Config)
				};
				list.Add(roleData.RoleData);
			}
		}
		if (!TeachingData.ContainsKey(SelectedRoleId) && list.Count > 0)
		{
			SelectedRoleId = list[0].GetRoleId();
		}
		FilterSort = new FilterSortEntrance<RoleDataBase>(GetItem(8), UpdateRoleList, false);
		FilterSort.UpdateData(EFilterSortGroupId.RoleTeaching, list, TeachingData);
	}

	private RoleTeachingSelectGrid CreateRoleGrid()
	{
		RoleTeachingSelectGrid roleTeachingSelectGrid = new RoleTeachingSelectGrid(TeachingData);
		roleTeachingSelectGrid.BindOnExtendToggleStateChanged(OnRoleToggle);
		roleTeachingSelectGrid.BindOnCanExecuteChange(CanChangeRole);
		return roleTeachingSelectGrid;
	}

	private void UpdateRoleList(List<RoleDataBase> roles, bool isOutsideChange, EFilterSortType operationType)
	{
		List<RoleDataBase> visibleRoles = new List<RoleDataBase>(roles);
		int version = ++RefreshVersion;
		IsRefreshing = true;
		RefreshConfirmButton();
		RoleScroll.DeselectCurrentGridProxy();
		RoleScroll.RefreshByData(visibleRoles, keepContentPosition: false, () =>
		{
			if (!IsDestroyOrDestroying && !WaitToDestroy && version == RefreshVersion)
			{
				VisibleRoles = visibleRoles;
				IsRefreshing = false;
				RoleScroll.DeselectCurrentGridProxy();
				int num = VisibleRoles.FindIndex((RoleDataBase role) => role.GetRoleId() == SelectedRoleId);
				if (num >= 0)
				{
					RoleScroll.SelectGridProxy(num);
					RoleScroll.ScrollToGridIndex(num);
				}
				GetItem(11).SetUIActive(VisibleRoles.Count == 0);
				RefreshConfirmButton();
			}
		});
	}

	private void OnRoleToggle(MediumItemGridExtendCallback parameter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (IsRefreshing || (int)parameter.State != 1)
		{
			return;
		}
		object data = parameter.Data;
		RoleDataBase role = data as RoleDataBase;
		if (role != null)
		{
			int num = VisibleRoles.FindIndex((RoleDataBase item) => item.GetRoleId() == role.GetRoleId());
			if (num >= 0)
			{
				RoleScroll.DeselectCurrentGridProxy();
				SelectedRoleId = role.GetRoleId();
				RoleScroll.SelectGridProxy(num);
				RefreshConfirmButton();
			}
		}
	}

	private bool CanChangeRole(object? data, bool isForceSelected, EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (!IsRefreshing)
		{
			if ((int)state == 1)
			{
				if (data is RoleDataBase roleDataBase)
				{
					return roleDataBase.GetRoleId() != SelectedRoleId;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool CanConfirm()
	{
		if (!IsRefreshing && Data != null)
		{
			return VisibleRoles.Exists((RoleDataBase role) => role.GetRoleId() == SelectedRoleId);
		}
		return false;
	}

	private void RefreshConfirmButton()
	{
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(CanConfirm());
	}

	private void ConfirmSelection()
	{
		if (CanConfirm())
		{
			Data.OnConfirm(SelectedRoleId);
			CloseMe();
		}
	}

	private void CancelSelection()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		RefreshVersion++;
		FilterSort?.Destroy();
		FilterSort = null;
		RoleScroll?.ClearGridProxies();
		RoleScroll = null;
		Data = null;
		TeachingData.Clear();
		VisibleRoles.Clear();
	}
}
