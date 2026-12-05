using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionMainAttributeComponent : UiPanelBase
{
	private enum ELevelAttribute
	{
		Layout,
		Item
	}

	protected GenericLayout<VisionIdentifyAttributeItem, AttrListScrollData>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<VisionIdentifyAttributeItem, AttrListScrollData>((UUILayoutBase)(object)GetVerticalLayout(0), InitItem);
		SetActive(visibility: true);
		GetItem(1).SetUIActive(false);
	}

	private VisionIdentifyAttributeItem InitItem()
	{
		return new VisionIdentifyAttributeItem();
	}

	public void Update(AttrListScrollData[] data)
	{
		Layout.RefreshByData(data);
	}
}
