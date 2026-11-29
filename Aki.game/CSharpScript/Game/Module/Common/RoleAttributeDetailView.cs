using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common;

public class RoleAttributeDetailView : UiViewBase
{
	private class EAttributeView
	{
		public const int ItemCaption = 0;

		public const int AttributeContent = 1;

		public const int ItemAttribute = 2;
	}

	private PopupCaptionItem? CaptionItem;

	private GenericScrollView<RoleAttrListScrollItem>? AttrScrollList;

	public RoleAttributeDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnBackButtonClick);
		CaptionItem.SetTitleLocalText("PrefabTextItem_1302715335_Text");
		List<AttrListScrollData> data = OpenParam as List<AttrListScrollData>;
		AttrScrollList = new GenericScrollView<RoleAttrListScrollItem>(GetScrollViewWithScrollbar(1), InitAttrItem);
		AttrScrollList.RefreshByData(data);
		EventSystem.Instance.Emit(EEventName.AttributeComponentEvent, p1: true);
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem.Destroy();
		if (AttrScrollList != null)
		{
			AttrScrollList.ClearChildren();
			AttrScrollList = null;
		}
	}

	private ILayoutItem<RoleAttrListScrollItem>? InitAttrItem(object data, UUIItem item, int index)
	{
		AttrListScrollData attrListScrollData = (AttrListScrollData)data;
		RoleAttrListScrollItem roleAttrListScrollItem = new RoleAttrListScrollItem(item, attrListScrollData.AttributeType);
		roleAttrListScrollItem.ShowTemp(attrListScrollData, index);
		return new LayoutItem<RoleAttrListScrollItem>
		{
			Key = index,
			Value = roleAttrListScrollItem
		};
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}
}
