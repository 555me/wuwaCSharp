using Aki.TDConfigMgr.Component;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

internal class RouteSplineNode
{
	public int SplineId { get; init; }

	public USplineComponent? Spline { get; init; }

	public IDynamicCameraSpline Option { get; init; }

	public RouteConfig? Config { get; init; }
}
