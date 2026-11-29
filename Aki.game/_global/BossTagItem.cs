using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class BossTagItem : GridProxyAbstract<int>
{
	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		RefreshByData(data);
	}

	public void RefreshByData(int data)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable tagConfigByTagId = WheelTowerConfig.Instance.GetTagConfigByTagId(data);
		if (tagConfigByTagId.HasValue)
		{
			UUIText? text = GetText(1);
			NewTowerTag value = tagConfigByTagId.Value;
			text.ShowTextNew(value.Name);
			UUISprite? sprite = GetSprite(0);
			value = tagConfigByTagId.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value.Color));
			value = tagConfigByTagId.Value;
			SetSpriteByPath(value.Path, GetSprite(2), setSize: false);
		}
	}
}
