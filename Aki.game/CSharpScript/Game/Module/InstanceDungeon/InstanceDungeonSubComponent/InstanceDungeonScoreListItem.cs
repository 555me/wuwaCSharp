using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonScoreListItem : UiPanelBase
{
	private enum EComponent
	{
		FullRootItem,
		TitleText1,
		ScoreText1,
		TitleText2,
		ScoreText2,
		TitleText3,
		ScoreText3,
		EmptyRootItem,
		MedalTexture
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(InstanceDungeonScoreListItemData? data)
	{
		bool flag = data == null || string.IsNullOrEmpty(data.MedalPathId);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (!flag)
		{
			LguiUtil.Instance.TrySetLocalTextNew(GetText(1), data.TitleTextId1);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(3), data.TitleTextId2);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(5), data.TitleTextId3);
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(data.ScoreText1, true);
			}
			UUIText? text3 = GetText(4);
			if (text3 != null)
			{
				text3.SetText(data.ScoreText2, true);
			}
			UUIText? text4 = GetText(6);
			if (text4 != null)
			{
				text4.SetText(data.ScoreText3, true);
			}
			TrySetTextureByPath(data.MedalPathId, GetTexture(8));
		}
	}
}
