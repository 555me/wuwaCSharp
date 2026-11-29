using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaPartPaintDyeColorItem : GridProxyAbstract<MechaPartPaintDyeColorItemData>
{
	private enum EComponent
	{
		Toggle,
		ColorSprite,
		DefaultPnl,
		NormalPnl,
		LockPnl,
		BanPnl
	}

	private MechaPartPaintDyeColorItemData? Data;

	private bool IsBanned;

	private bool IsSelected;

	private bool IsPreviewSelected;

	private UiSequencePlayer? SequencePlayer;

	private Action<MechaPartPaintDyeColorItemData>? ClickCallback;

	private Action<MechaPartPaintDyeColorItemData>? BannedClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(GetRootItem());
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
		SequencePlayer?.Clear();
		SequencePlayer = null;
		ClickCallback = null;
		BannedClickCallback = null;
	}

	public void SetClickCallback(Action<MechaPartPaintDyeColorItemData> callback)
	{
		ClickCallback = callback;
	}

	public void SetBannedClickCallback(Action<MechaPartPaintDyeColorItemData> callback)
	{
		BannedClickCallback = callback;
	}

	public override void Refresh(MechaPartPaintDyeColorItemData data, bool isSelected, int gridIndex)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		IsSelected = data.IsSelected;
		IsBanned = data.IsBanned;
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(string.IsNullOrEmpty(data.ColorValue) ? FColor.White : FColor.FromHex((data.ColorValue.Length == 6) ? (data.ColorValue + "FF") : data.ColorValue));
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.IsBanned);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsBanned && !data.IsOwned);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(!data.IsBanned && data.IsOwned && data.IsDefault);
		}
		UUIItem? item4 = GetItem(3);
		if (item4 != null)
		{
			item4.SetUIActive(!data.IsBanned && data.IsOwned && !data.IsDefault && data.IsSelected);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
		RefreshPreviewSelected(data.IsSelected && !data.IsOwned && !data.IsBanned);
	}

	private void RefreshPreviewSelected(bool isPreviewSelected)
	{
		if (IsPreviewSelected != isPreviewSelected)
		{
			IsPreviewSelected = isPreviewSelected;
			if (isPreviewSelected)
			{
				SequencePlayer?.PlayOrReplaySequenceByName("Sel");
			}
			else
			{
				SequencePlayer?.StopSequenceByKey("Sel");
			}
		}
	}

	private bool CanExecuteChange()
	{
		if (Data == null)
		{
			return false;
		}
		if (IsBanned)
		{
			BannedClickCallback?.Invoke(Data);
			return false;
		}
		return !IsSelected;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			ClickCallback?.Invoke(Data);
		}
	}
}
