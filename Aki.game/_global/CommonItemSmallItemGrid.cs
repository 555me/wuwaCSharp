using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;

public class CommonItemSmallItemGrid : LoopScrollSmallItemGrid<TItem>
{
	protected int ConfigId;

	private bool AllowClickBack = true;

	public Func<TItem, bool>? ShowReceivedCallBack;

	public Func<TItem, bool>? ShowReceivableCallBack;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		Refresh(data);
	}

	public void Refresh(TItem data)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.IGetItemData itemData = data.ItemData;
		int count = data.Count;
		ConfigId = itemData.ItemId;
		switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(ConfigId))
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(ConfigId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = data
			};
			RoleInfo value = roleConfig.Value;
			characterSmallItemGrid.ElementId = value.ElementId;
			characterSmallItemGrid.ItemConfigId = ConfigId;
			characterSmallItemGrid.BottomText = ((count > 0) ? $"{count}" : "");
			value = roleConfig.Value;
			characterSmallItemGrid.QualityId = value.QualityId;
			characterSmallItemGrid.IsReceivedVisible = ShowReceivedCallBack?.Invoke(data);
			characterSmallItemGrid.IsReceivableVisible = ShowReceivableCallBack?.Invoke(data);
			CharacterSmallItemGrid parameters3 = characterSmallItemGrid;
			Apply(parameters3);
			break;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomSmallItemGrid parameters2 = new PhantomSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count > 1) ? $"x{count}" : ((count > 0) ? $"{count}" : "")),
				IsReceivedVisible = ShowReceivedCallBack?.Invoke(data),
				IsReceivableVisible = ShowReceivableCallBack?.Invoke(data)
			};
			Apply(parameters2);
			break;
		}
		case InventoryDefine.EItemDataType.OrnamentItem:
		{
			CharacterOrnamentSmallItemGrid parameters4 = new CharacterOrnamentSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count > 0) ? $"{count}" : ""),
				IsReceivedVisible = ShowReceivedCallBack?.Invoke(data),
				IsReceivableVisible = ShowReceivableCallBack?.Invoke(data)
			};
			Apply(parameters4);
			break;
		}
		default:
		{
			string iconSprite = GetIconSprite();
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				SpriteIconPath = iconSprite,
				IsIconHide = ((iconSprite != null) ? new bool?(true) : ((bool?)null)),
				BottomText = ((count > 0) ? $"{count}" : ""),
				IsReceivedVisible = ShowReceivedCallBack?.Invoke(data),
				IsReceivableVisible = ShowReceivableCallBack?.Invoke(data)
			};
			Apply(parameters);
			break;
		}
		}
	}

	public void RefreshByConfigId(int itemConfigId, int? count = null, object? data = null, bool showReceived = false, bool isDoubleRewardVisible = false)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = itemConfigId;
		switch (InventoryConfig.Instance.GetItemDataTypeByConfigId(ConfigId))
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(ConfigId);
			CharacterSmallItemGrid characterSmallItemGrid = new CharacterSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count.HasValue && count > 0) ? $"{count}" : "")
			};
			RoleInfo value = roleConfig.Value;
			characterSmallItemGrid.QualityId = value.QualityId;
			characterSmallItemGrid.IsReceivedVisible = showReceived;
			CharacterSmallItemGrid parameters2 = characterSmallItemGrid;
			Apply(parameters2);
			break;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomSmallItemGrid parameters4 = new PhantomSmallItemGrid
			{
				Data = data,
				BottomText = ((count.HasValue && count > 0) ? $"{count}" : ""),
				ItemConfigId = ConfigId,
				IsReceivedVisible = showReceived
			};
			Apply(parameters4);
			break;
		}
		case InventoryDefine.EItemDataType.OrnamentItem:
		{
			CharacterOrnamentSmallItemGrid parameters3 = new CharacterOrnamentSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				BottomText = ((count.HasValue && count > 0) ? $"{count}" : ""),
				IsReceivedVisible = showReceived
			};
			Apply(parameters3);
			break;
		}
		default:
		{
			string iconSprite = GetIconSprite();
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = ConfigId,
				SpriteIconPath = iconSprite,
				IsIconHide = ((iconSprite != null) ? new bool?(true) : ((bool?)null)),
				BottomText = ((count.HasValue && count > 0) ? $"{count}" : ""),
				IsReceivedVisible = showReceived,
				IsDoubleRewardVisible = isDoubleRewardVisible
			};
			Apply(parameters);
			break;
		}
		}
	}

	private string? GetIconSprite()
	{
		string text = InventoryConfig.Instance.GetItemConfigData(ConfigId)?.IconSprite;
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return null;
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	public void SetAllowClickBack(bool isAllow)
	{
		AllowClickBack = isAllow;
	}

	protected override void OnExtendToggleClicked()
	{
		if (AllowClickBack)
		{
			ItemController.Instance.OpenItemTipsByItemId(ConfigId);
		}
	}
}
