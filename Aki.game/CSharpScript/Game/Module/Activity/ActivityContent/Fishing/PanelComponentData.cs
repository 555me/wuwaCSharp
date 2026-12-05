using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class PanelComponentData : IPanelComponentData
{
	public string TitleText { get; set; } = "";

	public Func<string> GetCountText { get; set; }

	public int HelpBtnId { get; set; }

	public string TimeText { get; set; } = "";
}
