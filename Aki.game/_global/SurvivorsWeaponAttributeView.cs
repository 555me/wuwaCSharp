using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsWeaponAttributeView : UiViewBase
{
	private PopupCaptionItem? CaptionItem;

	private GenericLayout<SurvivorsWeaponAttributeItem, ISurvivorsWeaponAttributeData>? WeaponAttributeItemLayout;

	public SurvivorsWeaponAttributeView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		if (OpenParam is SurvivorsWeaponGainData survivorsWeaponGainData)
		{
			CaptionItem = new PopupCaptionItem(GetItem(0));
			CaptionItem.SetCloseCallBack(() =>
			{
				CloseMe();
			});
			CaptionItem.SetHelpBtnActive(state: false);
			WeaponAttributeItemLayout = new GenericLayout<SurvivorsWeaponAttributeItem, ISurvivorsWeaponAttributeData>((UUILayoutBase)(object)GetVerticalLayout(2), CreateAttributeItem);
			WeaponAttributeItemLayout.RefreshByData(survivorsWeaponGainData.GetWeaponSpecialAttributeList());
		}
	}

	private SurvivorsWeaponAttributeItem CreateAttributeItem()
	{
		return new SurvivorsWeaponAttributeItem();
	}
}
