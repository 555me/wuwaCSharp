using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IItemTypeVariableT
{
	public EHandInItemType Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public int ItemType { get; set; }

	public IItemTypeVariableT()
	{
		Type = EHandInItemType.ItemIds;
		Var = null;
		ItemType = 0;
	}
}
