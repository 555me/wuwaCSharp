using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IItemVariableBaseT
{
	public EHandInItemType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public IItemVariableBaseT()
	{
		Type = EHandInItemType.ItemIds;
		Var = null;
	}
}
