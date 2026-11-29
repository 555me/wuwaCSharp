public class ReadOnlyFastMoveSample : IClear
{
	public Vector Location = Vector.Create();

	public Rotator Rotation = Rotator.Create();

	public Vector LinearVelocity = Vector.Create();

	public int MovementMode;

	public bool IsInit;

	public bool ClearObject()
	{
		IsInit = false;
		Location = Vector.Create();
		Rotation = Rotator.Create();
		LinearVelocity = Vector.Create();
		return true;
	}
}
