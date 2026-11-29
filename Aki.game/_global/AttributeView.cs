using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AttributeView : UiViewBase
{
	private enum EAttributeView
	{
		AttributeContent
	}

	private GenericScrollView<CommonAttributeItem>? AttrScrollList;

	public AttributeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIScrollViewWithScrollbarComponent)) };
	}

	protected override void OnStart()
	{
		CommonAttributeData[] data = OpenParam as CommonAttributeData[];
		AttrScrollList = new GenericScrollView<CommonAttributeItem>(GetScrollViewWithScrollbar(0), InitAttrItem);
		AttrScrollList.RefreshByData(data);
	}

	private ILayoutItem<CommonAttributeItem> InitAttrItem(object data, UUIItem item, int index)
	{
		CommonAttributeItem commonAttributeItem = new CommonAttributeItem(item);
		commonAttributeItem.ShowTemp((CommonAttributeData)data);
		return new LayoutItem<CommonAttributeItem>
		{
			Key = index,
			Value = commonAttributeItem
		};
	}

	protected override void OnBeforeDestroy()
	{
		if (AttrScrollList != null)
		{
			AttrScrollList.ClearChildren();
			AttrScrollList = null;
		}
	}
}
