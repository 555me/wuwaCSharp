public class FastMoveSample : IClear
{
	public Vector Location = Vector.Create();

	public Rotator Rotation = Rotator.Create();

	public Vector LinearVelocity = Vector.Create();

	public int MovementMode;

	public bool ClearObject()
	{
		return true;
	}
}
