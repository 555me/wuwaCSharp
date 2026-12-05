using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Vision.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionAttributeItemTwo : UiPanelBase
{
	private enum EComponent
	{
		Scroller
	}

	private GenericScrollView<AttributeItem>? Layout;

	public CustomPromise<bool> LoadingPromise;

	public VisionAttributeItemTwo(UUIItem root)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		LoadingPromise = new CustomPromise<bool>();
		CreateThenShowByResourceIdAsync("UiItem_VisionIAttriItemB", root);
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericScrollView<AttributeItem>(GetScrollViewWithScrollbar(0), InitItem);
	}

	private ILayoutItem<AttributeItem> InitItem(object data, UUIItem uiItem, int index)
	{
		AttributeItem attributeItem = new AttributeItem(uiItem);
		attributeItem.Update((VisionAttributeVariantTwoData)data);
		return new LayoutItem<AttributeItem>
		{
			Key = index,
			Value = attributeItem
		};
	}

	public void Update(List<VisionAttributeVariantTwoData> data)
	{
		Layout.RefreshByData(data);
	}

	protected override void OnBeforeDestroy()
	{
		Layout.ClearChildren();
	}
}
