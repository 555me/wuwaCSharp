using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolUnlockItemPopupParam : ConditionGroupData
{
	public Action? CloseCallback;

	public SolarSchoolUnlockItemPopupParam(int conditionGroupId, List<IActivityConditionData> dataList, string? titleId, Action? closeCallback)
		: base(conditionGroupId, dataList, titleId)
	{
		CloseCallback = closeCallback;
	}
}
