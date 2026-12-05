namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityGroupFailureConditionT
{
	public EEntityGroupFailureCondition Type { get; set; }

	public IEntityGroupFailureConditionT()
	{
		Type = EEntityGroupFailureCondition.SequentialState;
	}
}
