namespace CSharpScript.Game.LevelGamePlay.ItemInspect;

public class ItemInspectVisiblePointData : IItemInspectVisiblePointData
{
	public int TagId { get; set; }

	public Vector Location { get; set; } = Vector.Create();

	public bool IsChecked { get; set; }
}
