using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDestroySummonedVehicle : IDestroySummonedEntitiesType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDestroySummonedVehicle Instance;

	public override ESummonEntityType Type => (ESummonEntityType)Instance.Type;

	public override string TemplateId => Instance.TemplateId;

	public static IDestroySummonedVehicle Create(Aki.UniverseEditor.Interface.Fbs.Action.IDestroySummonedVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDestroySummonedVehicle
		{
			Instance = instance.Value
		};
	}
}
