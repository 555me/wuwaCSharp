using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInfrastructureItemDeliveryType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInfrastructureItemDeliveryType Instance;

	public virtual EInfrastructureItemDeliveryType Type => (EInfrastructureItemDeliveryType)Instance.Type;

	public static IInfrastructureItemDeliveryType Create(Aki.UniverseEditor.Interface.Fbs.Action.IInfrastructureItemDeliveryType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryType
		{
			Instance = instance.Value
		};
	}
}
