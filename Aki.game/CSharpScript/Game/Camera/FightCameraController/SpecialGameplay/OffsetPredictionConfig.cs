using System.Collections.Generic;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class OffsetPredictionConfig
{
	public double PredictionTimeSec { get; init; } = 0.6;

	public double PredictionOffsetMaxForwardCm { get; init; } = 150.0;

	public double PredictionOffsetMaxRightCm { get; init; } = 150.0;

	public double PredictionOffsetMaxUpCm { get; init; } = 150.0;

	public double MotionConfirmSec { get; init; } = 0.15;

	public double PredictionResponseSec { get; init; } = 1.0;

	public double InputPredictionDistanceCm { get; init; } = 240.0;

	public double FocusInfluence { get; init; } = 0.5;

	public double PredictionSearchRangeCm { get; init; } = 2000.0;

	public List<int> PoiTagIds { get; init; } = new List<int>();

	public double MotionWeightScale { get; init; } = 1.0;

	public double VelocityWeightScale { get; init; } = 1.0;

	public double ThreatWeightScale { get; init; } = 1.0;

	public double PoiWeightScale { get; init; } = 1.0;

	public double RouteWeightScale { get; init; } = 0.5;

	public double RouteEndWeightScale { get; init; } = 0.5;
}
