namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnablePlayerAiControlT
{
	public EPlayerAiControlType Type { get; set; }

	public int BehaviorTree { get; set; }

	public IEnablePlayerAiControlT()
	{
		Type = EPlayerAiControlType.Enable;
		BehaviorTree = 0;
	}
}
