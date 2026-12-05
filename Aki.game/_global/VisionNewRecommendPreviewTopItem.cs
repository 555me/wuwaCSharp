using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionNewRecommendPreviewTopItem : UiPanelBase
{
	private enum ETopComponent
	{
		CostText,
		SuitHorizonScroller,
		SuitItem
	}

	private GenericLayout<VisionAssembleSuitItem, VisionAssembleSuitItemData>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<VisionAssembleSuitItem, VisionAssembleSuitItemData>((UUILayoutBase)(object)GetHorizontalLayout(1), InitItem);
	}

	private VisionAssembleSuitItem InitItem()
	{
		return new VisionAssembleSuitItem();
	}

	public void Refresh(VisionNewRecommendPreviewTopData data)
	{
		int maxCost = PhantomBattleModel.Instance.GetMaxCost();
		GetText(0).SetText($"{data.Cost}/{maxCost}", true);
		Layout?.RefreshByData(data.SuitList);
	}
}
