using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStoryAttrItem : GridProxyAbstract<IHonamiStoryAttrData>
{
	private enum EDefine
	{
		TexIcon,
		TxtName,
		TxtOldValue,
		PnlNew,
		TxtNewValue,
		SprLine
	}

	private Nullable OriginColor;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(4, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	public override void Refresh(IHonamiStoryAttrData data, bool isSelected, int gridIndex)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Name);
		SetTextureByPath(data.IconPath, GetTexture(0));
		bool flag = data.NewValue != data.OldValue;
		string text = data.OldValue.ToString();
		string text2 = data.NewValue.ToString();
		if (data.IsPercent)
		{
			int value = ((data.OldValue != 0) ? 1 : 0);
			text = ((double)data.OldValue / 100.0).ToString($"F{value}") + "%";
			value = ((data.NewValue != 0) ? 1 : 0);
			text2 = ((double)data.NewValue / 100.0).ToString($"F{value}") + "%";
		}
		GetText(2).SetText(text, true);
		UUIText text3 = GetText(4);
		text3.SetText(text2, true);
		if (!OriginColor.HasValue)
		{
			OriginColor = ((UUIItem)text3).Color;
		}
		if (flag)
		{
			((UUIItem)text3).SetColor(((data.NewValue < data.OldValue) ? new Nullable(((UUIItem)text3).changeColor) : OriginColor) ?? FColor.FromHex("#ffffff"));
		}
		else
		{
			((UUIItem)text3).SetColor(FColor.FromHex("#ffffff"));
		}
	}
}
