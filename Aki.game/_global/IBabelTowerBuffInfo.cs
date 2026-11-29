public interface IBabelTowerBuffInfo
{
	int Id { get; set; }

	EBabelTowerBuffState State { get; set; }

	int? LevelId { get; set; }

	bool IsRecommend { get; set; }
}
