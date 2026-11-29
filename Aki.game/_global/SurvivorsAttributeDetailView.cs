using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsAttributeDetailView : UiViewBase
{
	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<SurvivorsRoleAttributeItem, ISurvivorsAttributeUiData>? AttrScrollList;

	public SurvivorsAttributeDetailView(UiViewInfo viewInfo)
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
		List<ISurvivorsAttributeUiData> data = OpenParam as List<ISurvivorsAttributeUiData>;
		AttrScrollList = new GenericScrollViewNew<SurvivorsRoleAttributeItem, ISurvivorsAttributeUiData>(GetScrollViewWithScrollbar(1), InitAttrItem);
		AttrScrollList.RefreshByData(data);
		EventSystem.Instance.Emit(EEventName.AttributeComponentEvent, p1: true);
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem.Destroy();
		if (AttrScrollList != null)
		{
			AttrScrollList = null;
		}
	}

	private SurvivorsRoleAttributeItem InitAttrItem()
	{
		return new SurvivorsRoleAttributeItem();
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}
}
