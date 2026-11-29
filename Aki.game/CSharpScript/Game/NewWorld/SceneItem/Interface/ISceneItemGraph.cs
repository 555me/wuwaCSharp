using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.SceneItem.Interface;

public interface ISceneItemGraph
{
	void DebugDraw(int debugLevel);

	Vector? GetNodeLocation(int nodeId);

	int? GetNodeIdAtLocation(Vector location, double radius);

	List<int> GetNeighborNodeIds(int nodeId);

	(int, int)? GetCurrentEdge(Vector location);

	double? GetNearestNodeDistSquared(Vector location);
}
