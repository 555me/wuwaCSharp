using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IBoxTriggerTipShapeT
{
	public ETriggerTipShape Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public IVectorInfoT Size { get; set; }

	public IVectorInfoT Rotator { get; set; }

	public IBoxTriggerTipShapeT()
	{
		Type = ETriggerTipShape.Box;
		Center = null;
		Size = null;
		Rotator = null;
	}
}
