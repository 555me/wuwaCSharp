using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IPanelComponentData
{
	string TitleText { get; set; }

	Func<string> GetCountText { get; set; }

	int HelpBtnId { get; set; }

	string TimeText { get; set; }
}
