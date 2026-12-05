using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SwitchSubLevels : ActionParams
{
	private ISwitchSubLevels Instance;

	public virtual ESwitchSubLevelsType Type => (ESwitchSubLevelsType)Instance.Type;

	public static SwitchSubLevels Create(ISwitchSubLevels? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SwitchSubLevels
		{
			Instance = instance.Value
		};
	}
}
