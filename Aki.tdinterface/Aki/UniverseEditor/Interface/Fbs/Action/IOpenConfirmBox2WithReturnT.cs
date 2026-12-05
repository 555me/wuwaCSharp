using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenConfirmBox2WithReturnT
{
	public ESystemType Type { get; set; }

	public int Id { get; set; }

	public TVarRefUnion ReturnVar { get; set; }

	public IOpenConfirmBox2WithReturnT()
	{
		Type = ESystemType.Shop;
		Id = 0;
		ReturnVar = null;
	}
}
