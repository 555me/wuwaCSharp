using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public readonly record struct ConsciousnessRevealBounds(FVectorDouble Center, double Radius)
{
	public double? UnadjustedRadius { get; init; } = null;

	public bool IsValid
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			if (double.IsFinite(Center.X) && double.IsFinite(Center.Y) && double.IsFinite(Center.Z) && double.IsFinite(Radius))
			{
				return Radius >= 0.0;
			}
			return false;
		}
	}
}
