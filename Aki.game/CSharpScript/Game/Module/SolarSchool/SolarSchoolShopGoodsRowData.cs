using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolShopGoodsRowData
{
	public IReadOnlyList<SolarSchoolShopSlotData> Slots { get; }

	public SolarSchoolShopGoodsRowData(IReadOnlyList<SolarSchoolShopSlotData> slots)
	{
		Slots = slots;
	}
}
