namespace CSharpScript.Game.Module.Cook;

public interface ICookItemData
{
	ECookListType MainType { get; set; }

	int ItemId { get; set; }

	bool IsNew { get; set; }

	int Quality { get; set; }

	bool IsUnLock { get; set; }
}
