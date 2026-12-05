public class BabelTowerBuffItemData : IBabelTowerBuffItemData
{
	public int Id { get; set; }

	public bool IsDeTerm { get; set; }

	public bool CanClick { get; set; }

	public bool? ShowStar { get; set; }

	public bool? IsNecessary { get; set; }

	public bool? IsLock { get; set; }

	public bool? IsSelect { get; set; }

	public int? GroupId { get; set; }
}
