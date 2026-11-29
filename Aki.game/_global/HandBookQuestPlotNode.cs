using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HandBookQuestPlotNode : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public void RefreshByNodeText(string nodeTitle)
	{
		string text = PublicUtil.Instance.GetConfigTextByKey(nodeTitle).Replace("{q_count}", "0").Replace("{q_countMax}", "-");
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
	}
}
