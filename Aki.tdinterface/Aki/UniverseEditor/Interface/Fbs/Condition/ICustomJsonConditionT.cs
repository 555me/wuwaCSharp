namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICustomJsonConditionT
{
	public ECondition Type { get; set; }

	public string Name { get; set; }

	public string JsonString { get; set; }

	public ICustomJsonConditionT()
	{
		Type = ECondition.CompareVar;
		Name = null;
		JsonString = null;
	}
}
