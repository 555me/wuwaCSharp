namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraPhotographerMode : UiCameraModeBase
{
	protected override void RegisterComponents()
	{
		RegisterComponent(new UiCameraPhotographerComponent());
		RegisterComponent(new UiCameraDisplayComponent());
	}
}
