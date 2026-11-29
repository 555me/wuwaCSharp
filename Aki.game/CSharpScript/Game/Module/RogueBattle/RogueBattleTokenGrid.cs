using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTokenGrid : LoopScrollMediumItemGrid<RogueResGainData>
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
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		base.Data = data;
		RogueResToken rogueResToken = data.RogueResToken;
		if (rogueResToken != null)
		{
			Nullable rogueResBuffPoolById = RogueBattleConfig.Instance.GetRogueResBuffPoolById(rogueResToken.ConfigId);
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
				value = rogueResBuffPoolById.Value;
				propMediumItemGrid.BottomTextId = value.BuffName;
				PropMediumItemGrid parameters = propMediumItemGrid;
				Apply(parameters);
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
		if (fireEvent && Data != null)
		{
			SelectCallback?.Invoke(GridIndex, Data);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}
}
