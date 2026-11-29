using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyPrefabT
{
	public TVarRefUnion VarName { get; set; }

	public IDestroyPrefabT()
	{
		VarName = null;
	}
}
