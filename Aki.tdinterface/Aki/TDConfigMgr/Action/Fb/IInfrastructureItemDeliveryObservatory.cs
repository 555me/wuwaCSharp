using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInfrastructureItemDeliveryObservatory : IInfrastructureItemDeliveryType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInfrastructureItemDeliveryObservatory Instance;

	public override EInfrastructureItemDeliveryType Type => (EInfrastructureItemDeliveryType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IInfrastructureItemDeliveryObservatory Create(Aki.UniverseEditor.Interface.Fbs.Action.IInfrastructureItemDeliveryObservatory? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryObservatory
		{
			Instance = instance.Value
		};
	}
}
