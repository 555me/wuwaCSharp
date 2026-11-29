using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class WeeklyRogueTokenGrid : LoopScrollMediumItemGrid<RogueWeeklyEntry>
{
	public new RogueWeeklyEntry? Data
	{
		get
		{
			object? data = base.Data;
			return (RogueWeeklyEntry?)((data is RogueWeeklyEntry) ? data : null);
		}
	}

	protected override void OnStart()
	{
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	protected override void OnRefresh(RogueWeeklyEntry data, bool isSelected, int gridIndex)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		base.Data = data;
		Nullable rogueWeeklyBuffPool = WeeklyRogueConfig.Instance.GetRogueWeeklyBuffPool(data.ConfigId);
		if (rogueWeeklyBuffPool.HasValue)
		{
			RogueWeeklyGoods rogueWeeklyGoods = data.RogueWeeklyGoods;
			RogueWeeklyBuffPool value;
			if (rogueWeeklyGoods == null)
			{
				PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
				{
					Data = data
				};
				value = rogueWeeklyBuffPool.Value;
				propMediumItemGrid.IconPath = value.BuffIcon;
				value = rogueWeeklyBuffPool.Value;
				propMediumItemGrid.QualityId = value.Quality;
				propMediumItemGrid.QualityType = (EQualityIconType)3;
				PropMediumItemGrid parameters = propMediumItemGrid;
				Apply(parameters);
				return;
			}
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(80100000);
			bool bVisible = rogueWeeklyGoods.CurPrice != rogueWeeklyGoods.SourcePrice;
			IMediumItemPrice itemPrice = new MediumItemPrice
			{
				CurPrice = rogueWeeklyGoods.CurPrice,
				OriginalPrice = rogueWeeklyGoods.SourcePrice,
				CurrencyNotEnough = (itemCountByConfigId < rogueWeeklyGoods.CurPrice)
			};
			PropMediumItemGrid propMediumItemGrid2 = new PropMediumItemGrid
			{
				Data = data
			};
			value = rogueWeeklyBuffPool.Value;
			propMediumItemGrid2.IconPath = value.BuffIcon;
			value = rogueWeeklyBuffPool.Value;
			propMediumItemGrid2.QualityId = value.Quality;
			propMediumItemGrid2.QualityType = (EQualityIconType)3;
			propMediumItemGrid2.IsRogueFinish = rogueWeeklyGoods.IsSell;
			propMediumItemGrid2.ItemPrice = itemPrice;
			PropMediumItemGrid parameters2 = propMediumItemGrid2;
			Apply(parameters2);
			ItemGridComponent component = RefreshComponent(typeof(WeeklyRougeShopDiscountTag), true, rogueWeeklyGoods);
			SetComponentVisible(component, bVisible);
		}
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSelected(fireEvent: true);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SetSelected(bSelected: true);
		WeeklyRogueModel.Instance.SelectEntry = Data;
		if (fireEvent)
		{
			EventSystem.Instance.Emit<int, RogueWeeklyEntry>(EEventName.WeeklyRogueShopSelect, GridIndex, Data);
		}
		UiNavigationNewController.Instance.SetNavigationFocusForView(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetItemGridExtendToggle()).RootUIComp));
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
		WeeklyRogueModel.Instance.SelectEntry = null;
	}
}
