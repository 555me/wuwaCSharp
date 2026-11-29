using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemInteractionPanelMainTypeItem : UiPanelBase
{
	private enum EChildType
	{
		MainTypeSprite,
		ExtendToggle,
		RedDotItem
	}

	public int MainTypeId;

	private Action<int>? OnExtendToggleStateChangedCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnExtendToggleStateChanged)) };
	}

	protected override void OnStart()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		MainTypeId = (int)OpenParam;
		Nullable val = InventoryConfig.Instance?.GetItemMainTypeConfig(MainTypeId);
		if (val.HasValue)
		{
			ItemMainType value = val.Value;
			SetSpriteByPath(value.Icon, GetSprite(0), setSize: false);
			SetActive(visibility: true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		OnExtendToggleStateChangedCallback = null;
	}

	public void SetSelected(bool bSelected)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (bSelected)
		{
			GetExtendToggle(1).SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void SetRedDotVisible(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
	}

	public void BindOnExtendToggleStateChanged(Action<int> onExtendToggleStateChanged)
	{
		OnExtendToggleStateChangedCallback = onExtendToggleStateChanged;
	}

	private void OnExtendToggleStateChanged(EToggleState toggleState)
	{
		if (OnExtendToggleStateChangedCallback != null)
		{
			OnExtendToggleStateChangedCallback(MainTypeId);
		}
	}
}
