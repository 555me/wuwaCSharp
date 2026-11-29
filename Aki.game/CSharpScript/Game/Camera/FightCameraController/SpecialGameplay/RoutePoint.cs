using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.DynamicCamera;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class RoutePoint
{
	public int Id { get; set; }

	public bool IsStart { get; set; }

	public bool IsEnd { get; set; }

	public BP_DynamicCameraRoute_C? ConfigOwner { get; set; }

	public List<RouteEdge> Edges { get; set; } = new List<RouteEdge>();
}
