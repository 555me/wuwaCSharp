namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrackTargetT
{
	public TTrackTypeUnion TrackType { get; set; }

	public ETrackViewMode TrackViewMode { get; set; }

	public float Range { get; set; }

	public float ViewRange { get; set; }

	public IZaxisViewRangeT ZaxisViewRange { get; set; }

	public ETrackEffect Effect { get; set; }

	public ITrackEffectAutoChangeT EffectOption { get; set; }

	public byte NullMask { get; set; }

	public ITrackTargetT()
	{
		TrackType = null;
		TrackViewMode = ETrackViewMode.All;
		Range = 0f;
		ViewRange = 0f;
		ZaxisViewRange = null;
		Effect = ETrackEffect.LongLightBeam;
		EffectOption = null;
		NullMask = 0;
	}
}
