using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.PopupItemDetail;

internal class InfoItem : GridProxyAbstract<IInfoItemData>
{
	private enum EInfoItemComp
	{
		TextDesc,
		SpriteArrow
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IInfoItemData data, bool isSelected, int gridIndex)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		GetText(0).SetText("(" + data.Level + ") " + data.Description, true);
		if (data.Level > data.BuildLevel)
		{
			((UUIItem)GetText(0)).SetColor(FColor.FromHex("#909090"));
		}
		else
		{
			((UUIItem)GetText(0)).SetColor(FColor.FromHex("#ffffff"));
		}
		((UUIItem)GetSprite(1)).SetUIActive(data.IsArrowLevel);
	}
}
