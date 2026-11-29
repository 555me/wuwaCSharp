using System;

public class FurniturePresetViewOpenData : IFurniturePresetViewOpenData
{
	public FurnitureAreaData AreaData { get; set; }

	public Action<FurnitureAreaData> OnApplyDelegate { get; set; }
}
