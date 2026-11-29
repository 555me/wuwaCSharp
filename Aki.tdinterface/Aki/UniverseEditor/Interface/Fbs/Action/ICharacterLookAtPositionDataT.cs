using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterLookAtPositionDataT
{
	public ECharacterLookAt Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public ICharacterLookAtPositionDataT()
	{
		Type = ECharacterLookAt.Empty;
		Pos = null;
	}
}
