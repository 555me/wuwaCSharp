using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteSuccessView : UiViewBase
{
	private class EComponents
	{
		public const int ButtonMask = 0;

		public const int ButtonBack = 1;

		public const int ScrollView = 2;

		public const int GridItem = 3;
	}

	private GenericScrollViewNew<DockyardItemListItem, DockyardItemBlockOriginalData>? GenericScrollView;

	public FishingQteSuccessView(UiViewInfo info)
		: base(info)
	{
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
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonClicked));
		num++;
		span2[num] = (1, new Action(OnButtonClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GenericScrollView = new GenericScrollViewNew<DockyardItemListItem, DockyardItemBlockOriginalData>(GetScrollViewWithScrollbar(2), InitGridItem);
	}

	protected override void OnBeforeShow()
	{
		List<DockyardItemBlockOriginalData> data = OpenParam as List<DockyardItemBlockOriginalData>;
		GenericScrollView.RefreshByData(data, null, playGridAnim: true);
	}

	private DockyardItemListItem InitGridItem()
	{
		return new DockyardItemListItem
		{
			NeedInteract = false
		};
	}

	private void OnButtonClicked()
	{
		FishingController.Instance.OpenDockyardWareHouseView();
		CloseMe();
	}
}
