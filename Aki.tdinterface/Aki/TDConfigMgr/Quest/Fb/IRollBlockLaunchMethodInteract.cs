using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRollBlockLaunchMethodInteract : IRollBlockStartupMethodBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRollBlockLaunchMethodInteract Instance;

	public override ERollBlockLaunchMethod Type => (ERollBlockLaunchMethod)Instance.Type;

	public virtual int TargetId => Instance.TargetId;

	public static IRollBlockLaunchMethodInteract Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRollBlockLaunchMethodInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRollBlockLaunchMethodInteract
		{
			Instance = instance.Value
		};
	}
}
