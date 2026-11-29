using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FurnitureAreaSelectItem : UiPanelBase
{
	private IFurnitureAreaSelectItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnSelectedInternal)) };
	}

	public void Refresh(IFurnitureAreaSelectItemData data)
	{
		Data = data;
		RefreshToggleState();
		RefreshProgress();
		RefreshRedDot();
		RefreshShowState();
	}

	public void RefreshToggleState()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			GetExtendToggle(0).SetToggleState((EToggleState)(Data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	public void RefreshProgress()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			bool flag = Data.PlacedSlotCount == Data.MaxSlotCount;
			UUIText text = GetText(7);
			bool flag2 = flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "DIY_RegionAtmosphere_Content_1", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { Data.PlacedSlotCount, Data.MaxSlotCount }));
		}
	}

	public void RefreshRedDot()
	{
		if (Data != null)
		{
			GetItem(8).SetUIActive(Data.RedDotShowState);
		}
	}

	public void RefreshShowState()
	{
		if (Data != null)
		{
			GetItem(1).SetUIActive(!Data.IsUnlock);
			GetItem(4).SetUIActive(Data.IsUnlock);
			SetSpriteByPath(Data.UnlockAreaIcon, GetSprite(5), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), Data.AreaName);
			SetSpriteByPath(Data.LockAreaIcon, GetSprite(2), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), Data.AreaName);
		}
	}

	private void OnSelectedInternal(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			Data.OnSelected(Data.AreaId);
		}
	}
}
