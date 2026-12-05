using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class CostDistributionItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data.ToString(), true);
		}
	}
}
