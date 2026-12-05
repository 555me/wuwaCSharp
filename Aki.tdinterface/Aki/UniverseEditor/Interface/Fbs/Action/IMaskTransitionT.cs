namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMaskTransitionT
{
	public ELevelSequenceTransition Type { get; set; }

	public float Duration { get; set; }

	public ETransitionMask Mask { get; set; }

	public IEaseDataT FadeIn { get; set; }

	public IEaseDataT FadeOut { get; set; }

	public byte NullMask { get; set; }

	public IMaskTransitionT()
	{
		Type = ELevelSequenceTransition.Camera;
		Duration = 0f;
		Mask = ETransitionMask.BlackMask;
		FadeIn = null;
		FadeOut = null;
		NullMask = 0;
	}
}
