using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerRoleEnhanceSkillItem : GridProxyAbstract<WheelTowerRoleEnhanceSkillData>
{
	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void Refresh(WheelTowerRoleEnhanceSkillData data, bool isSelected, int gridIndex)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), data.SkillName);
		SetSpriteByPath(data.SkillIcon, GetSprite(6), setSize: false);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(data.SkillDesc, true);
		}
	}
}
