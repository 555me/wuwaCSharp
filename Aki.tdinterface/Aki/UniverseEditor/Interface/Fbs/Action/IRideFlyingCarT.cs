namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRideFlyingCarT
{
	public ESimpleGameplayType Type { get; set; }

	public int FirstPersonCameraTag { get; set; }

	public int ThirdPersonCameraTag { get; set; }

	public byte NullMask { get; set; }

	public IRideFlyingCarT()
	{
		Type = ESimpleGameplayType.Cipher;
		FirstPersonCameraTag = 0;
		ThirdPersonCameraTag = 0;
		NullMask = 0;
	}
}
