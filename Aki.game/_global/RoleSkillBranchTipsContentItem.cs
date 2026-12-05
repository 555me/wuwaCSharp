using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleSkillBranchTipsContentItem : GridProxyAbstract<IRoleSkillBranchTipsContentItemData>
{
	private enum EComponent
	{
		ArrowSprite,
		TagBgSprite,
		TagIconSprite,
		TitleTxt,
		DescTxt
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IRoleSkillBranchTipsContentItemData data, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(0)).SetUIActive(data.IsHighlight);
		((UUIItem)GetSprite(1)).SetUIActive(data.IsHighlight);
		SetSpriteByPath(data.IconPath, GetSprite(2), setSize: false);
		GetText(3).ShowTextNew(data.TitleKey);
		GetText(4).ShowTextNew(data.DescKey);
	}
}
