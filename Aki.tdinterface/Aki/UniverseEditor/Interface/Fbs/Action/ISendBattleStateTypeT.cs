namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendBattleStateTypeT
{
	public ESetBattleStateType Type { get; set; }

	public ISendBattleStateTypeT()
	{
		Type = ESetBattleStateType.SetBattleTag;
	}
}
