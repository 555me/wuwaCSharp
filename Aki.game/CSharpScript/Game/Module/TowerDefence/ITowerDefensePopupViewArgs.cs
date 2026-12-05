using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefensePopupViewArgs
{
	string TextTitle { get; set; }

	string TextTips { get; set; }

	List<object>? TextTipsArgs { get; set; }

	string TextContent { get; set; }

	Action? ConfirmBack { get; set; }

	Action? CancelBack { get; set; }
}
