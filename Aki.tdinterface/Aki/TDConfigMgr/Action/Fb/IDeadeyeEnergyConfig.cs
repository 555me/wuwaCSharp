using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDeadeyeEnergyConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDeadeyeEnergyConfig Instance;

	public virtual int MaxEnergy => Instance.MaxEnergy;

	public virtual int BulletConsumption => Instance.BulletConsumption;

	public virtual int TimeConsumption => Instance.TimeConsumption;

	public static IDeadeyeEnergyConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IDeadeyeEnergyConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDeadeyeEnergyConfig
		{
			Instance = instance.Value
		};
	}
}
