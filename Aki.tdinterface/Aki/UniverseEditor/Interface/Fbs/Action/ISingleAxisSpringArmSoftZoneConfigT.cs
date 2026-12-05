namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISingleAxisSpringArmSoftZoneConfigT
{
	public float MaxOffsetDistance { get; set; }

	public float MinOffsetDistance { get; set; }

	public float MaxInterpolationSpeed { get; set; }

	public float MinInterpolationSpeed { get; set; }

	public byte NullMask { get; set; }

	public ISingleAxisSpringArmSoftZoneConfigT()
	{
		MaxOffsetDistance = 0f;
		MinOffsetDistance = 0f;
		MaxInterpolationSpeed = 0f;
		MinInterpolationSpeed = 0f;
		NullMask = 0;
	}
}
