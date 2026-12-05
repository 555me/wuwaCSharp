using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FetterIconItem : GridProxyAbstract<IVisionNewRecommendFetterItemData>
{
	private enum EFetterIcon
	{
		Icon,
		Num,
		Add
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	public override void Refresh(IVisionNewRecommendFetterItemData data, bool isSelected, int gridIndex)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(data.GroupId);
		TrySetTextureByPath(fetterGroupById.FetterElementPath, GetTexture(0));
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{data.Count}", true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(data.Count > 0);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(gridIndex != 0);
		}
	}
}
