using CSharpScript.Game.Module.Map.MapDefine;

public class TrackData : ITrackData
{
	public ETrackSource TrackSource { get; set; }

	public EMarkType? MarkType { get; set; }

	public int Id { get; set; }

	public string IconPath { get; set; }

	public TTrackTarget? TrackTarget { get; set; }

	public int? TrackInstanceId { get; set; }

	public bool? TrackHudEnable { get; set; }

	public float? TrackAutoCancelDistance { get; set; }

	public bool? IsSubTrack { get; set; }

	public float? TrackHideDis { get; set; }

	public int? ShowGroupId { get; set; }

	public ETrackType? TrackType { get; set; }

	public bool? AutoHideTrack { get; set; }

	public string? PrefabPath { get; set; }

	public Vector? Offset { get; set; }

	public bool? IsInTrackRange { get; set; }

	public int? AreaId { get; set; }

	public int? MultiMapId { get; set; }

	public int? TaskMarkConfigId { get; set; }

	public bool? WeakTrack { get; set; }
}
