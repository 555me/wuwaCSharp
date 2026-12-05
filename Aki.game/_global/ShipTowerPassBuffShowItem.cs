using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ShipTowerPassBuffShowItem : GridProxyAbstract<TItem>
{
	private static class EChildType
	{
		public const int TextureIcon = 0;

		public const int TxtName = 1;

		public const int TxtDesc = 2;
	}

	private TItem ItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(TItem data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(TItem data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		Nullable config = ItemConfig.Instance.GetConfig(ItemData.ItemData.ItemId);
		if (!config.HasValue)
		{
			return;
		}
		ItemInfo value = config.Value;
		Nullable qualityConfig = ItemConfig.Instance.GetQualityConfig(value.QualityId);
		if (qualityConfig.HasValue)
		{
			QualityInfo value2 = qualityConfig.Value;
			UUIText text = GetText(1);
			if (text != null)
			{
				text.ShowTextNew(value.Name);
				((UUIItem)text).SetColor(FColor.FromHex(value2.DropColor ?? ""));
			}
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.ShowTextNew(value.AttributesDescription);
			}
			SetTextureByPath(value.Icon ?? "", GetTexture(0));
		}
	}
}
