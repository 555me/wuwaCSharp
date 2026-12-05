using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsWeaponUnlockView : UiViewBase
{
	private GenericScrollViewNew<CardScrollItem, int>? ScrollView;

	public SurvivorsWeaponUnlockView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIScrollViewWithScrollbarComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickClose)) };
	}

	protected override void OnStart()
	{
		if (SurvivorsRogueModel.Instance.ActivityData == null)
		{
			CloseMe();
			return;
		}
		int[] array = OpenParam as int[];
		ScrollView = new GenericScrollViewNew<CardScrollItem, int>(GetScrollViewWithScrollbar(5), () => new CardScrollItem(), null, isRefreshAsync: true);
		if (array != null)
		{
			ScrollView.RefreshByData(array);
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}
}
