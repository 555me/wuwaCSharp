namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingRiskNewBasicBuffTipsData
{
	bool IsGolden { get; set; }

	string NameTextId { get; set; }

	string NameHexColor { get; set; }

	string IconPath { get; set; }

	string DescriptionTextId { get; set; }

	string[] DescriptionArgs { get; set; }

	string QualityTexPath { get; set; }

	string QualityFlowPath { get; set; }
}
