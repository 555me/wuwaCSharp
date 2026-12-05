using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskInstanceDetailAttributeGridItem : GridProxyAbstract<IMowingRiskInstanceDetailAttributeItemData>
{
	private static class EItemComponent
	{
		public const int IconTexture = 0;

		public const int AttributeText = 1;
	}

	public override void Refresh(IMowingRiskInstanceDetailAttributeItemData data, bool isSelected, int gridIndex)
	{
		UUITexture texture = GetTexture(0);
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			SetTextureByPath(data.IconPath, texture);
		}
		else if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIText text = GetText(1);
		if (!string.IsNullOrEmpty(data.AttributeTextId))
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(text, data.AttributeTextId);
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}
}
