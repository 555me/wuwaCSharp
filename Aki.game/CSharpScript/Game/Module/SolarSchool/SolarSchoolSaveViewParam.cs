using System;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolSaveViewParam
{
	public int ActivityId { get; }

	public ESolarSchoolSaveViewMode Mode { get; }

	public bool ReturnToSettingOnClose { get; }

	public bool CloseAfterSaved { get; }

	public Action? CloseCallback { get; }

	public SolarSchoolSaveViewParam(int activityId, ESolarSchoolSaveViewMode mode, bool returnToSettingOnClose = false, bool closeAfterSaved = false, Action? closeCallback = null)
	{
		ActivityId = activityId;
		Mode = mode;
		ReturnToSettingOnClose = returnToSettingOnClose;
		CloseAfterSaved = closeAfterSaved;
		CloseCallback = closeCallback;
	}
}
