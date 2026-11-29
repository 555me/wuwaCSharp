using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeSkillItem : GridProxyAbstract<MatchThreeSkill>
{
	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MatchThreeSkill data, bool isSelected, int gridIndex)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), data.Name);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), data.Desc);
		RefreshIcon(data);
		RefreshEnergy(data);
	}

	private void RefreshEnergy(MatchThreeSkill data)
	{
		UUIText text = GetText(3);
		if (text != null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(text, "MatchThreeRoleRecharge", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Energy));
		}
	}

	private void RefreshIcon(MatchThreeSkill data)
	{
		UUISprite sprite = GetSprite(2);
		if (sprite != null)
		{
			if (string.IsNullOrEmpty(data.Icon))
			{
				((UUIItem)sprite).SetUIActive(false);
				return;
			}
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(data.Icon, sprite, setSize: false);
		}
	}
}
