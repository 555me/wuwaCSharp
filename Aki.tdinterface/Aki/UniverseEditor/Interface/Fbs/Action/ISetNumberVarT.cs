using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetNumberVarT
{
	public string Name { get; set; }

	public TVarValueUnion Value { get; set; }

	public ISetNumberVarT()
	{
		Name = null;
		Value = null;
	}
}
