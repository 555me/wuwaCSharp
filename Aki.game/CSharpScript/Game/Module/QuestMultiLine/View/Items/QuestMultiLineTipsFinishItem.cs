using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineTipsFinishItem : UiPanelBase
{
	private QuestMultiLineComponentData? ComponentData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void RefreshHead(QuestMultiLineComponentData componentData)
	{
		ComponentData = componentData;
		SetTextureByPath(QuestMultiLineUtils.GetComponentIconTexture(ComponentData), GetTexture(0));
	}
}
