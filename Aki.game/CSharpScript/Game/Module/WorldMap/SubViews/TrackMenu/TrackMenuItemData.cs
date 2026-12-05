using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.WorldMap.SubViews.TrackMenu;

public class TrackMenuItemData : ITrackMenuItemData
{
	public string Icon { get; set; }

	public string Title { get; set; }

	public string StateIcon { get; set; }

	public bool IsPlayerSelf { get; set; }

	public MarkItem MarkItem { get; set; }
}
