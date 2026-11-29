using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PayShop.MotorSkinTab;

public class RewardItemGrid : GridProxyAbstract<IRewardItemGridData>
{
	private enum ERewardItemComponents
	{
		BtnReward01,
		TexIcon,
		TxtNum
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(IRewardItemGridData data, bool isSelected, int gridIndex)
	{
		SetTextureByPath(data.IconPath, GetTexture(1));
		string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("MotorShop_Xicon", "x");
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{multiTextByKey}{data.Count}", true);
		}
	}
}
