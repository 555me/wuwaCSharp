public class TEntityIdOrPos_TrackVision(TrackVision value) : TEntityIdOrPos
{
	public TrackVision Value = value;

	public static implicit operator TrackVision(TEntityIdOrPos_TrackVision target)
	{
		return target.Value;
	}

	public static implicit operator TEntityIdOrPos_TrackVision(TrackVision value)
	{
		return new TEntityIdOrPos_TrackVision(value);
	}
}
