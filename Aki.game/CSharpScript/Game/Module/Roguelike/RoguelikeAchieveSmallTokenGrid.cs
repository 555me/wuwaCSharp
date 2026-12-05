using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveSmallTokenGrid : LoopScrollSmallItemGrid<RogueGainEntry>
{
	protected override void OnStart()
	{
		SetToggleInteractive(state: false);
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
	}

	protected override void OnRefresh(RogueGainEntry data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueBuffConfig = RoguelikeConfig.Instance.GetRogueBuffConfig(data.ConfigId);
		PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
		{
			Data = data
		};
		RogueBuffPool value = rogueBuffConfig.Value;
		propSmallItemGrid.IconPath = value.BuffIcon;
		value = rogueBuffConfig.Value;
		propSmallItemGrid.QualityId = value.Quality;
		PropSmallItemGrid parameters = propSmallItemGrid;
		Apply(parameters);
	}
}
