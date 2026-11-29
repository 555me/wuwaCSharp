public class GravityScale
{
	public float ScaleUp;

	public float ScaleDown;

	public float ScaleTop;

	public float VelocityTop;

	public float Duration;

	public float ElapsedTime;

	public bool ForceVelocityZero;

	public bool Enable;

	public GravityScale(float scaleUp = 0f, float scaleDown = 0f, float scaleTop = 0f, float velocityTop = 0f, float duration = 0f, float elapsedTime = 0f, bool forceVelocityZero = false, bool enable = false)
	{
		ScaleUp = scaleUp;
		ScaleDown = scaleDown;
		ScaleTop = scaleTop;
		VelocityTop = velocityTop;
		Duration = duration;
		ElapsedTime = elapsedTime;
		ForceVelocityZero = forceVelocityZero;
		Enable = enable;
	}
}
