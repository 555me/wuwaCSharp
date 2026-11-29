namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingRiskInstanceRecommendData
{
	string TextId { get; set; }

	string[] TextArgs { get; set; }

	int RecommendLevel { get; set; }
}
