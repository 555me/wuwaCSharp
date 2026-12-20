using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaDiyPresetPartItem : UiPanelBase
{
	private enum EComponents
	{
		MechaPartToggle,
		QualitySprite,
		IconTexture,
		BanPnl,
		LockPnl,
		SelectPnl,
		PreviewPnl,
		ColorfulPnl,
		BasePartsPnl
	}

	private int PartId;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnToggleTryChange);
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
	}

	public void Refresh(MechaDiyPresetPartItemData data)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		PartId = data.PartId;
		bool uIActive = !data.IsPartOwned();
		GetItem(3).SetUIActive(uIActive);
		GetItem(4).SetUIActive(uIActive);
		((UUIItem)GetSprite(1)).SetUIActive(true);
		((UUIItem)GetTexture(2)).SetUIActive(true);
		MechaPart partConfig = data.PartConfig;
		TrySetSpriteByPath(partConfig.QualityBg, GetSprite(1), setSize: false);
		partConfig = data.PartConfig;
		TrySetTextureByPath(partConfig.Icon, GetTexture(2));
	}

	private bool OnToggleTryChange()
	{
		if (PartId != 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(PartId);
		}
		return false;
	}
}
