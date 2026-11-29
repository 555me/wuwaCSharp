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

	private bool IsLocked;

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

	public void Refresh(int partId, bool isLocked)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		PartId = partId;
		IsLocked = isLocked;
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		bool hasValue = partConfig.HasValue;
		GetItem(4).SetUIActive(hasValue & isLocked);
		if (!hasValue)
		{
			((UUIItem)GetSprite(1)).SetUIActive(false);
			((UUIItem)GetTexture(2)).SetUIActive(false);
			return;
		}
		GetItem(3).SetUIActive(isLocked);
		((UUIItem)GetSprite(1)).SetUIActive(true);
		((UUIItem)GetTexture(2)).SetUIActive(true);
		MechaPart value = partConfig.Value;
		TrySetSpriteByPath(value.QualityBg, GetSprite(1), setSize: false);
		value = partConfig.Value;
		TrySetTextureByPath(value.Icon, GetTexture(2));
	}

	private bool OnToggleTryChange()
	{
		if (IsLocked)
		{
			ItemController.Instance.OpenItemTipsByItemId(PartId);
		}
		return false;
	}
}
