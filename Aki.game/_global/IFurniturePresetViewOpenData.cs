using System;

public interface IFurniturePresetViewOpenData
{
	FurnitureAreaData AreaData { get; }

	Action<FurnitureAreaData> OnApplyDelegate { get; }
}
