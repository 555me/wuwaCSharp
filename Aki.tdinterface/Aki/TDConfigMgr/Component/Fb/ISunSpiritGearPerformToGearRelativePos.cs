using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISunSpiritGearPerformToGearRelativePos : ISunSpiritGearPerformConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISunSpiritGearPerformToGearRelativePos Instance;

	public override ESunSpiritGearPerformType Type => (ESunSpiritGearPerformType)Instance.Type;

	public static ISunSpiritGearPerformToGearRelativePos Create(Aki.UniverseEditor.Interface.Fbs.Component.ISunSpiritGearPerformToGearRelativePos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISunSpiritGearPerformToGearRelativePos
		{
			Instance = instance.Value
		};
	}
}
