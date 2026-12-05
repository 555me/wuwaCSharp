using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientTeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientTeleportConfig Instance;

	public virtual EClientTeleportType Type => (EClientTeleportType)Instance.Type;

	public static IClientTeleportConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientTeleportConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientTeleportConfig
		{
			Instance = instance.Value
		};
	}
}
