using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRoadNetworkNavigationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRoadNetworkNavigationType Instance;

	public virtual ERoadNetworkNavigationType Type => (ERoadNetworkNavigationType)Instance.Type;

	public static IRoadNetworkNavigationType Create(Aki.UniverseEditor.Interface.Fbs.Component.IRoadNetworkNavigationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRoadNetworkNavigationType
		{
			Instance = instance.Value
		};
	}
}
