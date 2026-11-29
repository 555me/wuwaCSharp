using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcExitOrderBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcExitOrderBase Instance;

	public virtual EPasserbyNpcExitOrderType Type => (EPasserbyNpcExitOrderType)Instance.Type;

	public static IPasserbyNpcExitOrderBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcExitOrderBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcExitOrderBase
		{
			Instance = instance.Value
		};
	}
}
