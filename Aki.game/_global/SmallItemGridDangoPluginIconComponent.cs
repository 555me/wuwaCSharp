using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

public class SmallItemGridDangoPluginIconComponent : SmallItemGridComponent
{
	private enum EChildType
	{
		TextureQuality,
		TextureMain
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.UnderText;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemChipIcon";
	}

	public void RefreshByInfo(IDangoPluginIconInfo dangoPluginIconInfo)
	{
		OnRefresh(dangoPluginIconInfo);
	}

	protected override void OnRefresh(object? tempData)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		int pluginItemId = ((IDangoPluginIconInfo)tempData).PluginItemId;
		Nullable dangoItemById = DangoAbyssConfig.Instance.GetDangoItemById(pluginItemId);
		string pluginItemQualityIcon = DangoAbyssModel.Instance.GetPluginItemQualityIcon(pluginItemId);
		if (!dangoItemById.HasValue || pluginItemQualityIcon == "")
		{
			SetActive(visibility: false);
			return;
		}
		AbyssItem value = dangoItemById.Value;
		int slotType = value.SlotType;
		UUITexture texture = GetTexture(1);
		if (DangoAbyssDefine.iconSizeBySlotType.TryGetValue((DangoAbyssDefine.ESlotType)slotType, out var value2))
		{
			((UUIItem)texture).SetWidth((float)value2);
			((UUIItem)texture).SetHeight((float)value2);
		}
		SetTextureByPath(pluginItemQualityIcon, GetTexture(0));
		value = dangoItemById.Value;
		SetTextureByPath(value.IconMiddle, texture);
		SetActive(visibility: true);
	}
}
