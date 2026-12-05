using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityBatchRefreshComponentT
{
	public bool Disabled { get; set; }

	public IConditionGroupT StartCondition { get; set; }

	public IConditionGroupT EndCondition { get; set; }

	public TEntityBatchRefreshUnion EntityBatchRefresh { get; set; }

	public byte NullMask { get; set; }

	public IEntityBatchRefreshComponentT()
	{
		Disabled = false;
		StartCondition = null;
		EndCondition = null;
		EntityBatchRefresh = null;
		NullMask = 0;
	}
}
