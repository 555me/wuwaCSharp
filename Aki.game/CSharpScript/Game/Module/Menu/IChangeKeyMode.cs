using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu;

public interface IChangeKeyMode
{
	string TitleName { get; set; }

	int DefaultGroupIndex { get; set; }

	IChangeKeyModeGroup[] ChangeKeyModeGroupList { get; set; }

	Action<Dictionary<int, int>>? OnConfirmCallback { get; set; }
}
