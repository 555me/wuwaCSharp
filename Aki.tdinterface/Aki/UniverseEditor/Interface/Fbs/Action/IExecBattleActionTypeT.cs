namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExecBattleActionTypeT
{
	public EExecBattleActionType Type { get; set; }

	public IExecBattleActionTypeT()
	{
		Type = EExecBattleActionType.SetBattleTags;
	}
}
