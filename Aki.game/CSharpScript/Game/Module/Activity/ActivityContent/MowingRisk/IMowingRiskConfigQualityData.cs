using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingRiskConfigQualityData
{
	EMowingBuffQualityHexColor HexColor { get; set; }

	InventoryDefine.EQuality CfgQualityInfoId { get; set; }

	EMowingBuffIntroduceQualityBackground BackgroundResource { get; set; }
}
