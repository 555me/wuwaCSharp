using System.Collections.Generic;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class RoutePoint
{
	public int Id { get; set; }

	public bool IsStart { get; set; }

	public bool IsEnd { get; set; }

	public RouteConfig? Config { get; set; }

	public int ConfigOwnerSplineId { get; set; }

	public List<RouteEdge> Edges { get; set; } = new List<RouteEdge>();
}
