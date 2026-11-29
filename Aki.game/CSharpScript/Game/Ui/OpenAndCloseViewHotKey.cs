using System;

namespace CSharpScript.Game.Ui;

public class OpenAndCloseViewHotKey : IOpenAndCloseViewHotKey
{
	public int ConfigId { get; set; }

	public string ActionName { get; set; }

	public EOpenAndCloseViewInputControllerType InputControllerType { get; set; }

	public EUiViewName ViewName { get; set; }

	public string[] ViewParam { get; set; }

	public bool IsPressTrigger { get; set; }

	public int PressStartTime { get; set; }

	public int PressTriggerTime { get; set; }

	public bool IsReleaseTrigger { get; set; }

	public int ReleaseInvalidTime { get; set; }

	public bool IsPressClose { get; set; }

	public bool IsReleaseClose { get; set; }

	public Func<bool> IsAllowOpenViewByShortcutKey { get; set; }

	public Func<bool> IsAllowCloseViewByShortcutKey { get; set; }

	public Func<string, InputDistributeDefine.EActionType, bool> IsLockShortcutKey { get; set; }

	public Action? OpenViewCallback { get; set; }

	public Action? CloseViewCallback { get; set; }
}
