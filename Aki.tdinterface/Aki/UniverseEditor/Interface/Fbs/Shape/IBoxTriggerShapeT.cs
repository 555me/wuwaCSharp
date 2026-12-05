using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IBoxTriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public IVectorInfoT Size { get; set; }

	public IVectorInfoT Rotator { get; set; }

	public IBoxTriggerShapeT()
	{
		Type = ETriggerShape.Box;
		Center = null;
		Size = null;
		Rotator = null;
	}
}
