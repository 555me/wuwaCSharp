namespace CSharpScript.Game.Module.WorldMap.SubViews.CommonGamePlay;

public interface IMapMoraleLvItemData
{
	string TitleId { get; set; }

	int Lv { get; set; }

	string? LvColor { get; set; }

	string? BgColor { get; set; }
}
