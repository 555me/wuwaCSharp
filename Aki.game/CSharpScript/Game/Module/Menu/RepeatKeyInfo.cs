using System;

namespace CSharpScript.Game.Module.Menu;

public class RepeatKeyInfo : IRepeatKeyInfo
{
	public EInputControllerType InputControllerType { get; set; }

	public KeySettingRowData CurrentKeySettingRowData { get; set; }

	public KeySettingRowData RepeatKeySettingRowData { get; set; }

	public Action<bool>? OnCloseCallback { get; set; }
}
