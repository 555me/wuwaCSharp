using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MemoryContentItemB : GridProxyAbstract<IMemoryItemData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUITexture))
		};
	}

	public override void Refresh(IMemoryItemData data, bool isSelected, int gridIndex)
	{
		UUITexture texture = GetTexture(2);
		bool flag = !data.IsDelegate && data.HasData;
		((UUIItem)texture).SetUIActive(flag);
		if (flag)
		{
			SetTextureByPath(data.IconPath ?? "", texture);
		}
		GetItem(3).SetUIActive(!data.IsDelegate && !data.HasData);
		UUITexture texture2 = GetTexture(5);
		bool num = data.IsDelegate && data.HasData;
		((UUIItem)texture2).SetUIActive(data.IsDelegate);
		if (num)
		{
			SetTextureByPath(data.IconPath ?? "", texture2);
		}
		GetText(1).ShowTextNew(data.Title);
		UUIText? text = GetText(0);
		((UUIItem)text).SetUIActive(true);
		text.ShowTextNew(data.Content ?? "");
		UUIText? text2 = GetText(4);
		((UUIItem)text2).SetUIActive(true);
		text2.SetText(data.SubContent ?? "", true);
	}
}
