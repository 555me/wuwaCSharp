public class FavorItemInfo
{
	public int Id { get; set; }

	public EFavorItemStatus Status { get; set; }

	public FavorItemInfo(int id, EFavorItemStatus status)
	{
		Id = id;
		Status = status;
	}
}
