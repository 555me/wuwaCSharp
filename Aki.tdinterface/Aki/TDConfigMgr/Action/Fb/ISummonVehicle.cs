using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISummonVehicle : ISummonEntityType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISummonVehicle Instance;

	public override ESummonEntityType Type => (ESummonEntityType)Instance.Type;

	public virtual string TemplateId => Instance.TemplateId;

	public virtual int PositionEntityId => Instance.PositionEntityId;

	public static ISummonVehicle Create(Aki.UniverseEditor.Interface.Fbs.Action.ISummonVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISummonVehicle
		{
			Instance = instance.Value
		};
	}
}
