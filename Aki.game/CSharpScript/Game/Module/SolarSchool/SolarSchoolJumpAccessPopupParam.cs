using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolJumpAccessPopupParam
{
	public List<SolarSchoolJumpAccessItemData> DataList = new List<SolarSchoolJumpAccessItemData>();

	public string TitleId = string.Empty;

	public string TipsId = string.Empty;

	public Action? CloseCallback;
}
