using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICommonEventVarValueChangeT
{
	public ECommonEventType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public ICommonEventVarValueChangeT()
	{
		Type = ECommonEventType.VarValueChange;
		Var = null;
	}
}
