using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

public class DangoAbyssItemMediumItemGrid : LoopScrollMediumItemGrid<AbyssPluginItemInfo>
{
	protected override void OnRefresh(AbyssPluginItemInfo itemData, bool isSelected, int gridIndex)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Nullable abyssQualityByPluginItemId = DangoAbyssConfig.Instance.GetAbyssQualityByPluginItemId(itemData.GetConfigId());
		if (itemData != null && abyssQualityByPluginItemId.HasValue)
		{
			TItemConfig config = itemData.GetConfig();
			DangoRoleHeadInfo dangoRoleHeadInfo = new DangoRoleHeadInfo
			{
				DangoConfigId = itemData.GetRoleId()
			};
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = itemData,
				ItemConfigId = itemData.GetConfigId()
			};
			AbyssItem value = config.As<AbyssItem>().Value;
			propMediumItemGrid.BottomTextId = value.Name;
			propMediumItemGrid.IsLockVisible = itemData.GetIsLock();
			propMediumItemGrid.DangoRoleHeadInfo = dangoRoleHeadInfo;
			PropMediumItemGrid parameters = propMediumItemGrid;
			SetReduceButton(null);
			Apply(parameters);
			SetSelected(isSelected);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
