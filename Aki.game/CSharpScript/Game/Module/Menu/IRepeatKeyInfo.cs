using System;

namespace CSharpScript.Game.Module.Menu;

public interface IRepeatKeyInfo
{
	EInputControllerType InputControllerType { get; set; }

	KeySettingRowData CurrentKeySettingRowData { get; set; }

	KeySettingRowData RepeatKeySettingRowData { get; set; }

	Action<bool>? OnCloseCallback { get; set; }
}
