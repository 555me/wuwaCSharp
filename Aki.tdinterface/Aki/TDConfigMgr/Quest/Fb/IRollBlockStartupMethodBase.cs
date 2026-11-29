using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRollBlockStartupMethodBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRollBlockStartupMethodBase Instance;

	public virtual ERollBlockLaunchMethod Type => (ERollBlockLaunchMethod)Instance.Type;

	public static IRollBlockStartupMethodBase Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRollBlockStartupMethodBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRollBlockStartupMethodBase
		{
			Instance = instance.Value
		};
	}
}
