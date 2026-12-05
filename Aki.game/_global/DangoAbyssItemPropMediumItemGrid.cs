using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

public class DangoAbyssItemPropMediumItemGrid : SelectablePropMediumItemGrid
{
	public bool StateForEquip = true;

	public override void RefreshUi(SelectablePropData data)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		AbyssPluginItemInfo pluginItemInfoById = DangoAbyssModel.Instance.GetPluginItemInfoById(data.IncId);
		Nullable abyssQualityByPluginItemId = DangoAbyssConfig.Instance.GetAbyssQualityByPluginItemId(data.ItemId);
		if (pluginItemInfoById != null && abyssQualityByPluginItemId.HasValue)
		{
			TItemConfig config = pluginItemInfoById.GetConfig();
			DangoRoleHeadInfo dangoRoleHeadInfo = new DangoRoleHeadInfo
			{
				DangoConfigId = pluginItemInfoById.GetRoleId()
			};
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = data.ItemId
			};
			AbyssItem value = config.As<AbyssItem>().Value;
			propMediumItemGrid.BottomTextId = value.Name;
			propMediumItemGrid.IsLockVisible = pluginItemInfoById.GetIsLock();
			propMediumItemGrid.DangoRoleHeadInfo = dangoRoleHeadInfo;
			propMediumItemGrid.IsDisable = !StateForEquip && !pluginItemInfoById.GetCanRecovery();
			PropMediumItemGrid propMediumItemGrid2 = propMediumItemGrid;
			if (StateForEquip)
			{
				SetReduceButton(null);
			}
			else
			{
				LongPressButton reduceButtonInfo = new LongPressButton
				{
					IsVisible = (data.SelectedCount > 0),
					LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
				};
				propMediumItemGrid2.ReduceButtonInfo = reduceButtonInfo;
			}
			Apply(propMediumItemGrid2);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			SetSelected(bSelected: true, bForce: true);
			if (StateForEquip)
			{
				SetReduceButton(null);
				return;
			}
			LongPressButton reduceButton = new LongPressButton
			{
				IsVisible = true,
				LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
			};
			SetReduceButton(reduceButton);
		}
	}
}
