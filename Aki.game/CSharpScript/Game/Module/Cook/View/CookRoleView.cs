using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookRoleView : UiViewBase
{
	public enum ECookRoleDefine
	{
		CookRoleLoopScroll,
		CookRoleItem,
		ConfirmButton,
		TxtConfirm
	}

	private LoopScrollView<CookRoleItem, ICookRoleItemData>? RoleItemScrollView;

	private List<ICookRoleItemData>? RoleItemDataList;

	private int ItemId;

	private int TmpId;

	public CookRoleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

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
		span2[num] = (2, (Action)(() =>
		{
			OnConfirm();
		}));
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
		RoleItemScrollView = new LoopScrollView<CookRoleItem, ICookRoleItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		LguiUtil.Instance.SetLocalText(GetText(3), "CookSelectRoleButtonText");
		ShowView((OpenParam as int?).Value);
	}

	protected override void OnBeforeShow()
	{
		ChildPopView?.PopItem?.SetTexBgVisible(bVisible: false);
	}

	private CookRoleItem OnGridProxyCreate()
	{
		CookRoleItem cookRoleItem = new CookRoleItem();
		cookRoleItem.BindOnClickedCallback(RefreshConfirm);
		return cookRoleItem;
	}

	public void HideView(bool isHide)
	{
		SetActive(!isHide);
	}

	public void ShowView(int itemId)
	{
		SetActive(visibility: true);
		CookModel.Instance.CurrentCookViewType = ECookDataType.CookRole;
		ItemId = itemId;
		TmpId = CookModel.Instance.CurrentCookRoleId.Value;
		RefreshCookRoleScroll();
	}

	private void RefreshCookRoleScroll()
	{
		RoleItemDataList = CookModel.Instance.GetCookRoleItemDataList(ItemId);
		RoleItemScrollView.ReloadData(RoleItemDataList);
		SetSelectedPhantomItem();
	}

	private void SetSelectedPhantomItem()
	{
		int i = 0;
		RoleItemScrollView.DeselectCurrentGridProxy();
		if (RoleItemDataList.Count != 0)
		{
			for (; i < RoleItemDataList.Count && TmpId != RoleItemDataList[i].RoleId; i++)
			{
			}
			RoleItemScrollView.ScrollToGridIndex(i);
			RoleItemScrollView.SelectGridProxy(i);
		}
	}

	private void RefreshConfirm(int roleId)
	{
		TmpId = roleId;
		int i = 0;
		RoleItemScrollView.DeselectCurrentGridProxy();
		if (RoleItemDataList.Count != 0)
		{
			for (; i < RoleItemDataList.Count && roleId != RoleItemDataList[i].RoleId; i++)
			{
			}
			RoleItemScrollView.SelectGridProxy(i);
			RoleItemScrollView.RefreshGridProxy(i);
		}
	}

	private void OnConfirm()
	{
		CookModel.Instance.CurrentCookRoleId = TmpId;
		CloseMe();
		EventSystem.Instance.Emit(EEventName.CloseCookRole);
	}
}
