using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IVehicleGenerateByVehicleTeamTemplate : IVehicleGenerationType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IVehicleGenerateByVehicleTeamTemplate Instance;

	public override EVehicleGenerationType Type => (EVehicleGenerationType)Instance.Type;

	public override int Id => Instance.Id;

	public override int Weight => Instance.Weight;

	public static IVehicleGenerateByVehicleTeamTemplate Create(Aki.UniverseEditor.Interface.Fbs.Component.IVehicleGenerateByVehicleTeamTemplate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleGenerateByVehicleTeamTemplate
		{
			Instance = instance.Value
		};
	}
}
