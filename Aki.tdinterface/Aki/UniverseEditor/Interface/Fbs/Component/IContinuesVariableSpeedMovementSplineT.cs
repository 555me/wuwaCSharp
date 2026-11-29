using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IContinuesVariableSpeedMovementSplineT
{
	public ESplineType Type { get; set; }

	public int TransitionSpeed { get; set; }

	public ITimePathConfigT EntireTimePathConfig { get; set; }

	public EMoveCircleMode CircleMode { get; set; }

	public List<IContinuesVariableSpeedSplinePointT> Points { get; set; }

	public byte NullMask { get; set; }

	public IContinuesVariableSpeedMovementSplineT()
	{
		Type = ESplineType.Common;
		TransitionSpeed = 0;
		EntireTimePathConfig = null;
		CircleMode = EMoveCircleMode.CloseLoop;
		Points = null;
		NullMask = 0;
	}
}
