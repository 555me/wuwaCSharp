namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckJigsawInfoConditionT
{
	public ECondition Type { get; set; }

	public TCheckJigsawInfoUnion JigsawCondition { get; set; }

	public ICheckJigsawInfoConditionT()
	{
		Type = ECondition.CompareVar;
		JigsawCondition = null;
	}
}
