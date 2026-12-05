namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionFirstSelectT
{
	public ETalkOptionPreConditionType Type { get; set; }

	public ITalkOptionFirstSelectT()
	{
		Type = ETalkOptionPreConditionType.PreOption;
	}
}
