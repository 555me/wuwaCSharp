using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAirPassageSplineT
{
	public ESplineType Type { get; set; }

	public string MiddleLineEffect { get; set; }

	public string TailCircleEffect { get; set; }

	public string MiddleCircleEffect { get; set; }

	public string MiddleCircleOverlyingEffect { get; set; }

	public float MiddleCircleSpace { get; set; }

	public float MiddleCircleRadius { get; set; }

	public float MovableRadius { get; set; }

	public float Resistance { get; set; }

	public float SpeedLimit { get; set; }

	public float SprintSpeedLimit { get; set; }

	public List<ICommonSplinePointT> Points { get; set; }

	public IAirPassageSplineT()
	{
		Type = ESplineType.Common;
		MiddleLineEffect = null;
		TailCircleEffect = null;
		MiddleCircleEffect = null;
		MiddleCircleOverlyingEffect = null;
		MiddleCircleSpace = 0f;
		MiddleCircleRadius = 0f;
		MovableRadius = 0f;
		Resistance = 0f;
		SpeedLimit = 0f;
		SprintSpeedLimit = 0f;
		Points = null;
	}
}
