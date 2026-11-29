namespace Aki.TDConfigMgr.Action;

public class IMaskTransition_SetValue
{
	public ELevelSequenceTransition Type;

	public float? Duration;

	public ETransitionMask Mask;

	public IEaseData? FadeIn;

	public IEaseData? FadeOut;
}
