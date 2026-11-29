public class RecommendQualityItemData : IRecommendQualityItemData
{
	public EGameQualitySettingLevel Quality { get; set; }

	public string Name { get; set; } = "";

	public bool IsRecommend { get; set; }

	public string Bg { get; set; } = "";
}
