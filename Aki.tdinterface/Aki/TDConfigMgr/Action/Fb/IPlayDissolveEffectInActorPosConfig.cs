using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayDissolveEffectInActorPosConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayDissolveEffectInActorPosConfig Instance;

	public virtual EAspectRatio AspectRatio => (EAspectRatio)Instance.AspectRatio;

	public static IPlayDissolveEffectInActorPosConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayDissolveEffectInActorPosConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayDissolveEffectInActorPosConfig
		{
			Instance = instance.Value
		};
	}
}
