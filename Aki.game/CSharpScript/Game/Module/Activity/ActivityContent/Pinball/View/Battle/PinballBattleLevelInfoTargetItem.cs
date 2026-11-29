using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;

public class PinballBattleLevelInfoTargetItem : GridProxyAbstract<PinballBattleLevelInfoTargetData>
{
	private enum ETargetItemComponent
	{
		PnlPointNormal,
		SprNormalTargetFinish,
		PnlPointSpecial,
		SprSpecialTargetFinish,
		TextTargetDesc
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(PinballBattleLevelInfoTargetData data, bool isSelected, int gridIndex)
	{
		if (data.IsSpecial)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(data.IsFinish);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(0);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
			UUIItem? item4 = GetItem(2);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUISprite? sprite2 = GetSprite(1);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(data.IsFinish);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), data.Desc, new _003C_003Ez__ReadOnlySingleElementList<object>(data.Value));
	}
}
