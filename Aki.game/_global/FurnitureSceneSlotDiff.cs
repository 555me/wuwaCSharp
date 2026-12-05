public class FurnitureSceneSlotDiff : IFurnitureSceneSlotDiff
{
	public int RootFurnitureToPlace { get; set; }

	public int RootFurnitureToUnPlace { get; set; }

	public int[] SubFurnitureListToPlace { get; set; }

	public int[] SubFurnitureListToUnPlace { get; set; }
}
