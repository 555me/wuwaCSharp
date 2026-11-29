namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallConditionBaseT
{
	public ERecallConditionType Type { get; set; }

	public ERecallOperation Operation { get; set; }

	public IRecallConditionBaseT()
	{
		Type = ERecallConditionType.ByEntityType;
		Operation = ERecallOperation.Include;
	}
}
