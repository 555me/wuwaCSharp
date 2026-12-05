using System;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonMowingPanelItemData
{
	public bool ScoreItemActive { get; set; }

	public string? ScoreText { get; set; }

	public Action LeftBtnClickCallBack { get; set; }

	public Action RightBtnClickCallBack { get; set; }
}
