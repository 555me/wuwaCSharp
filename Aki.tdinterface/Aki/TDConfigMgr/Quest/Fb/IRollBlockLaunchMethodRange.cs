using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRollBlockLaunchMethodRange : IRollBlockStartupMethodBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRollBlockLaunchMethodRange Instance;

	public override ERollBlockLaunchMethod Type => (ERollBlockLaunchMethod)Instance.Type;

	public virtual int TargetId => Instance.TargetId;

	public static IRollBlockLaunchMethodRange Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRollBlockLaunchMethodRange? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRollBlockLaunchMethodRange
		{
			Instance = instance.Value
		};
	}
}
