public abstract class TEntityIdOrPos
{
	public static implicit operator TEntityIdOrPos(TrackVision value)
	{
		return new TEntityIdOrPos_TrackVision(value);
	}

	public static implicit operator TEntityIdOrPos(Vector value)
	{
		return new TEntityIdOrPos_Vector(value);
	}

	public static implicit operator TEntityIdOrPos(int value)
	{
		return new TEntityIdOrPos_Int(value);
	}
}
