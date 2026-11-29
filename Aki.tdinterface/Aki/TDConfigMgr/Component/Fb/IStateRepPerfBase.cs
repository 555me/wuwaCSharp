using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IStateRepPerfBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfBase Instance;

	public virtual EStateRepPerfType Type => (EStateRepPerfType)Instance.Type;

	public static IStateRepPerfBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IStateRepPerfBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStateRepPerfBase
		{
			Instance = instance.Value
		};
	}
}
