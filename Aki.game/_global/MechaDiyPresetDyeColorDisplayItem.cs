using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaDiyPresetDyeColorDisplayItem : GridProxyAbstract<MechaDiyPresetDyeColorDisplayData>
{
	private enum EComponents
	{
		DyeColorBtn,
		DyeColorSprite,
		LockPnl,
		DefaultPnl
	}

	private int DyeColorId;

	private bool IsLocked;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickColorBtn));
		BtnBindInfo = list2;
	}

	public override void Refresh(MechaDiyPresetDyeColorDisplayData data, bool isSelected, int gridIndex)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		DyeColorId = data.DyeColorId;
		IsLocked = data.IsLocked;
		UUISprite? sprite = GetSprite(1);
		FLinearColor dyeColorValue = MechaSystemUtil.GetDyeColorValue(data.DyeColorId);
		((UUIItem)sprite).SetColor(dyeColorValue.ToFColor(true));
		GetItem(2).SetUIActive(data.IsLocked);
		GetItem(3).SetUIActive(data.IsDefault);
	}

	private void OnClickColorBtn()
	{
		if (IsLocked)
		{
			ItemController.Instance.OpenItemTipsByItemId(DyeColorId);
		}
	}
}
