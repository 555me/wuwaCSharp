using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineDialogueItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite))
		};
	}

	public void RefreshDialogue(QuestMultiLineComponentData componentData)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), componentData.OnGoingDesc);
	}

	public void SetDialogueActive(bool active)
	{
		SetUiActive(active);
	}
}
