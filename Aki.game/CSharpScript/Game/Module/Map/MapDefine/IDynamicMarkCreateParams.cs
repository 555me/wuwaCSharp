using System;

namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IDynamicMarkCreateParams
{
	TTrackTarget TrackTarget { get; set; }

	int MarkConfigId { get; set; }

	EMarkType MarkType { get; set; }

	int? MarkId { get; set; }

	ETrackSource? TrackSource { get; set; }

	bool? DestroyOnUnTrack { get; set; }

	int? TeleportId { get; set; }

	int? EntityConfigId { get; set; }

	Nullable ServerMarkState { get; set; }

	MapAndDungeonInfo? MapAndDungeonInfo { get; set; }

	EMapGravityDirection? Gravity { get; set; }

	int? AreaId { get; set; }
}
