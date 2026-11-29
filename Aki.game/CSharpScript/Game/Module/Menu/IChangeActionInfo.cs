using System;

namespace CSharpScript.Game.Module.Menu;

public interface IChangeActionInfo
{
	EInputControllerType InputControllerType { get; set; }

	KeySettingRowData KeySettingRowData { get; set; }

	Action<bool> OnConfirmCallback { get; set; }
}
