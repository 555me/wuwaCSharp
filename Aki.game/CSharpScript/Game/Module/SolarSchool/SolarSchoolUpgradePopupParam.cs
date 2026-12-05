using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolUpgradePopupParam
{
	public List<SolarSchoolAttrRankUpInfo> AttrList = new List<SolarSchoolAttrRankUpInfo>();

	public Action? CloseCallback;
}
