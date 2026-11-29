namespace CSharpScript.Game.Utils;

public class CatapultToTargetResult
{
	public float Time1;

	public readonly Vector StartPoint = Vector.Create();

	public readonly Vector MiddlePoint = Vector.Create();

	public readonly Vector EndPoint = Vector.Create();

	public float GravityMagnitude;

	public readonly Rotator EndRotator = Rotator.Create();

	public readonly Vector GravityDirect = Vector.Create();
}
