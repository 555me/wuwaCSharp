namespace CSharpScript.Game.LevelGamePlay.ItemInspect;

public interface IItemInspectVisiblePointData
{
	int TagId { get; set; }

	Vector Location { get; set; }

	bool IsChecked { get; set; }
}
