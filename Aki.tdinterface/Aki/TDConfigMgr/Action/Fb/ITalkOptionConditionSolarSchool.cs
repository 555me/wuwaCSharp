using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionConditionSolarSchool : ITalkOptionConditionSystemConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionConditionSolarSchool Instance;

	public override ETalkOptionConditionSystem Type => (ETalkOptionConditionSystem)Instance.Type;

	public virtual int ConditionGroupId => Instance.ConditionGroupId;

	public static ITalkOptionConditionSolarSchool Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionConditionSolarSchool? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionConditionSolarSchool
		{
			Instance = instance.Value
		};
	}
}
