using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleTechTreeLevelDetailView : UiViewBase
{
	private class EMotorTechTreeLevelComponent
	{
		public const int ItemCaption = 0;

		public const int LevelContent = 1;

		public const int ItemLevel = 2;
	}

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<MotorcycleTechTreeListLevelItem, IMotorTechLevelPoint>? LevelScrollList;

	public MotorcycleTechTreeLevelDetailView(UiViewInfo viewInfo)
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
		CaptionItem.SetTitleLocalText("MotorBike_TechTree_TechLevelDetail");
		CaptionItem.SetHelpBtnActive(state: false);
		LevelScrollList = new GenericScrollViewNew<MotorcycleTechTreeListLevelItem, IMotorTechLevelPoint>(GetScrollViewWithScrollbar(1), InitItem);
		List<IMotorTechLevelPoint> list = OpenParam as List<IMotorTechLevelPoint>;
		LevelScrollList.RefreshByData(list ?? new List<IMotorTechLevelPoint>());
	}

	protected override void OnBeforeDestroy()
	{
		CaptionItem?.Destroy();
	}

	private MotorcycleTechTreeListLevelItem InitItem()
	{
		return new MotorcycleTechTreeListLevelItem();
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}
}
