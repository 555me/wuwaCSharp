using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsRoleAttributeItem : GridProxyAbstract<ISurvivorsAttributeUiData>
{
	public override void Refresh(ISurvivorsAttributeUiData data, bool isSelected, int gridIndex)
	{
		Update(data);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void Update(ISurvivorsAttributeUiData data)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(1)).useChangeColor = GridIndex % 2 == 1;
		SurvivorsProperty value = SurvivorsRogueConfig.Instance.GetPropertyConfig(data.AttrId).Value;
		SetTextureByPath(value.Icon, GetTexture(2));
		GetText(3).ShowTextNew(value.Name);
		SetValue(data.Value, value.IsPercent);
	}

	public void SetValue(double value, bool isPercent = false)
	{
		UUIText text = GetText(4);
		if (isPercent)
		{
			text.SetText(Math.Round(value * 100.0, 2) + "%", true);
		}
		else
		{
			text.SetText(value.ToString(), true);
		}
	}
}
