using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBehaviorDonePopupParam
{
	public int BehaviorId;

	public string TextKey = string.Empty;

	public bool ShowAttrList = true;

	public Action? CloseCallback;
}
