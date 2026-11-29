using Aki.Config;

public interface IFurnitureHandBookItemData
{
	Furniture FurnitureConfig { get; set; }

	bool IsLock { get; set; }

	bool RedDotVisible { get; set; }
}
