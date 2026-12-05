using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.WorldMap.SubViews.TrackMenu;

public interface ITrackMenuItemData
{
	string Icon { get; set; }

	string Title { get; set; }

	string StateIcon { get; set; }

	bool IsPlayerSelf { get; set; }

	MarkItem MarkItem { get; set; }
}
