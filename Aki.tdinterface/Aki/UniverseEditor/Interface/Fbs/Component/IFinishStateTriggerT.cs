using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFinishStateTriggerT
{
	public bool IsSilenceEntities { get; set; }

	public IEntityGroupConditionT GroupCondition { get; set; }

	public IFinishStateTriggerT()
	{
		IsSilenceEntities = false;
		GroupCondition = null;
	}
}
