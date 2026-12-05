using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMapConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMapConfig Instance;

	public virtual bool ExpandAreaTerminal => Instance.ExpandAreaTerminal;

	public static IMapConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMapConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMapConfig
		{
			Instance = instance.Value
		};
	}
}
