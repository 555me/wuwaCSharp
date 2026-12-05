namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDollGrabInfiniteStageConfigT
{
	public float Duration { get; set; }

	public IDollGrabStageAudioStateT AudioState { get; set; }

	public IDollGrabInfiniteStageConfigT()
	{
		Duration = 0f;
		AudioState = null;
	}
}
