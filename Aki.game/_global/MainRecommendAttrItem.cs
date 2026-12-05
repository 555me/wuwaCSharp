using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class MainRecommendAttrItem : GridProxyAbstract<IMainRecommendAttrItemData>
{
	private GenericLayout<AttrContent, RecommendItemData>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(1);
		Func<AttrContent> gridProxyCreateFunction = InitItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Layout = new GenericLayout<AttrContent, RecommendItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private AttrContent InitItem()
	{
		return new AttrContent();
	}

	public override void Refresh(IMainRecommendAttrItemData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), data.CostLabel);
		Layout?.RefreshByData(data.Items);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.Items.Count == 0);
		}
	}
}
