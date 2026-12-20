using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.DynamicCamera;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class CameraRouteGraph
{
	public List<RoutePoint> Points = new List<RoutePoint>();

	public List<RouteEdge> Edges = new List<RouteEdge>();

	public readonly List<int> SplineIds = new List<int>();

	public int SplineHolderId;

	public BP_DynamicCameraFollowConfig_C? InitialFollowConfig;

	public BP_DynamicCameraOffsetPrediction_C? PredictionConfig;

	public bool IsValid
	{
		get
		{
			if (Edges.Count > 0 && InitialFollowConfig != null)
			{
				return PredictionConfig != null;
			}
			return false;
		}
	}
}
