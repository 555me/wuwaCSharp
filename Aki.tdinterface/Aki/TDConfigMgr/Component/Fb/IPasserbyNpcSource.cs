using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPasserbyNpcSource
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSource Instance;

	public virtual EPasserbyNpcSource Type => (EPasserbyNpcSource)Instance.Type;

	public static IPasserbyNpcSource Create(Aki.UniverseEditor.Interface.Fbs.Component.IPasserbyNpcSource? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPasserbyNpcSource
		{
			Instance = instance.Value
		};
	}
}
