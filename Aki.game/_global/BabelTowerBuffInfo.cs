public class BabelTowerBuffInfo : IBabelTowerBuffInfo
{
	public int Id { get; set; }

	public EBabelTowerBuffState State { get; set; }

	public int? LevelId { get; set; }

	public bool IsRecommend { get; set; }
}
