using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGameShopGrid : LoopScrollMediumItemGrid<IRoverlikeGameShopGridData>
{
	public new IRoverlikeGameShopGridData? Data;

	private Action<IRoverlikeGameShopGridData>? OnSelect;

	public void BindOnSelect(Action<IRoverlikeGameShopGridData> cb)
	{
		OnSelect = cb;
	}

	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	protected override void OnRefresh(IRoverlikeGameShopGridData data, bool isSelected, int gridIndex)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable itemConfig = RoverlikeConfig.Instance.GetItemConfig(data.ShowItemId);
		int gold = RoverlikeModel.Instance.Gold;
		MediumItemPrice itemPrice = new MediumItemPrice
		{
			CurPrice = data.FinalPrice,
			OriginalPrice = data.OriginalPrice,
			CurrencyNotEnough = (gold < data.FinalPrice)
		};
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data
		};
		RoverRogueItem value = itemConfig.Value;
		propMediumItemGrid.IconPath = value.Icon;
		value = itemConfig.Value;
		propMediumItemGrid.QualityId = value.Quality;
		propMediumItemGrid.IsRogueFinish = data.IsBought;
		propMediumItemGrid.ItemPrice = itemPrice;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
		SetSelected(data.IsSelected);
		bool value2 = data.OriginalPrice > data.FinalPrice;
		RefreshComponent(typeof(RoverlikeGameShopDiscountTagComponent), value2, data);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			OnSelect?.Invoke(Data);
		}
	}

	public override object GetKey(IRoverlikeGameShopGridData data, int gridIndex)
	{
		return data.IncId;
	}
}
