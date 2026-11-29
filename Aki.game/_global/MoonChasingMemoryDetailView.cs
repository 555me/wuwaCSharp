using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MoonChasingMemoryDetailView : UiViewBase
{
	private static class EComponents
	{
		public const int Caption = 0;

		public const int ContentLayoutA = 1;

		public const int ContentA = 2;

		public const int ContentLayoutB = 3;

		public const int ContentB = 4;
	}

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<MemoryContentItemA, IMemoryItemData>? ContentLayoutA;

	private GenericLayout<MemoryContentItemB, IMemoryItemData>? ContentLayoutB;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem))
		};
	}

	public MoonChasingMemoryDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(CloseSelf);
		ContentLayoutA = new GenericLayout<MemoryContentItemA, IMemoryItemData>((UUILayoutBase)(object)GetGridLayout(1), OnCreateContentA);
		ContentLayoutB = new GenericLayout<MemoryContentItemB, IMemoryItemData>((UUILayoutBase)(object)GetHorizontalLayout(3), OnCreateContentB);
	}

	protected override void OnBeforeShow()
	{
		if (!(OpenParam is List<IMemoryItemData> list))
		{
			return;
		}
		List<IMemoryItemData> list2 = new List<IMemoryItemData>();
		foreach (IMemoryItemData item in list)
		{
			if (item.Classify == EMemoryClassify.Normal)
			{
				list2.Add(item);
			}
		}
		ContentLayoutA.RefreshByData(list2);
		List<IMemoryItemData> list3 = new List<IMemoryItemData>();
		foreach (IMemoryItemData item2 in list)
		{
			if (item2.Classify == EMemoryClassify.Important)
			{
				list3.Add(item2);
			}
		}
		ContentLayoutB.RefreshByData(list3);
	}

	private MemoryContentItemA OnCreateContentA()
	{
		return new MemoryContentItemA();
	}

	private MemoryContentItemB OnCreateContentB()
	{
		return new MemoryContentItemB();
	}
}
