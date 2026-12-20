namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class RouteLocation
{
	internal double Score;

	internal bool HasProjection;

	public RouteEdge Edge { get; internal set; }

	public float InputKey { get; internal set; }

	public float Distance { get; internal set; }

	public float Ratio => Distance / Edge.Length;

	public int Direction { get; internal set; } = 1;

	public double Deviation { get; internal set; }

	public Vector Position { get; } = Vector.Create();

	public Vector Tangent { get; } = Vector.Create();
}
