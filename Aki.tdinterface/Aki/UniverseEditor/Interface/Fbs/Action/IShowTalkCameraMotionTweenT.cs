namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IShowTalkCameraMotionTweenT
{
	public EShowTalkCameraMotionType Type { get; set; }

	public ICameraParamsT Start { get; set; }

	public ICameraParamsT End { get; set; }

	public float Duration { get; set; }

	public EEaseType EaseType { get; set; }

	public IFlowCameraShakeT CamShake { get; set; }

	public byte NullMask { get; set; }

	public IShowTalkCameraMotionTweenT()
	{
		Type = EShowTalkCameraMotionType.Preset;
		Start = null;
		End = null;
		Duration = 0f;
		EaseType = EEaseType.Linear;
		CamShake = null;
		NullMask = 0;
	}
}
