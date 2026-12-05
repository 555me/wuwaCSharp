using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleLevelAttrDetailView : UiViewBase
{
	private class EAttributeView
	{
		public const int ItemCaption = 0;

		public const int AttributeContent = 1;

		public const int ItemAttribute = 2;
	}

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<MotorcycleLevelAttrListScrollItem, IMotorLevelAttrData>? AttrScrollList;

	public MotorcycleLevelAttrDetailView(UiViewInfo viewInfo)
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
		string stringConfig = ConfigCommonParamById.GetStringConfig("MotorAttributeIcon");
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnBackButtonClick);
		CaptionItem.SetTitleLocalText("PrefabTextItem_1302715335_Text");
		if (!string.IsNullOrEmpty(stringConfig))
		{
			CaptionItem.SetTitleIcon(stringConfig);
		}
		AttrScrollList = new GenericScrollViewNew<MotorcycleLevelAttrListScrollItem, IMotorLevelAttrData>(GetScrollViewWithScrollbar(1), InitAttrItem);
		List<IMotorLevelAttrData> list = OpenParam as List<IMotorLevelAttrData>;
		AttrScrollList.RefreshByData(list ?? new List<IMotorLevelAttrData>());
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem?.Destroy();
	}

	private MotorcycleLevelAttrListScrollItem InitAttrItem()
	{
		return new MotorcycleLevelAttrListScrollItem();
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}
}
