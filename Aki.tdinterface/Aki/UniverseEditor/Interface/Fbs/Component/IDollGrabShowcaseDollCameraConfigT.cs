namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDollGrabShowcaseDollCameraConfigT
{
	public IShowcaseFullViewCameraConfigT FullViewCamera { get; set; }

	public IDollComboCameraT DollCamera { get; set; }

	public IDollGrabShowcaseDollCameraConfigT()
	{
		FullViewCamera = null;
		DollCamera = null;
	}
}
