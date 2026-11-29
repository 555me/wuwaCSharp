using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MechaPartSelectItem : GridProxyAbstract<MechaPartSelectItemData>
{
	private enum EComponent
	{
		Toggle,
		QualitySprite,
		IconTexture,
		BanPnl,
		LockPnl,
		SelectPnl,
		PreviewPnl,
		DiyPnl,
		DefaultPnl
	}

	private int PartId;

	private bool IsConflict;

	private bool IsEquipped;

	private int ConflictPartId;

	private Action<int>? ClickCallback;

	private Action<int, int>? ConflictClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.bLockStateOnSelect = true;
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
			extendToggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		if (extendToggle != null)
		{
			((FScriptDelegate)extendToggle.CanExecuteChange).Unbind();
		}
		ClickCallback = null;
		ConflictClickCallback = null;
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void SetConflictClickCallback(Action<int, int> callback)
	{
		ConflictClickCallback = callback;
	}

	public override void Refresh(MechaPartSelectItemData data, bool isSelected, int gridIndex)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		PartId = data.PartId;
		IsConflict = data.IsConflict;
		ConflictPartId = data.ConflictPartId;
		IsEquipped = data.IsEquipped;
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(data.PartId);
		object path;
		MechaPart valueOrDefault;
		if (!partConfig.HasValue)
		{
			path = null;
		}
		else
		{
			valueOrDefault = partConfig.GetValueOrDefault();
			path = valueOrDefault.QualityBg;
		}
		TrySetSpriteByPath((string?)path, GetSprite(1), setSize: false);
		object path2;
		if (!partConfig.HasValue)
		{
			path2 = null;
		}
		else
		{
			valueOrDefault = partConfig.GetValueOrDefault();
			path2 = valueOrDefault.Icon;
		}
		TrySetTextureByPath((string?)path2, GetTexture(2));
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.IsConflict);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsOwned);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(data.IsEquipped);
		}
		UUIItem? item4 = GetItem(7);
		if (item4 != null)
		{
			item4.SetUIActive(data.IsOwned && data.HasAppliedPaint);
		}
		UUIItem? item5 = GetItem(8);
		if (item5 != null)
		{
			item5.SetUIActive(data.IsDefault);
		}
		SetSelected(isSelected);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(isSelected: false);
	}

	private void SetSelected(bool isSelected)
	{
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(isSelected && !IsEquipped);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	private bool CanExecuteChange()
	{
		if (!IsConflict)
		{
			return true;
		}
		ConflictClickCallback?.Invoke(PartId, ConflictPartId);
		return false;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ClickCallback?.Invoke(GridIndex);
		}
	}
}
