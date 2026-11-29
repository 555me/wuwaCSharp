using System;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class QuestMarkCreateParams : IDynamicMarkCreateParams
{
	public long TreeId;

	public int NodeId;

	public bool? IsBoundToParentQuest;

	public TTrackTarget TrackTarget { get; set; }

	public int MarkConfigId { get; set; }

	public EMarkType MarkType { get; set; }

	public int? MarkId { get; set; }

	public ETrackSource? TrackSource { get; set; }

	public bool? DestroyOnUnTrack { get; set; }

	public int? TeleportId { get; set; }

	public int? EntityConfigId { get; set; }

	public Nullable ServerMarkState { get; set; }

	public MapAndDungeonInfo? MapAndDungeonInfo { get; set; }

	public EMapGravityDirection? Gravity { get; set; }

	public int? AreaId { get; set; }
}
