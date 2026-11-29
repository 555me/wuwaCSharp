using UnrealEngine;

public class WhirlpoolChain
{
	public readonly GameplayCueBeamCommonItem Beam;

	private readonly FVectorDouble[] Points = new FVectorDouble[2]
	{
		new FVectorDouble(),
		new FVectorDouble()
	};

	public WhirlpoolChain(GameplayCueBeamCommonItem beam)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Beam = beam;
	}

	public void Tick(Vector bulletLocation, Vector characterLocation, float delta)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Points[0] = new FVectorDouble(bulletLocation.X, bulletLocation.Y, bulletLocation.Z);
		Points[1] = new FVectorDouble(characterLocation.X, characterLocation.Y, characterLocation.Z);
		Beam.Tick(Points, delta);
	}
}
