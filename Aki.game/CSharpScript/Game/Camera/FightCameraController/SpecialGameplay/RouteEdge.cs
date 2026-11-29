using System;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class RouteEdge
{
	public int Id { get; set; }

	public RoutePoint StartPoint { get; set; }

	public RoutePoint EndPoint { get; set; }

	public USplineComponent Spline { get; set; }

	public float Length { get; set; }

	public float ArrivalRatio { get; set; }

	public float BoundaryHysteresis { get; set; } = 0.1f;

	public float ReturnRatio => Math.Max(0f, ArrivalRatio - BoundaryHysteresis);
}
