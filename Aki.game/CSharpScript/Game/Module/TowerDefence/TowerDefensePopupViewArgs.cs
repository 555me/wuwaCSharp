using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePopupViewArgs : ITowerDefensePopupViewArgs
{
	public string TextTitle { get; set; }

	public string TextTips { get; set; }

	public List<object>? TextTipsArgs { get; set; }

	public string TextContent { get; set; }

	public Action? ConfirmBack { get; set; }

	public Action? CancelBack { get; set; }
}
