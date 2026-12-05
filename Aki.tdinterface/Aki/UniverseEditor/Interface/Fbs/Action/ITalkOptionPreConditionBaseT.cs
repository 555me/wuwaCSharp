namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionPreConditionBaseT
{
	public ETalkOptionPreConditionType Type { get; set; }

	public ITalkOptionPreConditionBaseT()
	{
		Type = ETalkOptionPreConditionType.PreOption;
	}
}
