using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ICombinationTriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public List<TCombinationTriggerShapeUnion> CombinationShapes { get; set; }

	public ICombinationTriggerShapeT()
	{
		Type = ETriggerShape.Box;
		CombinationShapes = null;
	}
}
