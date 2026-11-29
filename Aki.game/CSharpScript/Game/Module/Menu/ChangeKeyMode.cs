using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Menu;

public class ChangeKeyMode : IChangeKeyMode
{
	public string TitleName { get; set; } = "";

	public int DefaultGroupIndex { get; set; }

	public IChangeKeyModeGroup[] ChangeKeyModeGroupList { get; set; } = new IChangeKeyModeGroup[0];

	public Action<Dictionary<int, int>>? OnConfirmCallback { get; set; }
}
