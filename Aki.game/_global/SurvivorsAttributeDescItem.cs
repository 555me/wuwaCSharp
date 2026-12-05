using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class SurvivorsAttributeDescItem : GridProxyAbstract<ISurvivorsAttributeUiData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem))
		};
	}

	public override void Refresh(ISurvivorsAttributeUiData data, bool isSelected, int gridIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsProperty value = SurvivorsRogueConfig.Instance.GetPropertyConfig(data.AttrId).Value;
		SetTextByTextId(value.Name);
		SetIcon(value.Icon);
		SetValue(data.Value, value.IsPercent);
		SetBgVisible(gridIndex % 2 == 0);
	}

	public void SetIcon(string icon)
	{
		SetTextureByPath(icon, GetTexture(4));
	}

	public void SetValue(double value, bool isPercent = false)
	{
		UUIText text = GetText(1);
		if (text != null)
		{
			if (isPercent)
			{
				text.SetText(Math.Round(value * 100.0, 2) + "%", true);
			}
			else
			{
				text.SetText(Math.Round(value, 6).ToString() ?? "", true);
			}
		}
	}

	public void SetTextByTextId(string textId)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(textId);
		}
	}

	public void SetBgVisible(bool visible)
	{
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(visible);
		}
	}
}
