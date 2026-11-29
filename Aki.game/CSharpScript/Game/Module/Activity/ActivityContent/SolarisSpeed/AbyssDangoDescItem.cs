using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

internal class AbyssDangoDescItem : GridProxyAbstract<IAbyssDescData>
{
	private enum EDescItem
	{
		Bg,
		Name,
		NumText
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

	public override void Refresh(IAbyssDescData data, bool isSelected, int gridIndex)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(GridIndex % 2 == 0);
		}
		Nullable abyssSettleById = DangoAbyssConfig.Instance.GetAbyssSettleById(data.Id);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		AbyssSettle value = abyssSettleById.Value;
		instance.SetLocalTextNew(text, value.BaseTitle);
		value = abyssSettleById.Value;
		if (value.IsTotalRatio)
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(data.Count + "%", true);
			}
		}
		else
		{
			UUIText? text3 = GetText(2);
			if (text3 != null)
			{
				text3.SetText(data.Count.ToString(), true);
			}
		}
	}
}
