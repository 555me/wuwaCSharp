using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.TrackMenu;

public class TrackMenuPanel : WorldMapSecondaryUi
{
	public static class EChildType
	{
		public const int VerticalLayout = 0;

		public const int ItemRoot = 1;

		public const int BtnMask = 2;
	}

	private TrackMenuItem[] TrackMenuItems = Array.Empty<TrackMenuItem>();

	private readonly List<UUIItem> MenuUiItems = new List<UUIItem>();

	public override string GetResourceId()
	{
		return "UiItem_MapHandleNav";
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(Close));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void UpdateMenuUiItems(int count)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int count2 = MenuUiItems.Count;
		if (count == count2)
		{
			return;
		}
		if (count > count2)
		{
			for (int i = count2; i < count; i++)
			{
				LguiUtil instance = LguiUtil.Instance;
				UUIItem? item = GetItem(1);
				UUIVerticalLayout? verticalLayout = GetVerticalLayout(0);
				Nullable val = ((verticalLayout != null) ? new Nullable(((ULGUIBehaviour)verticalLayout).RootUIComp) : ((Nullable)null));
				UUIItem item2 = instance.CopyItem(item, (USceneComponent?)(object)(val.HasValue ? TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault()) : null));
				MenuUiItems.Add(item2);
			}
		}
		else
		{
			for (int j = count; j < count2; j++)
			{
				MenuUiItems[j].SetUIActive(false);
			}
		}
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length != 0 && param[0] is List<ITrackMenuItemData> list)
		{
			UpdateMenuUiItems(list.Count);
			TrackMenuItems = new TrackMenuItem[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				ITrackMenuItemData trackData = list[i];
				TrackMenuItem trackMenuItem = new TrackMenuItem();
				TrackMenuItems[i] = trackMenuItem;
				UniTaskExtensions.Forget(trackMenuItem.Init(MenuUiItems[i], trackData));
			}
		}
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
		if (TrackMenuItems.Length != 0)
		{
			MenuUiItems.RemoveRange(0, Math.Min(TrackMenuItems.Length, MenuUiItems.Count));
		}
		TrackMenuItem[] trackMenuItems = TrackMenuItems;
		for (int i = 0; i < trackMenuItems.Length; i++)
		{
			trackMenuItems[i]?.Destroy();
		}
		TrackMenuItems = Array.Empty<TrackMenuItem>();
	}

	protected override void OnBeforeDestroy()
	{
		TrackMenuItems = Array.Empty<TrackMenuItem>();
	}

	protected override bool GetNeedBgItem()
	{
		return false;
	}
}
