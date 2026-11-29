using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IVehicleGenerateByVehicleEntityTemplate : IVehicleGenerationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IVehicleGenerateByVehicleEntityTemplate Instance;

	public override EVehicleGenerationType Type => (EVehicleGenerationType)Instance.Type;

	public override int Id => Instance.Id;

	public override int Weight => Instance.Weight;

	public static IVehicleGenerateByVehicleEntityTemplate Create(Aki.UniverseEditor.Interface.Fbs.Component.IVehicleGenerateByVehicleEntityTemplate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleGenerateByVehicleEntityTemplate
		{
			Instance = instance.Value
		};
	}
}
