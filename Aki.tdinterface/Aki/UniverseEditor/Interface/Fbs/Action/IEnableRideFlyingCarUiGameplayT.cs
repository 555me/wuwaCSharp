namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableRideFlyingCarUiGameplayT
{
	public EToggleRideFlyingCarUiGameplayType Type { get; set; }

	public int FirstPersonCameraTag { get; set; }

	public int ThirdPersonCameraTag { get; set; }

	public byte NullMask { get; set; }

	public IEnableRideFlyingCarUiGameplayT()
	{
		Type = EToggleRideFlyingCarUiGameplayType.Enable;
		FirstPersonCameraTag = 0;
		ThirdPersonCameraTag = 0;
		NullMask = 0;
	}
}
