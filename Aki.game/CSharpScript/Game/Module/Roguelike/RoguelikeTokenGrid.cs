using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeTokenGrid : LoopScrollMediumItemGrid<RogueTokenData>
{
	public new RogueTokenData? Data { get; set; }

	protected override void OnStart()
	{
		BindOnExtendToggleClicked(OnClicked);
	}

	protected void OnClicked(MediumItemGridExtendCallback _)
	{
		ScrollViewDelegate.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: true);
	}

	protected override void OnRefresh(RogueTokenData data, bool isSelected, int gridIndex)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RoguelikeConfig instance = RoguelikeConfig.Instance;
		RogueToken value = data.Config.Value;
		Nullable rogueBuffConfig = instance.GetRogueBuffConfig(value.Token);
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data
		};
		RogueBuffPool value2 = rogueBuffConfig.Value;
		propMediumItemGrid.IconPath = value2.BuffIcon;
		value2 = rogueBuffConfig.Value;
		propMediumItemGrid.QualityId = value2.Quality;
		value2 = rogueBuffConfig.Value;
		propMediumItemGrid.BottomTextId = value2.BuffName;
		propMediumItemGrid.QualityType = (EQualityIconType)3;
		propMediumItemGrid.IsProhibit = !data.IsReceive.HasValue;
		PropMediumItemGrid parameters = propMediumItemGrid;
		Apply(parameters);
		SetSelected(isSelected);
		if (isSelected)
		{
			OnSelected(fireEvent: true);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			EventSystem.Instance.Emit(EEventName.RoguelikeSelectToken, this);
		}
	}
}
