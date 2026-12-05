namespace Aki.TDConfigMgr.Action;

public class ITalkOptionSystemCondition_SetValue
{
	public ETalkOptionPreConditionType Type;

	public ITalkOptionConditionSolarSchool System;

	public bool? HideWhenUnmet;

	public bool? HideConditionTextWhenUnmet;

	public string? TidReplaceTextWhenUnmet;
}
