using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IItemIdVariableT
{
	public EHandInItemType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public int ItemId { get; set; }

	public IItemIdVariableT()
	{
		Type = EHandInItemType.ItemIds;
		Var = null;
		ItemId = 0;
	}
}
