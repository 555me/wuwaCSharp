using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcExitTimingBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcExitTimingBase Instance;

	public virtual EPasserbyNpcExitTimingType Type => (EPasserbyNpcExitTimingType)Instance.Type;

	public static IPasserbyNpcExitTimingBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcExitTimingBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcExitTimingBase
		{
			Instance = instance.Value
		};
	}
}
