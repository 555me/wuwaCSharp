using System;

namespace CSharpScript.Game.Module.WorldMap;

public class MapSubViewListItemData : IMapSubViewListItemData
{
	public string LeftTextId { get; set; }

	public string? LeftText { get; set; }

	public string? RightTextId { get; set; }

	public string? RightText { get; set; }

	public bool ShowBtnHelp { get; set; }

	public Action? OnBtnClickCb { get; set; }

	public bool ShowIcon { get; set; }

	public bool ShowSprite { get; set; }

	public bool ShowScaleIcon { get; set; }

	public string? ScaleIconPath { get; set; }
}
