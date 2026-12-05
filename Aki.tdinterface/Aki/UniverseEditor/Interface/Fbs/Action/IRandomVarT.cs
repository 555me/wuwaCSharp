using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRandomVarT
{
	public TVarRefUnion LeftVar { get; set; }

	public TVarRefUnion RightVar { get; set; }

	public TVarRefUnion Result { get; set; }

	public IRandomVarT()
	{
		LeftVar = null;
		RightVar = null;
		Result = null;
	}
}
