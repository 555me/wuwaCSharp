using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IItemFoundationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IItemFoundationType Instance;

	public virtual EItemFoundation Type => (EItemFoundation)Instance.Type;

	public static IItemFoundationType Create(Aki.UniverseEditor.Interface.Fbs.Component.IItemFoundationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IItemFoundationType
		{
			Instance = instance.Value
		};
	}
}
