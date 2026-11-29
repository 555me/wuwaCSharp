namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityGroupFailureArbitraryStateT
{
	public EEntityGroupFailureCondition Type { get; set; }

	public string State { get; set; }

	public IEntityGroupFailureArbitraryStateT()
	{
		Type = EEntityGroupFailureCondition.SequentialState;
		State = null;
	}
}
