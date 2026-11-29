using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoViewTokenDetailGrid : LoopScrollMediumItemGrid<RogueGainEntry>
{
	public RogueGainEntry? GridData;

	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
		BindOnExtendToggleStateChanged(OnStageChanged);
	}

	protected override void OnRefresh(RogueGainEntry data, bool isSelected, int gridIndex)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		GridData = data;
		Nullable rogueBuffConfig = RoguelikeConfig.Instance.GetRogueBuffConfig(data.ConfigId);
		int num = InventoryModel.Instance?.GetItemCountByConfigId(data.ShopItemCoinId) ?? 0;
		IMediumItemPrice itemPrice = null;
		if (data.OriginalPrice != 0)
		{
			itemPrice = new MediumItemPrice
			{
				CurPrice = data.CurrentPrice.Value,
				OriginalPrice = data.OriginalPrice,
				CurrencyNotEnough = (num < data.CurrentPrice)
			};
		}
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data
		};
		RogueBuffPool value = rogueBuffConfig.Value;
		propMediumItemGrid.IconPath = value.BuffIcon;
		value = rogueBuffConfig.Value;
		propMediumItemGrid.QualityId = value.Quality;
		propMediumItemGrid.QualityType = (EQualityIconType)3;
		propMediumItemGrid.IsRogueFinish = data.IsSell;
		propMediumItemGrid.ItemPrice = itemPrice;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
		SetSelected(isSelected);
		if (isSelected)
		{
			OnSelected(fireEvent: true);
		}
		ItemGridComponent component = RefreshComponent(typeof(RogueInfoViewTokenElement), true, data);
		SetComponentVisible(component, data.OriginalPrice != 0);
		ItemGridComponent component2 = RefreshComponent(typeof(RogueInfoViewTokenDetailGridBottom), true, data);
		SetComponentVisible(component2, data.OriginalPrice == 0);
		ItemGridComponent component3 = RefreshComponent(typeof(RogueInfoViewShopDiscountTag), true, data);
		SetComponentVisible(component3, data.IsDiscounted());
	}

	public void OnStageChanged(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)callbackParameter.State == 1)
		{
			OnSelected(fireEvent: true);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		if (!IsSelected)
		{
			SetSelected(bSelected: true, fireEvent);
			if (fireEvent)
			{
				EventSystem.Instance.Emit(EEventName.RoguelikeInfoSelectedToken, GridData, GridIndex);
			}
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
