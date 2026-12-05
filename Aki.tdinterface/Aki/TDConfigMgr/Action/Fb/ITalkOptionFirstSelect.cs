using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionFirstSelect : ITalkOptionPreConditionBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionFirstSelect Instance;

	public override ETalkOptionPreConditionType Type => (ETalkOptionPreConditionType)Instance.Type;

	public static ITalkOptionFirstSelect Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionFirstSelect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionFirstSelect
		{
			Instance = instance.Value
		};
	}
}
