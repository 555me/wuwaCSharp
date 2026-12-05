using System;
using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class NavigateIconItemData : INavigateIconItemData
{
	public int Id { get; set; }

	public string? IconId { get; set; }

	public string? IconPath { get; set; }

	public Action<int, MarkItem?> ClickCallback { get; set; }

	public MarkItem? MarkItem { get; set; }
}
