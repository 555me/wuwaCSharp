namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrDeliveryParam : IVillageInfrDeliveryParam
{
	public EVillageInfrSelectType SelectType { get; set; }

	public int SelectId { get; set; }

	public string UiCameraName { get; set; }
}
