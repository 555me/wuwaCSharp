namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICondition2T
{
	public ECondition Type { get; set; }

	public ICondition2T()
	{
		Type = ECondition.CompareVar;
	}
}
