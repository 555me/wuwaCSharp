using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleControlType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleControlType Instance;

	public virtual EVehicleControlType Type => (EVehicleControlType)Instance.Type;

	public static IVehicleControlType Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleControlType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleControlType
		{
			Instance = instance.Value
		};
	}
}
