using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateConfig Instance;

	public virtual string State => Instance.State;

	public virtual float Duration => Instance.Duration;

	public static IStateConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateConfig
		{
			Instance = instance.Value
		};
	}
}
