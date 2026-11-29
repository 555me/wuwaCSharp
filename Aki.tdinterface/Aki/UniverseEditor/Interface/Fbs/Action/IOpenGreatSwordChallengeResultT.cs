using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenGreatSwordChallengeResultT
{
	public ESystemType Type { get; set; }

	public int Id { get; set; }

	public TVarRefUnion ReturnVar { get; set; }

	public IOpenGreatSwordChallengeResultT()
	{
		Type = ESystemType.Shop;
		Id = 0;
		ReturnVar = null;
	}
}
