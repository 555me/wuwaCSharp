using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMotorSlideSplineT
{
	public ESplineType Type { get; set; }

	public float RangeRadius { get; set; }

	public List<IMotorSlideSplinePointT> Points { get; set; }

	public IMotorSlideSplineT()
	{
		Type = ESplineType.Common;
		RangeRadius = 0f;
		Points = null;
	}
}
