using Aki.Config;

public interface IFurniturePresetGridItemData
{
	Furniture FurnitureConfig { get; set; }

	bool IsLock { get; set; }

	bool IsFinished { get; set; }
}
