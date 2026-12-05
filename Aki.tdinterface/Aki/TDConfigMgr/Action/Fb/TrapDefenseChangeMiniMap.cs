using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TrapDefenseChangeMiniMap : ActionParams
{
	private ITrapDefenseChangeMiniMap Instance;

	public virtual int MiniMapId => Instance.MiniMapId;

	public static TrapDefenseChangeMiniMap Create(ITrapDefenseChangeMiniMap? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TrapDefenseChangeMiniMap
		{
			Instance = instance.Value
		};
	}
}
