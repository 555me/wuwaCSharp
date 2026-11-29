using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeBuffListItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int DebuffItemScroll = 1;

		public const int ItemBossDebuffItem = 2;
	}

	private GenericScrollViewNew<RoguelikeBossChallengeDebuffItem, RoguelikeBossChallengeBuffData>? DebuffScrollView;

	protected List<RoguelikeBossChallengeBuffData> CurrentDataList = new List<RoguelikeBossChallengeBuffData>();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<RoguelikeBossChallengeDebuffItem> gridProxyCreateFunction = CreateDebuffItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		DebuffScrollView = new GenericScrollViewNew<RoguelikeBossChallengeDebuffItem, RoguelikeBossChallengeBuffData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public void RefreshBuffList(List<RoguelikeBossChallengeBuffData> dataList)
	{
		CurrentDataList = dataList;
		DebuffScrollView?.RefreshByData(dataList);
	}

	protected override void OnBeforeDestroy()
	{
		DebuffScrollView = null;
		CurrentDataList = new List<RoguelikeBossChallengeBuffData>();
	}

	private RoguelikeBossChallengeDebuffItem CreateDebuffItem()
	{
		return new RoguelikeBossChallengeDebuffItem();
	}
}
