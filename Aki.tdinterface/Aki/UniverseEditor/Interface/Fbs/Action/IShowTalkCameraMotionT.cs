namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTalkCameraMotionT
{
	public EShowTalkCameraMotionType Type { get; set; }

	public IShowTalkCameraMotionT()
	{
		Type = EShowTalkCameraMotionType.Preset;
	}
}
