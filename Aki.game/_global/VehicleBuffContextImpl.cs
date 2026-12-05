public class VehicleBuffContextImpl : TsVehicleBlueprintFunctionLibrary.IVehicleBuffContext
{
	public int EntityId { get; set; }

	public long BuffId { get; set; }

	public string SkillId { get; set; } = "";
}
