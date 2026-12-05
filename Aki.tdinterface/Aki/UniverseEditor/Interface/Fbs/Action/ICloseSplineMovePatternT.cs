namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICloseSplineMovePatternT
{
	public ESplineMovePattern Type { get; set; }

	public float GravitySwitchAngularVelocity { get; set; }

	public byte NullMask { get; set; }

	public ICloseSplineMovePatternT()
	{
		Type = ESplineMovePattern.PathLine;
		GravitySwitchAngularVelocity = 0f;
		NullMask = 0;
	}
}
