using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePhantomSkillItem : GridProxyAbstract<ITowerDefensePhantomSkillItemData>
{
	private class EComponent
	{
		public const int SkillText = 0;

		public const int LevelText = 1;

		public const int DescriptionText = 2;
	}

	public override void Refresh(ITowerDefensePhantomSkillItemData data, bool isSelected, int gridIndex)
	{
		UUIText text = GetText(0);
		if (StringUtils.IsEmpty(data.SkillTextId))
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
		else
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.SkillTextId);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_InstanceDungeonRecommendLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Level));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.DescriptionTextId, data.DescriptionArgs);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}
}
