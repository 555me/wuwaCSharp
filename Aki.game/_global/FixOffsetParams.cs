internal class FixOffsetParams
{
	public readonly Vector DeltaPos = Vector.Create();

	public float DeltaYaw;

	public float TotalDuration;

	public readonly CurveChannel ChX = new CurveChannel();

	public readonly CurveChannel ChY = new CurveChannel();

	public readonly CurveChannel ChZ = new CurveChannel();

	public readonly CurveChannel ChLook = new CurveChannel();

	public float AppliedX;

	public float AppliedY;

	public float AppliedZ;
}
