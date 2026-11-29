namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class TraceWaterResult : ITraceWaterResult
{
	public bool FoundWater { get; set; }

	public float MinWaterHeight { get; set; }

	public Vector ImpactPoint { get; set; }

	public Vector ImpactNormal { get; set; }
}
