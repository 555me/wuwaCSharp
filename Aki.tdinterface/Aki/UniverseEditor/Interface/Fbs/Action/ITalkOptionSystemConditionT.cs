namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionSystemConditionT
{
	public ETalkOptionPreConditionType Type { get; set; }

	public ITalkOptionConditionSolarSchoolT System { get; set; }

	public bool HideWhenUnmet { get; set; }

	public bool HideConditionTextWhenUnmet { get; set; }

	public string TidReplaceTextWhenUnmet { get; set; }

	public byte NullMask { get; set; }

	public ITalkOptionSystemConditionT()
	{
		Type = ETalkOptionPreConditionType.PreOption;
		System = null;
		HideWhenUnmet = false;
		HideConditionTextWhenUnmet = false;
		TidReplaceTextWhenUnmet = null;
		NullMask = 0;
	}
}
