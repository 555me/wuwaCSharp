namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public interface ITraceWaterResult
{
	bool FoundWater { get; set; }

	float MinWaterHeight { get; set; }

	Vector ImpactPoint { get; set; }

	Vector ImpactNormal { get; set; }
}
