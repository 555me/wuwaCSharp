using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ScratchTicketProgressItem : GridProxyAbstract<ScratchTicketRoundData>
{
	private class EComponent
	{
		public const int SelectFrame = 0;

		public const int PackageSprite = 1;

		public const int LockItem = 2;

		public const int FinishItem = 3;

		public const int YellowRoundIcon = 4;

		public const int BlackRoundIcon = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ScratchTicketRoundData data, bool isSelected, int gridIndex)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		EScratchTicketRoundState roundState = data.GetRoundState();
		GetItem(0).SetUIActive(roundState == EScratchTicketRoundState.InProgress);
		UUISprite sprite = GetSprite(1);
		bool flag = roundState != EScratchTicketRoundState.InProgress;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
		GetItem(2).SetUIActive(roundState == EScratchTicketRoundState.Lock);
		GetItem(3).SetUIActive(roundState == EScratchTicketRoundState.Finish);
		UUISprite sprite2 = GetSprite(4);
		UUISprite sprite3 = GetSprite(5);
		((UUIItem)sprite2).SetUIActive(roundState == EScratchTicketRoundState.InProgress);
		ScratchCardRoundRe value = data.Config.Value;
		SetSpriteByPath(value.YellowRoundIcon, sprite2, setSize: false);
		((UUIItem)sprite3).SetUIActive(roundState != EScratchTicketRoundState.InProgress);
		value = data.Config.Value;
		SetSpriteByPath(value.BlackRoundIcon, sprite3, setSize: false);
	}
}
