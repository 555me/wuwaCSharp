using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRemoveScreenEffect : IRemoveEffectBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRemoveScreenEffect Instance;

	public override EEffectType Type => (EEffectType)Instance.Type;

	public override string Path => Instance.Path;

	public static IRemoveScreenEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IRemoveScreenEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRemoveScreenEffect
		{
			Instance = instance.Value
		};
	}
}
