using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskConfigQualityData : IMowingRiskConfigQualityData
{
	public EMowingBuffQualityHexColor HexColor { get; set; }

	public InventoryDefine.EQuality CfgQualityInfoId { get; set; }

	public EMowingBuffIntroduceQualityBackground BackgroundResource { get; set; }
}
