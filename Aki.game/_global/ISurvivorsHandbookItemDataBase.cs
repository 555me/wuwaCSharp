public interface ISurvivorsHandbookItemDataBase
{
	int Id { get; }

	bool? LockState { get; }

	bool? IsNew { get; set; }
}
