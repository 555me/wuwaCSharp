using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtConditionInfoT
{
	public int TaskId { get; set; }

	public ICondition2_UnionUnion Condition { get; set; }

	public ICommonBtConditionInfoT()
	{
		TaskId = 0;
		Condition = null;
	}
}
