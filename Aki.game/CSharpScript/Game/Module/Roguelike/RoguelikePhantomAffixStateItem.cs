using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikePhantomAffixStateItem : GridProxyAbstract<IRoguelikePhantomAffixStateItemData>
{
	private class EComponents
	{
		public const int SprConfirm = 0;

		public const int SprDis = 1;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IRoguelikePhantomAffixStateItemData data, bool isSelected, int gridIndex)
	{
		SetUnlockState(data.IsUnlock);
	}

	private void SetUnlockState(bool isUnlock)
	{
		GetItem(0).SetUIActive(isUnlock);
		GetItem(1).SetUIActive(!isUnlock);
	}
}
