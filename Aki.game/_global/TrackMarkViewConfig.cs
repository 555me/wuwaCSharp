public abstract class TrackMarkViewConfig
{
	public Vector? Offset { get; set; }

	public bool? IsSubTrack { get; set; }

	public ETrackType? TrackType { get; set; }

	public float? TrackAutoCancelDistance { get; set; }

	public bool? AutoHideTrack { get; set; }

	public bool OnlyShowOffScreen { get; init; }

	public float ScreenEdgeMarginRatio { get; init; }

	public bool? IsInTrackRange { get; set; }
}
