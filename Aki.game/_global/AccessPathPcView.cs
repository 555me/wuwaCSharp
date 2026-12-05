using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AccessPathPcView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildComponentType
	{
		AccessPathButtonItem,
		CheckButton,
		LeaveButton,
		CheckButtonDisJs,
		CheckButtonDisSb,
		CheckButtonHlJs,
		CheckButtonHlSb,
		CheckButtonNorJs,
		CheckButtonNorSb,
		CheckButtonPreJs,
		CheckButtonPreSb,
		LeaveButtonDisJs,
		LeaveButtonDisSb,
		LeaveButtonHlJs,
		LeaveButtonHlSb,
		LeaveButtonNorJs,
		LeaveButtonNorSb,
		LeaveButtonPreJs,
		LeaveButtonPreSb
	}

	private readonly List<AccessPathPcButton> AccessPathButtonList = new List<AccessPathPcButton>();

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUISprite));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(OnClickedCheckButton));
		num++;
		span2[num] = (2, new Action(OnClickedLeaveButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RefreshShortcutKey();
		RefreshAccessPathButtons();
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		foreach (AccessPathPcButton accessPathButton in AccessPathButtonList)
		{
			accessPathButton.Destroy();
		}
		AccessPathButtonList.Clear();
		RemoveEvents();
	}

	public void AddEvents()
	{
	}

	public void RemoveEvents()
	{
	}

	private void OnClickedCheckButton()
	{
	}

	private void OnClickedLeaveButton()
	{
		UiManager.Instance.CloseView(EUiViewName.AccessPathPcView);
	}

	private void RefreshAccessPathButtons()
	{
		Span<int> itemAccess = InventoryModel.Instance.GetSelectedItemData().GetItemDataBase().GetItemAccess();
		UUIItem item = GetItem(0);
		Span<int> span = itemAccess;
		for (int i = 0; i < span.Length; i++)
		{
			int accessPathId = span[i];
			AccessPathPcButton item2 = new AccessPathPcButton(item, accessPathId);
			AccessPathButtonList.Add(item2);
		}
	}

	private void RefreshShortcutKey()
	{
		bool shortcutKeyDisplay = Info.Instance.IsInKeyBoard();
		SetShortcutKeyDisplay(shortcutKeyDisplay);
	}

	private void SetShortcutKeyDisplay(bool bPc)
	{
		UUISprite sprite = GetSprite(3);
		UUIItem item = GetItem(4);
		UUISprite sprite2 = GetSprite(5);
		UUIItem item2 = GetItem(6);
		UUISprite sprite3 = GetSprite(7);
		UUIItem item3 = GetItem(8);
		UUISprite sprite4 = GetSprite(9);
		UUIItem item4 = GetItem(10);
		UUISprite sprite5 = GetSprite(11);
		UUIItem item5 = GetItem(12);
		UUISprite sprite6 = GetSprite(13);
		UUIItem item6 = GetItem(14);
		UUISprite sprite7 = GetSprite(15);
		UUIItem item7 = GetItem(16);
		UUISprite sprite8 = GetSprite(17);
		UUIItem? item8 = GetItem(18);
		((UUIItem)sprite).SetUIActive(bPc);
		item.SetUIActive(!bPc);
		((UUIItem)sprite2).SetUIActive(bPc);
		item2.SetUIActive(!bPc);
		((UUIItem)sprite3).SetUIActive(bPc);
		item3.SetUIActive(!bPc);
		((UUIItem)sprite4).SetUIActive(bPc);
		item4.SetUIActive(!bPc);
		((UUIItem)sprite5).SetUIActive(bPc);
		item5.SetUIActive(!bPc);
		((UUIItem)sprite6).SetUIActive(bPc);
		item6.SetUIActive(!bPc);
		((UUIItem)sprite7).SetUIActive(bPc);
		item7.SetUIActive(!bPc);
		((UUIItem)sprite8).SetUIActive(bPc);
		item8.SetUIActive(!bPc);
	}
}
