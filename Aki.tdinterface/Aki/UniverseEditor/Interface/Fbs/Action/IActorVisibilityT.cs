namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorVisibilityT
{
	public int ActorIndex { get; set; }

	public EActorVisibilityPlayMode PlayMode { get; set; }

	public IActorVisibilityEffectDefaultT Effect { get; set; }

	public float FadeDuration { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public IActorVisibilityT()
	{
		ActorIndex = 0;
		PlayMode = EActorVisibilityPlayMode.FadeIn;
		Effect = null;
		FadeDuration = 0f;
		DelayTime = 0f;
		NullMask = 0;
	}
}
