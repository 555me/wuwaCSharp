using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class VisionEquipmentRecommendFetterGroupView : UiPanelBase
{
	private enum EComp
	{
		ElementLayout
	}

	private GenericLayout<FetterGroupIcon, int>? ElementLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUILayoutBase)) };
	}

	protected override void OnStart()
	{
		ElementLayout = new GenericLayout<FetterGroupIcon, int>(GetLayoutBase(0), InitElementItem);
	}

	private FetterGroupIcon InitElementItem()
	{
		return new FetterGroupIcon();
	}

	public void Refresh(List<int> data)
	{
		ElementLayout?.RefreshByData(data);
	}
}
