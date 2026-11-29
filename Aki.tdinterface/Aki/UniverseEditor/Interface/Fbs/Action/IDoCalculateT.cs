using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDoCalculateT
{
	public TVarValueUnion Var1 { get; set; }

	public string Op { get; set; }

	public TVarValueUnion Var2 { get; set; }

	public string Result { get; set; }

	public IDoCalculateT()
	{
		Var1 = null;
		Op = null;
		Var2 = null;
		Result = null;
	}
}
