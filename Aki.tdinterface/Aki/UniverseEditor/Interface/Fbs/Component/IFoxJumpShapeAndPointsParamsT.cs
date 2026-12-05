using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFoxJumpShapeAndPointsParamsT
{
	public IBoxTriggerShapeT BoxShape { get; set; }

	public List<IVectorInfoT> PointOffsets { get; set; }

	public IFoxJumpShapeAndPointsParamsT()
	{
		BoxShape = null;
		PointOffsets = null;
	}
}
