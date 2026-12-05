using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ISphereTriggerTipShapeT
{
	public ETriggerTipShape Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public ISphereTriggerTipShapeT()
	{
		Type = ETriggerTipShape.Box;
		Center = null;
		Radius = 0;
	}
}
