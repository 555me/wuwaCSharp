using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectLayoutT
{
	public TCircuitConnectLayoutTypeUnion ElementType { get; set; }

	public IVectorInfoT Position { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public ICircuitConnectLayoutT()
	{
		ElementType = null;
		Position = null;
		Rotation = null;
	}
}
