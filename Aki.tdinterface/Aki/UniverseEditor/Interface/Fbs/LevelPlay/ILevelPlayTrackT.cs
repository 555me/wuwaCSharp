namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayTrackT
{
	public int TrackRadius { get; set; }

	public int TrackPriority { get; set; }

	public int RangeEntity { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayTrackT()
	{
		TrackRadius = 0;
		TrackPriority = 0;
		RangeEntity = 0;
		NullMask = 0;
	}
}
