using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ISphereTriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public ISphereTriggerShapeT()
	{
		Type = ETriggerShape.Box;
		Center = null;
		Radius = 0;
	}
}
