namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseMotorcycleTrackMoveT
{
	public ESplineMovePattern Type { get; set; }

	public float GravitySwitchAngularVelocity { get; set; }

	public byte NullMask { get; set; }

	public ICloseMotorcycleTrackMoveT()
	{
		Type = ESplineMovePattern.PathLine;
		GravitySwitchAngularVelocity = 0f;
		NullMask = 0;
	}
}
