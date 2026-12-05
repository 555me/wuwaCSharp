public class TEntityIdOrPos_Int(int value) : TEntityIdOrPos
{
	public int Value = value;

	public static implicit operator int(TEntityIdOrPos_Int target)
	{
		return target.Value;
	}

	public static implicit operator TEntityIdOrPos_Int(int value)
	{
		return new TEntityIdOrPos_Int(value);
	}
}
