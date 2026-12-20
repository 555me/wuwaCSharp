using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaRewardItemGrid : GridProxyAbstract<IMechaRewardItemGridData>
{
	private enum EMechaRewardItemComponents
	{
		TexIcon,
		TxtNum
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(IMechaRewardItemGridData data, bool isSelected, int gridIndex)
	{
		SetTextureByPath(data.IconPath, GetTexture(0));
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("MotorShop_Xicon", "x");
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{multiTextByKey}{data.Count}", true);
		}
	}
}
