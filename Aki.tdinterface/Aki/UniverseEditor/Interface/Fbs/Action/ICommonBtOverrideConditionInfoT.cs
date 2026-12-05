using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonBtOverrideConditionInfoT
{
	public ECommonBtPlaceholderTargetType Type { get; set; }

	public ICondition2_UnionUnion Condition { get; set; }

	public ICommonBtOverrideConditionInfoT()
	{
		Type = ECommonBtPlaceholderTargetType.Action;
		Condition = null;
	}
}
