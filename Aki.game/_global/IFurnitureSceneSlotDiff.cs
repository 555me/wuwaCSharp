public interface IFurnitureSceneSlotDiff
{
	int RootFurnitureToPlace { get; }

	int RootFurnitureToUnPlace { get; }

	int[] SubFurnitureListToPlace { get; }

	int[] SubFurnitureListToUnPlace { get; }
}
