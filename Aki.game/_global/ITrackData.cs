using CSharpScript.Game.Module.Map.MapDefine;

public interface ITrackData
{
	ETrackSource TrackSource { get; set; }

	EMarkType? MarkType { get; set; }

	int Id { get; set; }

	string IconPath { get; set; }

	TTrackTarget? TrackTarget { get; set; }

	int? TrackInstanceId { get; set; }

	bool? TrackHudEnable { get; set; }

	float? TrackAutoCancelDistance { get; set; }

	bool? IsSubTrack { get; set; }

	float? TrackHideDis { get; set; }

	int? ShowGroupId { get; set; }

	ETrackType? TrackType { get; set; }

	bool? AutoHideTrack { get; set; }

	string? PrefabPath { get; set; }

	Vector? Offset { get; set; }

	bool? IsInTrackRange { get; set; }

	int? AreaId { get; set; }

	int? MultiMapId { get; set; }

	int? TaskMarkConfigId { get; set; }

	bool? WeakTrack { get; set; }
}
