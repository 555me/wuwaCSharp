using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IVehicleGenerationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IVehicleGenerationType Instance;

	public virtual EVehicleGenerationType Type => (EVehicleGenerationType)Instance.Type;

	public virtual int Id => Instance.Id;

	public virtual int Weight => Instance.Weight;

	public static IVehicleGenerationType Create(Aki.UniverseEditor.Interface.Fbs.Component.IVehicleGenerationType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleGenerationType
		{
			Instance = instance.Value
		};
	}
}
