using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.WorldMap;

public class WorldMapViewOpenParams : IWorldMapViewOpenParams, IWorldMapAreaOpenParams
{
	public EMarkType MarkType { get; set; }

	public int? MarkId { get; set; }

	public Vector2D? StartWorldPosition { get; set; }

	public Vector? DebugWorldPosition { get; set; }

	public int? MapId { get; set; }

	public float? StartScale { get; set; }

	public int? OpenFogId { get; set; }

	public bool? ShowFogEffectInstant { get; set; }

	public bool? IsNotFocusTween { get; set; }

	public bool? IsNotFocal { get; set; }

	public bool? IsNotNeedUnLockEffect { get; set; }

	public int[]? FocusExplorePlayPoint { get; set; }

	public int[]? SkipToExploreAreaDetailView { get; set; }

	public bool? NeedRefreshMultiFloor { get; set; }

	public EWorldMapExtraUiPanelName? SkipToExtraUiName { get; set; }

	public object? SkipToExtraUiParam { get; set; }

	public bool? SkipToAberrantWeatherPanel { get; set; }

	public IRegionalTerminalBarItemParams? RegionalTerminalBarItemParams { get; set; }

	public int? AreaId { get; set; }
}
