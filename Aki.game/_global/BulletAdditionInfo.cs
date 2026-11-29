public class BulletAdditionInfo
{
	public readonly Vector SizeScale = Vector.Create();

	public float IntervalScale;

	public float DurationAddition;

	private bool ValidInternal;

	public bool Valid => ValidInternal;

	public void Clear()
	{
		ValidInternal = false;
		SizeScale.Reset();
		IntervalScale = 0f;
		DurationAddition = 0f;
	}

	public void Init()
	{
		ValidInternal = true;
	}
}
