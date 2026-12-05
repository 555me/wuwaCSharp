using System;
using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public interface INavigateIconItemData
{
	int Id { get; set; }

	string? IconId { get; set; }

	string? IconPath { get; set; }

	Action<int, MarkItem?> ClickCallback { get; set; }

	MarkItem? MarkItem { get; set; }
}
