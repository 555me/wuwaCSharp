namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableSubLevelTransitionWithSceneCaptureT
{
	public EEnableSubLevelTransitionType Type { get; set; }

	public string SceneCaptureEffect { get; set; }

	public string ScreenEffect { get; set; }

	public string ScreenEffectLoop { get; set; }

	public float DelayTime { get; set; }

	public bool IsAllowInput { get; set; }

	public byte NullMask { get; set; }

	public IEnableSubLevelTransitionWithSceneCaptureT()
	{
		Type = EEnableSubLevelTransitionType.SceneCapture;
		SceneCaptureEffect = null;
		ScreenEffect = null;
		ScreenEffectLoop = null;
		DelayTime = 0f;
		IsAllowInput = false;
		NullMask = 0;
	}
}
