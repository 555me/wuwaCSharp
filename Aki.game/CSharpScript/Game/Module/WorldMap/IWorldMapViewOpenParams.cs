using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.WorldMap;

public interface IWorldMapViewOpenParams
{
	EMarkType MarkType { get; set; }

	int? MarkId { get; set; }

	Vector2D? StartWorldPosition { get; set; }

	Vector? DebugWorldPosition { get; set; }

	int? MapId { get; set; }

	float? StartScale { get; set; }

	int? OpenFogId { get; set; }

	bool? ShowFogEffectInstant { get; set; }

	bool? IsNotFocusTween { get; set; }

	bool? IsNotFocal { get; set; }

	bool? IsNotNeedUnLockEffect { get; set; }

	int[]? FocusExplorePlayPoint { get; set; }

	int[]? SkipToExploreAreaDetailView { get; set; }

	bool? NeedRefreshMultiFloor { get; set; }

	EWorldMapExtraUiPanelName? SkipToExtraUiName { get; set; }

	object? SkipToExtraUiParam { get; set; }

	bool? SkipToAberrantWeatherPanel { get; set; }

	IRegionalTerminalBarItemParams? RegionalTerminalBarItemParams { get; set; }
}
