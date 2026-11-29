using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapNote;

public class WorldMapNoteItemNew : GridProxyAbstract<WorldMapNoteItemData>
{
	public static class EChildType
	{
		public const int SpriteIcon = 0;

		public const int TxtDesc = 1;

		public const int BtnNote = 2;

		public const int ItemNormalBg = 3;

		public const int ItemReceivedBg = 4;

		public const int ItemAvailable = 5;

		public const int ItemUnAvailable = 6;
	}

	private WorldMapNoteItemData? DataParam;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(WorldMapNoteItemData data, bool isSelected, int gridIndex)
	{
		DataParam = data;
		UUISprite sprite = GetSprite(0);
		SetSpriteByPath(data.IconRes, sprite, setSize: true);
		UUIText text = GetText(1);
		if (!string.IsNullOrEmpty(data.CustomDesc))
		{
			if (text != null)
			{
				text.SetText(data.CustomDesc, true);
			}
		}
		else if (text != null)
		{
			text.ShowTextNew(data.DescId);
		}
		EMapNoteStyle noteStyle = data.NoteStyle;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(noteStyle == EMapNoteStyle.Normal);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(noteStyle == EMapNoteStyle.Normal);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(noteStyle == EMapNoteStyle.Available);
		}
		UUIItem? item4 = GetItem(5);
		if (item4 != null)
		{
			item4.SetUIActive(noteStyle == EMapNoteStyle.Available);
		}
	}

	private void OnClick()
	{
		if (DataParam != null)
		{
			DataParam.ClickCallback(DataParam.Id);
		}
	}
}
