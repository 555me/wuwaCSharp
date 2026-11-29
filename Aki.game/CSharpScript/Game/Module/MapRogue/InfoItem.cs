using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class InfoItem : GridProxyAbstract<IItemInfoData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(IItemInfoData data, bool isSelected, int gridIndex)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		UUIText text2 = GetText(1);
		bool valueChangeColor = data.ValueChangeColor;
		Nullable val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(valueChangeColor, ref val);
		LguiUtil.Instance.SetLocalTextNew(text, data.TitleId);
		text2.SetText(data.Value, true);
	}
}
