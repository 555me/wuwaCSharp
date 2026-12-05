using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.MarkMenu;

public class MarkMenu : WorldMapSecondaryUi
{
	public static class EComponents
	{
		public const int Modal = 0;

		public const int ScrollView = 1;

		public const int MenuItemRoot = 2;

		public const int MenuItem = 3;
	}

	private List<MarkMenuItem>? MarkMenuItems;

	private List<UUIItem> MenuUiItems = new List<UUIItem>();

	private List<UUIItem> UsedUiItems = new List<UUIItem>();

	public override string GetResourceId()
	{
		return "UiItem_MarkList_Prefab";
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(Close));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private List<UUIItem> GetOrAddUsedItems(int count)
	{
		UsedUiItems.Clear();
		int num = count - MenuUiItems.Count;
		for (int i = 0; i < num; i++)
		{
			UUIItem item = LguiUtil.Instance.CopyItem(GetItem(3), (USceneComponent?)(object)GetItem(2));
			MenuUiItems.Add(item);
		}
		for (int j = 0; j < MenuUiItems.Count; j++)
		{
			bool flag = j < count;
			if (flag)
			{
				UsedUiItems.Add(MenuUiItems[j]);
			}
			MenuUiItems[j].SetUIActive(flag);
		}
		return UsedUiItems;
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length == 0)
		{
			return;
		}
		List<MarkItem> list = param[0] as List<MarkItem>;
		UsedUiItems = GetOrAddUsedItems(list.Count);
		MarkMenuItems = new List<MarkMenuItem>(list.Count);
		int num = 0;
		foreach (MarkItem item in list)
		{
			MarkItem markItem = item;
			MarkMenuItem markMenuItem = new MarkMenuItem();
			UUIItem uiItem = UsedUiItems[num++];
			UniTaskExtensions.ContinueWith(markMenuItem.Init(uiItem, markItem), (Action)OnCreateDone);
			void OnCreateDone()
			{
				markMenuItem.SetOnClick((EToggleState state) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Invalid comparison between Unknown and I4
					//IL_000a: Unknown result type (might be due to invalid IL or missing references)
					//IL_003d: Unknown result type (might be due to invalid IL or missing references)
					if ((int)state == 1)
					{
						UniTaskExtensions.ContinueWith(markMenuItem.PlayReleaseSequence(), (Action)(() =>
						{
							EventSystem.Instance.Emit(EEventName.MarkMenuClickItem, markItem);
						}));
					}
				});
				MarkMenuItems.Add(markMenuItem);
				UUIItem? rootItem = RootItem;
				if (rootItem != null)
				{
					rootItem.SetUIActive(true);
				}
			}
		}
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		if (MarkMenuItems == null || MarkMenuItems.Count == 0)
		{
			return;
		}
		foreach (MarkMenuItem markMenuItem in MarkMenuItems)
		{
			UUIItem rootItem = markMenuItem.GetRootItem();
			if (rootItem != null)
			{
				MenuUiItems.Remove(rootItem);
			}
			markMenuItem.Destroy();
		}
	}

	protected override void OnBeforeDestroy()
	{
		MarkMenuItems = null;
		MenuUiItems.Clear();
		UsedUiItems.Clear();
	}

	protected override bool GetNeedBgItem()
	{
		return false;
	}
}
