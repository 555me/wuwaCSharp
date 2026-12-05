using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientSetSeasonStateConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientSetSeasonStateConfig Instance;

	public virtual EClientSetSeasonStateType Type => (EClientSetSeasonStateType)Instance.Type;

	public static IClientSetSeasonStateConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientSetSeasonStateConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientSetSeasonStateConfig
		{
			Instance = instance.Value
		};
	}
}
