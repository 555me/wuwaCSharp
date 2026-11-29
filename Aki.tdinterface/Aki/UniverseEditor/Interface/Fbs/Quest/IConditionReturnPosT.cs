using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IConditionReturnPosT
{
	public IConditionGroupT Condition { get; set; }

	public TFastReturnPosUnion Pos { get; set; }

	public IConditionReturnPosT()
	{
		Condition = null;
		Pos = null;
	}
}
