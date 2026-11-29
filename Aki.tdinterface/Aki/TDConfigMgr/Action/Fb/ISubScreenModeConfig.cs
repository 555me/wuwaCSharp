using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreenModeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenModeConfig Instance;

	public virtual ESubScreenOperationType Type => (ESubScreenOperationType)Instance.Type;

	public static ISubScreenModeConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenModeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreenModeConfig
		{
			Instance = instance.Value
		};
	}
}
