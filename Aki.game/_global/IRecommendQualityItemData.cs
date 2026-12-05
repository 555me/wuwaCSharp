public interface IRecommendQualityItemData
{
	EGameQualitySettingLevel Quality { get; set; }

	string Name { get; set; }

	bool IsRecommend { get; set; }

	string Bg { get; set; }
}
