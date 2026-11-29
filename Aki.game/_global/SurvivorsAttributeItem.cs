using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsAttributeItem : GridProxyAbstract<ISurvivorsAttributeUiData>
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite))
		};
	}

	public override void Refresh(ISurvivorsAttributeUiData data, bool isSelected, int gridIndex)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable propertyConfig = SurvivorsRogueConfig.Instance.GetPropertyConfig(data.AttrId);
		SurvivorsProperty value = propertyConfig.Value;
		SetTextByTextId(value.Name);
		value = propertyConfig.Value;
		SetIcon(value.Icon);
		double value2 = data.Value;
		value = propertyConfig.Value;
		SetValue(value2, value.IsPercent, data.IsAddition == true);
		SetRecommend(data.IsRecommend);
		SetBgVisible(gridIndex % 2 == 0);
	}

	public void SetIcon(string icon)
	{
		SetTextureByPath(icon, GetTexture(2));
	}

	public void SetRecommend(bool isRecommend)
	{
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isRecommend);
		}
	}

	public void SetValue(double value, bool isPercent = false, bool isAddition = false)
	{
		if (isPercent)
		{
			value *= 100.0;
		}
		string text = ((Math.Abs(value - Math.Round(value)) < 1E-09) ? Math.Round(value).ToString() : value.ToString("F2"));
		if (isPercent)
		{
			text += "%";
		}
		if (isAddition)
		{
			text = "+" + text;
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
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
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(visible);
		}
	}
}
