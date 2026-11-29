using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Calabash.New.VisionRefine;

public class VisionRefineMainAttributeItem : GridProxyAbstract<VisionRefineAttributeItemData>
{
	private enum EComp
	{
		Name,
		Num,
		Icon
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	public override void Refresh(VisionRefineAttributeItemData data, bool isSelected, int gridIndex)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(data.NameTextId);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(data.NumberText ?? "", true);
		}
		SetTextureByPath(data.IconPath ?? "", GetTexture(2));
	}
}
