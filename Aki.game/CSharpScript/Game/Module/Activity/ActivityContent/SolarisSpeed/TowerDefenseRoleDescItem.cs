using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

internal class TowerDefenseRoleDescItem : GridProxyAbstract<ITowerDefenseRoleDescData>
{
	private class EDescItem
	{
		public const int Bg = 0;

		public const int Name = 1;

		public const int NumText = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITowerDefenseRoleDescData data, bool isSelected, int gridIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(GridIndex % 2 == 0);
		}
		TowerDefenseSettle value = InstanceDungeonConfig.Instance.GetTowerDefenseSettleById(data.Title).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.BaseTitle);
		if (value.IsTotalRatio)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText(data.Count + "%", true);
			}
		}
		else
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(data.Count.ToString(), true);
			}
		}
	}
}
