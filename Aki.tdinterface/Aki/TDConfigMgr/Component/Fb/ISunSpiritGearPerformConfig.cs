using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISunSpiritGearPerformConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISunSpiritGearPerformConfig Instance;

	public virtual ESunSpiritGearPerformType Type => (ESunSpiritGearPerformType)Instance.Type;

	public static ISunSpiritGearPerformConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ISunSpiritGearPerformConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISunSpiritGearPerformConfig
		{
			Instance = instance.Value
		};
	}
}
