using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractPointIconConfigT
{
	public float MaxShowDistance { get; set; }

	public IVectorInfoT Offset { get; set; }

	public IInteractPointIconConfigT()
	{
		MaxShowDistance = 0f;
		Offset = null;
	}
}
