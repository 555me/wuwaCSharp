using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonRightTitleItem : UiPanelBase
{
	private enum EChildType
	{
		TextInstanceName,
		TextInstanceDesc,
		ElementItem
	}

	private InstanceDungeonRecommendElementItem? InstanceDungeonRecommendElementItem;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void RefreshItem(string name, string desc, List<int> element)
	{
		SetActive(visibility: true);
		GetText(0).ShowTextNew(name);
		GetText(1).ShowTextNew(desc);
		UpdateInstanceDungeonRecommendElementItem(element);
	}

	public void RefreshName(string name)
	{
		GetText(0).SetText(name, true);
	}

	public void RefreshDesc(string desc)
	{
		GetText(1).SetText(desc, true);
	}

	public void UpdateInstanceDungeonRecommendElementItem(List<int>? element)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (element == null || element.Count <= 0)
		{
			InstanceDungeonRecommendElementItem?.SetActive(visibility: false);
		}
		else if (InstanceDungeonRecommendElementItem == null)
		{
			InstanceDungeonRecommendElementItem = new InstanceDungeonRecommendElementItem();
			UniTaskExtensions.ContinueWith(InstanceDungeonRecommendElementItem.CreateThenShowByResourceIdAsync("UiItem_InstanceDungeon_RecommendElement", GetItem(2)), (Action)(() =>
			{
				InstanceDungeonRecommendElementItem?.RefreshItem(element);
			}));
		}
		else
		{
			InstanceDungeonRecommendElementItem?.SetActive(visibility: true);
			InstanceDungeonRecommendElementItem?.RefreshItem(element);
		}
	}
}
