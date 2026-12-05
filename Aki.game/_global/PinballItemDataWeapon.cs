public class PinballItemDataWeapon : IPinballItemDataWeapon
{
	public EPinballItemType Type { get; set; }

	public int Id { get; set; }

	public int IncId { get; set; }

	public bool? IsUnavailable { get; set; }

	public int? RoleId { get; set; }

	public bool? IsLocked { get; set; }

	public bool? NeedReduceBtn { get; set; }

	public bool? IsRecommendedWeapon { get; set; }
}
