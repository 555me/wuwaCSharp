using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInfrastructureItemDeliveryRoadBuild : IInfrastructureItemDeliveryType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInfrastructureItemDeliveryRoadBuild Instance;

	public override EInfrastructureItemDeliveryType Type => (EInfrastructureItemDeliveryType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IInfrastructureItemDeliveryRoadBuild Create(Aki.UniverseEditor.Interface.Fbs.Action.IInfrastructureItemDeliveryRoadBuild? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInfrastructureItemDeliveryRoadBuild
		{
			Instance = instance.Value
		};
	}
}
