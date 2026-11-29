using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBuildPopupParam
{
	public string TipsKey = string.Empty;

	public object?[] TipsArgs = Array.Empty<object>();

	public string IconPath = string.Empty;

	public Action? OnConfirm;

	public Action? CloseCallback;
}
