using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopAttrItem : GridProxyAbstract<ITrapDefenseBuildingDevelopAttrInfo>
{
	private class EAttr
	{
		public const int Icon = 0;

		public const int Title = 1;

		public const int Value = 2;
	}

	protected ITrapDefenseBuildingDevelopAttrInfo Data;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITrapDefenseBuildingDevelopAttrInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		SetTextureByPath(data.Icon, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		if (data.MultiTxt == true)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Value);
			return;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.Value.ToString(), true);
		}
	}
}
