using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffSelectClueItem : GridProxyAbstract<int>
{
	private static class ESelectClueItem
	{
		public const int TexIcon = 0;
	}

	protected int? CurId;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (CurId == data)
		{
			return;
		}
		CurId = data;
		((UUIItem)GetTexture(0)).SetUIActive(CurId > 0);
		if (!(CurId <= 0))
		{
			Nullable clueConfigById = SheriffConfig.Instance.GetClueConfigById(data);
			if (clueConfigById.HasValue)
			{
				SheriffClue value = clueConfigById.Value;
				SetTextureByPath(value.Icon, GetTexture(0));
			}
		}
	}
}
