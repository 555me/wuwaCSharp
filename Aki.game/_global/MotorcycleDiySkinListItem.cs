using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MotorcycleDiySkinListItem : GridProxyAbstract<MotorcycleDiySkinListItemData>
{
	private class EMotorDiySkinListItemComponent
	{
		public const int TexIcon = 0;

		public const int TxtName = 1;

		public const int TxtNum = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(MotorcycleDiySkinListItemData data, bool isSelected, int gridIndex)
	{
		if (MotorcycleDiyDefine.OutlookToSkinCustomizeNameMap.TryGetValue(data.OutlookType, out string value))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), value);
		}
		if (MotorcycleDiyDefine.OutlookToSkinCustomizeIconMap.TryGetValue(data.OutlookType, out string value2))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value2);
			SetTextureByPath(resourcePath, GetTexture(0));
		}
		if (data.CanCustomizeNum > 0)
		{
			GetText(2).SetText(data.CanCustomizeNum.ToString(), true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "MotorSkin_Tips04");
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha((data.CanCustomizeNum > 0) ? 1f : 0.5f);
		}
	}
}
