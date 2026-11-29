using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPullingFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPullingFoundationType Instance;

	public virtual EPullingFoundation Type => (EPullingFoundation)Instance.Type;

	public static IPullingFoundationType Create(Aki.UniverseEditor.Interface.Fbs.Component.IPullingFoundationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPullingFoundationType
		{
			Instance = instance.Value
		};
	}
}
