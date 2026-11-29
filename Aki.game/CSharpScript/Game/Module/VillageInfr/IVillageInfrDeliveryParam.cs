namespace CSharpScript.Game.Module.VillageInfr;

public interface IVillageInfrDeliveryParam
{
	EVillageInfrSelectType SelectType { get; set; }

	int SelectId { get; set; }

	string UiCameraName { get; set; }
}
