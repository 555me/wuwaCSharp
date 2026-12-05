using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionConditionSystemConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionConditionSystemConfigBase Instance;

	public virtual ETalkOptionConditionSystem Type => (ETalkOptionConditionSystem)Instance.Type;

	public static ITalkOptionConditionSystemConfigBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionConditionSystemConfigBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionConditionSystemConfigBase
		{
			Instance = instance.Value
		};
	}
}
