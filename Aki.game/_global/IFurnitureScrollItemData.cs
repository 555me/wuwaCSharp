using Aki.Config;

public interface IFurnitureScrollItemData
{
	Furniture FurnitureConfig { get; }

	bool RedDotShowState { get; }

	bool IsSelected { get; }

	int LeftCount { get; }

	bool IsLock { get; }

	bool IsCheck { get; }
}
