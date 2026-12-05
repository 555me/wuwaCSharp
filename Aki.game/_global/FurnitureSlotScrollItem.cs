using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Utils;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FurnitureSlotScrollItem : GridProxyAbstract<FurnitureSlotScrollItemData>
{
	private FurnitureSlotScrollItemData? Data;

	public Action<int>? OnItemSelected;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItemToggle)) };
	}

	public override void Refresh(FurnitureSlotScrollItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshItemToggle();
		RefreshRedDot();
		RefreshLine();
		RefreshTagIndex();
		RefreshIcon();
	}

	public void RefreshItemToggle()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		FurnitureSlotScrollItemData? data = Data;
		extendToggle.SetToggleState((EToggleState)((data != null && data.IsSelected) ? 1 : 0), false, false, false);
	}

	public void RefreshRedDot()
	{
		GetItem(2).SetUIActive(Data?.RedDotShowState ?? false);
	}

	public void RefreshLine()
	{
		GetItem(5).SetUIActive(Data?.LineShowState ?? false);
	}

	public void RefreshTagIndex()
	{
		bool flag = Data?.ShowTagIndex ?? false;
		GetItem(3).SetUIActive(flag);
		if (flag)
		{
			string text = RomanNumeralUtils.ConvertToRoman(Data?.TagIndex ?? 0);
			GetText(4).SetText(text, true);
		}
	}

	public void RefreshIcon()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureTagConfig = FurnitureConfig.Instance.GetFurnitureTagConfig(Data?.TagId ?? 0);
		if (furnitureTagConfig.HasValue)
		{
			FurnitureDiyTag value;
			string text;
			if ((Data?.PlacedFurnitureId ?? 0) <= 0)
			{
				value = furnitureTagConfig.Value;
				text = value.EmptyIcon;
			}
			else
			{
				value = furnitureTagConfig.Value;
				text = value.OccupiedIcon;
			}
			string path = text;
			SetSpriteByPath(path, GetSprite(1), setSize: false);
		}
	}

	private void OnClickItemToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnItemSelected?.Invoke(GridIndex);
		}
	}
}
