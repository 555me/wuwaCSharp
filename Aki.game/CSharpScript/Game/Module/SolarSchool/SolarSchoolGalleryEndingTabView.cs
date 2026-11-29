using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolGalleryEndingTabView : UiTabViewBase
{
	private class EComponents
	{
		public const int LoopScroll = 0;

		public const int ScrollItem = 1;

		public const int ConsumText = 2;

		public const int ConsumValueText = 3;
	}

	private LoopScrollView<SolarSchoolGalleryEndingTabItem, SolarSchoolGalleryData>? ScrollView;

	private SolarSchoolActivityData? ActivityData;

	private bool ShowStartSequence = true;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		ScrollView = new LoopScrollView<SolarSchoolGalleryEndingTabItem, SolarSchoolGalleryData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitScrollItem);
		ActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
	}

	protected override void OnBeforeShow()
	{
		RefreshView();
		if (ShowStartSequence)
		{
			LoopScrollView<SolarSchoolGalleryEndingTabItem, SolarSchoolGalleryData>? scrollView = ScrollView;
			if (scrollView != null)
			{
				scrollView.GetUiAnimController().Play("", -1, false);
			}
			ShowStartSequence = false;
		}
		UiViewSequence.PlayOrReplaySequenceByName("Switch");
	}

	private SolarSchoolGalleryEndingTabItem InitScrollItem()
	{
		return new SolarSchoolGalleryEndingTabItem();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "GalleryEnding" || !int.TryParse(configParams[1], out var result) || result <= 0)
		{
			return null;
		}
		int gridIndex = result - 1;
		if (ScrollView?.TryGetCachedData(gridIndex) == null)
		{
			return null;
		}
		ScrollView.ScrollToGridIndex(gridIndex, playGridAnim: false);
		UUIItem val = ScrollView.UnsafeGetGridProxy(gridIndex)?.GetGuideEndingItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SolarSchoolGalleryUpdate, (Action)RefreshView);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SolarSchoolGalleryUpdate, (Action)RefreshView);
	}

	private void RefreshView()
	{
		List<SolarSchoolGalleryData> galleryDataList = ActivityData.GetGalleryDataList(SolarSchoolGalleryType.Ending);
		ScrollView.RefreshByData(galleryDataList, keepContentPosition: true);
		int num = 0;
		foreach (SolarSchoolGalleryData item in galleryDataList)
		{
			if (item.IsUnlock)
			{
				num++;
			}
		}
		UUIText text = GetText(3);
		LguiUtil.Instance.TrySetLocalTextNew(text, "SolarSchoolRewardCounting", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, galleryDataList.Count }));
	}
}
