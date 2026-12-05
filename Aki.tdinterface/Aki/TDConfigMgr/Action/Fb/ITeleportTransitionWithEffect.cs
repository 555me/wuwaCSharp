using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithEffect : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithEffect Instance;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual string EffectDaPath => Instance.EffectDaPath;

	public static ITeleportTransitionWithEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithEffect
		{
			Instance = instance.Value
		};
	}
}
