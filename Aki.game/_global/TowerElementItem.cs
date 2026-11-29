using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerElementItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		ElementColorBg,
		ElementText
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
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
	}

	public override void Refresh(int elementId, bool isSelected, int gridIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable elementInfo = ElementInfoConfig.Instance.GetElementInfo(elementId);
		ElementInfo value = elementInfo.Value;
		SetTextureByPath(value.Icon, GetTexture(1));
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			value = elementInfo.Value;
			item.SetColor(FColor.FromHex(value.ElementColor));
		}
	}
}
