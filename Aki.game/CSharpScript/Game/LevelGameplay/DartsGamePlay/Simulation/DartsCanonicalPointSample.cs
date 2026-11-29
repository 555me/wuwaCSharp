namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public readonly struct DartsCanonicalPointSample(DartsBoardLocal boardLocal, EDartsRadialBand radialBand)
{
	public DartsBoardLocal BoardLocal { get; } = boardLocal;

	public EDartsRadialBand RadialBand { get; } = radialBand;
}
