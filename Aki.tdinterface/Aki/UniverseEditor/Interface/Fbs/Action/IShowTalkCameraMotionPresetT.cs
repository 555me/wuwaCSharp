namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTalkCameraMotionPresetT
{
	public EShowTalkCameraMotionType Type { get; set; }

	public string Sequence { get; set; }

	public IFlowCameraShakeT CamShake { get; set; }

	public IShowTalkCameraMotionPresetT()
	{
		Type = EShowTalkCameraMotionType.Preset;
		Sequence = null;
		CamShake = null;
	}
}
