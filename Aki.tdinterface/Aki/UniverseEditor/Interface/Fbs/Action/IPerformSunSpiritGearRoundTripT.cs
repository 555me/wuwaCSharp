namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPerformSunSpiritGearRoundTripT
{
	public ESunSpiritGearRoundTripType PerformType { get; set; }

	public int SunSpiritGearId { get; set; }

	public IPerformSunSpiritGearRoundTripT()
	{
		PerformType = ESunSpiritGearRoundTripType.FlyToGear;
		SunSpiritGearId = 0;
	}
}
