using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleShopGrid : LoopScrollMediumItemGrid<RogueResGainData>
{
	public Action<int, RogueResGainData>? SelectCallback;

	public new RogueResGainData? Data
	{
		get
		{
			object? data = base.Data;
			return (RogueResGainData?)((data is RogueResGainData) ? data : null);
		}
	}

	protected override void OnRefresh(RogueResGainData data, bool isSelected, int gridIndex)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		base.Data = data;
		RogueResShopToken rogueResShopToken = data.RogueResShopToken;
		if (rogueResShopToken != null)
		{
			Nullable rogueResBuffPoolById = RogueBattleConfig.Instance.GetRogueResBuffPoolById(rogueResShopToken.ConfigId);
			if (rogueResBuffPoolById.HasValue)
			{
				PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
				{
					Data = data
				};
				RogueResBuffPool value = rogueResBuffPoolById.Value;
				propMediumItemGrid.IconPath = value.BuffIcon;
				value = rogueResBuffPoolById.Value;
				propMediumItemGrid.QualityId = value.Quality;
				propMediumItemGrid.QualityType = (EQualityIconType)3;
				propMediumItemGrid.IsDisable = rogueResShopToken.IsSell;
				PropMediumItemGrid parameters = propMediumItemGrid;
				Apply(parameters);
				ItemGridComponent component = RefreshComponent(typeof(RogueBattleDiscountTagComponent), true, data);
				bool bVisible = rogueResShopToken.CurPrice != rogueResShopToken.SourcePrice;
				SetComponentVisible(component, bVisible);
				ItemGridComponent component2 = RefreshComponent(typeof(RogueBattleShopDiscount), true, data);
				SetComponentVisible(component2, bVisible: true);
				ItemGridComponent component3 = RefreshComponent(typeof(RogueBattleGridElementComponent), true, data);
				SetComponentVisible(component3, bVisible: true);
			}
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
		SetSelected(bSelected: true);
		RogueBattleModel.Instance.SelectGainData = Data;
		if (fireEvent && Data != null)
		{
			SelectCallback?.Invoke(GridIndex, Data);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
		RogueBattleModel.Instance.SelectGainData = null;
	}
}
