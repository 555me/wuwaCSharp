using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICreatePrefabT
{
	public int PosEntityId { get; set; }

	public TPrefabConfigUnion Config { get; set; }

	public TVarRefUnion VarName { get; set; }

	public ICreatePrefabT()
	{
		PosEntityId = 0;
		Config = null;
		VarName = null;
	}
}
