using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IContinuesVariableSpeedSplinePointT
{
	public IVectorInfoT Position { get; set; }

	public IVectorInfoT ArriveTangent { get; set; }

	public IVectorInfoT LeaveTangent { get; set; }

	public ESplineLine LineType { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public ITimePathConfigT IntervalTimePathConfig { get; set; }

	public List<IConditionActionT> ConditionActions { get; set; }

	public float KeepSpeed { get; set; }

	public byte NullMask { get; set; }

	public IContinuesVariableSpeedSplinePointT()
	{
		Position = null;
		ArriveTangent = null;
		LeaveTangent = null;
		LineType = ESplineLine.Linear;
		Rotation = null;
		IntervalTimePathConfig = null;
		ConditionActions = null;
		KeepSpeed = 0f;
		NullMask = 0;
	}
}
