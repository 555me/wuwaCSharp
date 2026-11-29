internal struct ZoneSnapshot
{
	public readonly Vector CenterPosition;

	public readonly Vector CameraOffset;

	public readonly Vector CameraOffsetAlpha;

	public readonly Rotator CameraRotation;

	public readonly Transform BoxTransform;

	public readonly Vector BoxExtend;

	public bool HasBox;

	public ZoneSnapshot()
	{
		CenterPosition = Vector.Create();
		CameraOffset = Vector.Create();
		CameraOffsetAlpha = Vector.Create();
		CameraRotation = Rotator.Create();
		BoxTransform = Transform.Create();
		BoxExtend = Vector.Create();
		HasBox = false;
		HasBox = false;
	}
}
