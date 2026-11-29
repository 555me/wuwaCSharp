using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionPreConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionPreConditionBase Instance;

	public virtual ETalkOptionPreConditionType Type => (ETalkOptionPreConditionType)Instance.Type;

	public static ITalkOptionPreConditionBase Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionPreConditionBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionPreConditionBase
		{
			Instance = instance.Value
		};
	}
}
