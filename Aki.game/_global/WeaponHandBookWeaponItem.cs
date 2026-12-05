using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

internal class WeaponHandBookWeaponItem : LoopScrollMediumItemGrid<WeaponHandBookDynamicLayoutItemData>
{
	public int HandBookId;

	public Action<UUIExtendToggle, int>? OnClickCallBack;

	protected override void OnRefresh(WeaponHandBookDynamicLayoutItemData data, bool isSelected, int gridIndex)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		HandBookId = data.ItemId.GetValueOrDefault();
		SetSelected(isSelected);
		HandBookEntry? handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Weapon, HandBookId);
		bool value = handBookInfo == null || !handBookInfo.IsRead;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = HandBookId,
			ItemConfigId = HandBookId,
			IsNewVisible = value
		};
		string bottomTextId;
		if (!data.IsSkin)
		{
			WeaponConf value2 = WeaponConfig.Instance.GetWeaponConfigByItemId(HandBookId).Value;
			bottomTextId = value2.WeaponName;
		}
		else
		{
			WeaponSkin weaponSkinConfig = WeaponConfig.Instance.GetWeaponSkinConfig(HandBookId);
			bottomTextId = weaponSkinConfig.Name;
		}
		propMediumItemGrid.BottomTextId = bottomTextId;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
		if (fireEvent)
		{
			OnExtendToggleStateChanged((EToggleState)1);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickCallBack?.Invoke(GetItemGridExtendToggle(), HandBookId);
		}
	}

	protected void OnHandBookRead(EHandBookTabType type, int id)
	{
		if (type == EHandBookTabType.Weapon && id == HandBookId)
		{
			SetNewVisible(false);
		}
	}
}
