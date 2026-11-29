using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PerformSunSpiritGearRoundTrip : ActionParams
{
	private IPerformSunSpiritGearRoundTrip Instance;

	public virtual ESunSpiritGearRoundTripType PerformType => (ESunSpiritGearRoundTripType)Instance.PerformType;

	public virtual int SunSpiritGearId => Instance.SunSpiritGearId;

	public static PerformSunSpiritGearRoundTrip Create(IPerformSunSpiritGearRoundTrip? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PerformSunSpiritGearRoundTrip
		{
			Instance = instance.Value
		};
	}
}
