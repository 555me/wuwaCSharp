using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEventPopupParam
{
	public ESolarSchoolPopupId PopupId;

	public IReadOnlyList<string> MainTitleParams = Array.Empty<string>();

	public IReadOnlyList<string> SubTitleParams = Array.Empty<string>();

	public Action? OnCloseCallback;
}
