using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IHollowCylinderTriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public IVectorInfoT Center { get; set; }

	public int Radius { get; set; }

	public int Height { get; set; }

	public int InnerRadius { get; set; }

	public IHollowCylinderTriggerShapeT()
	{
		Type = ETriggerShape.Box;
		Center = null;
		Radius = 0;
		Height = 0;
		InnerRadius = 0;
	}
}
