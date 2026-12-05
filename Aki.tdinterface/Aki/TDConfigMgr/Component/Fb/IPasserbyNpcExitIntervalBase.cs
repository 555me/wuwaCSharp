using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcExitIntervalBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcExitIntervalBase Instance;

	public virtual EPasserbyNpcExitIntervalType Type => (EPasserbyNpcExitIntervalType)Instance.Type;

	public static IPasserbyNpcExitIntervalBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcExitIntervalBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcExitIntervalBase
		{
			Instance = instance.Value
		};
	}
}
