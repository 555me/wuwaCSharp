namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IAirCurrentDataT
{
	public EAreaFunctionType Type { get; set; }

	public float ExitEffectHeight { get; set; }

	public float EffectiveHeight { get; set; }

	public float FallTeleportHeight { get; set; }

	public int FallTeleportTransitionConfigId { get; set; }

	public float TopTeleportHeight { get; set; }

	public IMotorAirCurrentConfigT Motor { get; set; }

	public ICharacterAirCurrentConfigT Character { get; set; }

	public byte NullMask { get; set; }

	public IAirCurrentDataT()
	{
		Type = EAreaFunctionType.AirCurrent;
		ExitEffectHeight = 0f;
		EffectiveHeight = 0f;
		FallTeleportHeight = 0f;
		FallTeleportTransitionConfigId = 0;
		TopTeleportHeight = 0f;
		Motor = null;
		Character = null;
		NullMask = 0;
	}
}
