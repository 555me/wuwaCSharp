using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.KuroSimpleCombat.PB;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PinballBattleBuffItem : GridProxyAbstract<IBuffView>
{
	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IBuffView buffView, bool isSelected, int gridIndex)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(buffView.BuffType != EPinballBuffType.Special && buffView.BuffCount > 1);
		}
		if (buffView.BuffType == EPinballBuffType.Special)
		{
			PinballBuffConfig value = PinballConfig.Instance.GetPinballBuffConfigById(buffView.BuffId).Value;
			TrySetSpriteByPath(value.BuffIcon, GetSprite(0), setSize: false);
			return;
		}
		PinballBattleSubModel obj = KuroSimpleCombatController.Instance.CurSubModel as PinballBattleSubModel;
		string path = null;
		Nullable val = obj?.WorldConfigCache;
		if (val.HasValue)
		{
			PinballWorldConfig value2 = val.Value;
			for (int i = 0; i < value2.CommonBuffIconMapLength; i++)
			{
				Nullable val2 = value2.CommonBuffIconMap(i);
				if (val2.HasValue)
				{
					DicIntString value3 = val2.Value;
					if (value3.Key == (int)buffView.BuffType)
					{
						value3 = val2.Value;
						path = value3.Value;
						break;
					}
				}
			}
		}
		TrySetSpriteByPath(path, GetSprite(0), setSize: false);
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(buffView.BuffCount.ToString(), true);
		}
	}
}
