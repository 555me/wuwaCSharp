using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IShowcaseDeliveryReward
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IShowcaseDeliveryReward Instance;

	public virtual int AchievedDollCount => Instance.AchievedDollCount;

	public virtual int DropId => Instance.DropId;

	public static IShowcaseDeliveryReward Create(Aki.UniverseEditor.Interface.Fbs.Component.IShowcaseDeliveryReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowcaseDeliveryReward
		{
			Instance = instance.Value
		};
	}
}
