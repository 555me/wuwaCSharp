using System;

namespace CSharpScript.Game.Module.Menu;

public class ChangeActionInfo : IChangeActionInfo
{
	public EInputControllerType InputControllerType { get; set; }

	public KeySettingRowData KeySettingRowData { get; set; }

	public Action<bool> OnConfirmCallback { get; set; }
}
