using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrastructureMissionItem : GridProxyAbstract<InfrastructureMissionItemData>
{
	private class EChildType
	{
		public const int SpriteCompleteIcon = 0;

		public const int SpriteDone = 1;

		public const int TextName = 2;

		public const int TextNum = 3;

		public const int SpriteLine = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(InfrastructureMissionItemData data, bool isSelected, int gridIndex)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(2)).SetUIActive(true);
		GetText(2).ShowTextNew(data.DesText);
		((UUIItem)GetSprite(1)).SetUIActive(data.CurrentCount >= data.MaxCount);
		GetText(3).SetText($"{data.CurrentCount}/{data.MaxCount}", true);
		if (data.CurrentCount >= data.MaxCount)
		{
			((UUIItem)GetText(3)).SetColor(FColor.FromHex("#d5ec20"));
			((UUIItem)GetText(2)).SetColor(FColor.FromHex("#d5ec20"));
		}
		else
		{
			((UUIItem)GetText(3)).SetColor(FColor.FromHex("#ffffff"));
			((UUIItem)GetText(2)).SetColor(FColor.FromHex("#ffffff"));
		}
	}
}
