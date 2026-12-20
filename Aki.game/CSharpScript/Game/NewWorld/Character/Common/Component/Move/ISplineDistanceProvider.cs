namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public interface ISplineDistanceProvider
{
	bool TryGetSplineDistance(int splineId, out double distance);
}
