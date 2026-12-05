using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRecallCaptionPanel : UiPanelBase
{
	private class EActivityRecallCaptionPanelComponents
	{
		public const int TitleIcon = 0;

		public const int TitleTxt = 1;

		public const int HelpInfoBtn = 2;

		public const int BackBtn = 3;

		public const int CostPanel = 4;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnBackBtnClick)) };
	}

	private void OnBackBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.ActivityRegressMainView);
	}

	public void RefreshData(RegressBase config)
	{
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, config.Title ?? "");
	}
}
