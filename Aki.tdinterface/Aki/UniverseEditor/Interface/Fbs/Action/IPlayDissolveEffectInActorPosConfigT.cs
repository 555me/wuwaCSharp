namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayDissolveEffectInActorPosConfigT
{
	public EAspectRatio AspectRatio { get; set; }

	public IPlayDissolveEffectInActorPosConfigT()
	{
		AspectRatio = EAspectRatio.Ratio16x9;
	}
}
