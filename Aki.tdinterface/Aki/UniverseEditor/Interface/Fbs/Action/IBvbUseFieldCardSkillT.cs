namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbUseFieldCardSkillT
{
	public EBvbPlayerOperationType Type { get; set; }

	public IBvbUseFieldCardSkillT()
	{
		Type = EBvbPlayerOperationType.BvbDeploy;
	}
}
