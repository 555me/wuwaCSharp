using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IHollowSphereTriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public int InnerRadius { get; set; }

	public IHollowSphereTriggerShapeT()
	{
		Type = ETriggerShape.Box;
		Center = null;
		Radius = 0;
		InnerRadius = 0;
	}
}
