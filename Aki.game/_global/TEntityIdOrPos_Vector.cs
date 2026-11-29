public class TEntityIdOrPos_Vector(Vector value) : TEntityIdOrPos
{
	public Vector Value = value;

	public static implicit operator Vector(TEntityIdOrPos_Vector target)
	{
		return target.Value;
	}

	public static implicit operator TEntityIdOrPos_Vector(Vector value)
	{
		return new TEntityIdOrPos_Vector(value);
	}
}
