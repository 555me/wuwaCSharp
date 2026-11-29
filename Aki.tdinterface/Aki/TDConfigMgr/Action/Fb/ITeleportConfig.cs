using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportConfig Instance;

	public virtual ETeleportType Type => (ETeleportType)Instance.Type;

	public static ITeleportConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportConfig
		{
			Instance = instance.Value
		};
	}
}
