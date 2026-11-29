using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.Mail;

internal class RewardItem : LoopScrollSmallItemGrid<TItem>
{
	public MailBoxView Onwner;

	private int ConfigId;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		Refresh(data, isSelected, gridIndex);
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ConfigId);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		SetSelected(bSelected: false);
	}

	public override void Refresh(TItem data, bool isSelected, int gridIndex)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.IGetItemData itemData = data.ItemData;
		int count = data.Count;
		ConfigId = itemData.ItemId;
		MailBoxView onwner = Onwner;
		bool value = onwner != null && onwner.SelectedMailData?.GetAttachmentStatus() == EMailAttachment.AttachmentPicked;
		switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(ConfigId))
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(ConfigId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = data
			};
			RoleInfo value2 = roleConfig.Value;
			characterSmallItemGrid.ElementId = value2.ElementId;
			characterSmallItemGrid.IsReceivedVisible = value;
			characterSmallItemGrid.ItemConfigId = ConfigId;
			characterSmallItemGrid.BottomText = ((count > 0) ? $"{count}" : "");
			value2 = roleConfig.Value;
			characterSmallItemGrid.QualityId = value2.QualityId;
			CharacterSmallItemGrid parameters3 = characterSmallItemGrid;
			Apply(parameters3);
			break;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomSmallItemGrid parameters2 = new PhantomSmallItemGrid
			{
				Data = data,
				IsReceivedVisible = value,
				ItemConfigId = ConfigId,
				BottomText = ((count > 0) ? $"{count}" : "")
			};
			Apply(parameters2);
			break;
		}
		default:
		{
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				IsReceivedVisible = value,
				ItemConfigId = ConfigId,
				BottomText = ((count > 0) ? $"{count}" : "")
			};
			Apply(parameters);
			break;
		}
		}
	}
}
