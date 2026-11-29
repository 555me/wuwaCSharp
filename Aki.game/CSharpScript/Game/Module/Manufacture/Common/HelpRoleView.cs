using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class HelpRoleView : UiNavigationView
{
	private class EHelpRoleDefine
	{
		public const int HelpRoleLoopScroll = 0;

		public const int HelpRoleItem = 1;

		public const int ConfirmButton = 2;

		public const int ConfirmText = 3;
	}

	private LoopScrollView<HelpRoleItem, ICommonRoleItemData>? RoleItemScrollView;

	private List<ICommonRoleItemData>? RoleItemDataList;

	private int ItemId;

	private int TmpId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeDestroy()
	{
		if (RoleItemScrollView != null)
		{
			RoleItemScrollView.ClearGridProxies();
			RoleItemScrollView = null;
		}
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		RoleItemScrollView = new LoopScrollView<HelpRoleItem, ICommonRoleItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
	}

	private HelpRoleItem OnGridProxyCreate()
	{
		HelpRoleItem helpRoleItem = new HelpRoleItem();
		helpRoleItem.BindOnClickedCallback(RefreshConfirm);
		return helpRoleItem;
	}

	public void HideView(bool isHide)
	{
		SetActive(!isHide);
	}

	public void ShowView(int itemId)
	{
		SetActive(visibility: true);
		EventSystem.Instance.Emit(EEventName.SwitchViewType, EViewType.RoleViewType);
		ItemId = itemId;
		TmpId = CommonManager.Instance.GetCurrentRoleId().Value;
		RefreshHelpRoleScroll();
	}

	private void RefreshHelpRoleScroll()
	{
		RoleItemDataList = CommonManager.Instance.GetHelpRoleItemDataList(ItemId);
		RoleItemScrollView.ReloadData(RoleItemDataList);
		SetSelectedRoleItem();
	}

	private void SetSelectedRoleItem()
	{
		int i = 0;
		RoleItemScrollView.DeselectCurrentGridProxy();
		for (; i < RoleItemDataList.Count && TmpId != RoleItemDataList[i].RoleId; i++)
		{
		}
		RoleItemScrollView.ScrollToGridIndex(i);
		RoleItemScrollView.SelectGridProxy(i);
	}

	private void RefreshConfirm(int roleId)
	{
		TmpId = roleId;
		int i = 0;
		RoleItemScrollView.DeselectCurrentGridProxy();
		for (; i < RoleItemDataList.Count && roleId != RoleItemDataList[i].RoleId; i++)
		{
		}
		if (RoleItemScrollView.IsGridDisplaying(i))
		{
			RoleItemScrollView.SelectGridProxy(i);
			RoleItemScrollView.RefreshGridProxy(i);
		}
	}

	private void OnConfirm()
	{
		CommonManager.Instance.SetCurrentRoleId(TmpId);
		EventSystem.Instance.Emit(EEventName.CloseHelpRole);
	}
}
