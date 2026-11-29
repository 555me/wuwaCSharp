namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerIsControlledByAiT
{
	public ECondition Type { get; set; }

	public bool IsControlledByAi { get; set; }

	public ICheckPlayerIsControlledByAiT()
	{
		Type = ECondition.CompareVar;
		IsControlledByAi = false;
	}
}
