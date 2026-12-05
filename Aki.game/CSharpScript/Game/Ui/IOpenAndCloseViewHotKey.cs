using System;

namespace CSharpScript.Game.Ui;

public interface IOpenAndCloseViewHotKey
{
	int ConfigId { get; set; }

	string ActionName { get; set; }

	EOpenAndCloseViewInputControllerType InputControllerType { get; set; }

	EUiViewName ViewName { get; set; }

	string[] ViewParam { get; set; }

	bool IsPressTrigger { get; set; }

	int PressStartTime { get; set; }

	int PressTriggerTime { get; set; }

	bool IsReleaseTrigger { get; set; }

	int ReleaseInvalidTime { get; set; }

	bool IsPressClose { get; set; }

	bool IsReleaseClose { get; set; }

	Func<bool> IsAllowOpenViewByShortcutKey { get; set; }

	Func<bool> IsAllowCloseViewByShortcutKey { get; set; }

	Func<string, InputDistributeDefine.EActionType, bool> IsLockShortcutKey { get; set; }

	Action? OpenViewCallback { get; set; }

	Action? CloseViewCallback { get; set; }
}
