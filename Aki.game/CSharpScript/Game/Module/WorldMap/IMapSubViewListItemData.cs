using System;

namespace CSharpScript.Game.Module.WorldMap;

public interface IMapSubViewListItemData
{
	string LeftTextId { get; set; }

	string? LeftText { get; set; }

	string? RightTextId { get; set; }

	string? RightText { get; set; }

	bool ShowBtnHelp { get; set; }

	Action? OnBtnClickCb { get; set; }

	bool ShowIcon { get; set; }

	bool ShowSprite { get; set; }

	bool ShowScaleIcon { get; set; }

	string? ScaleIconPath { get; set; }
}
