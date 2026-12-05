namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum ISendBattleStateType_Union : byte
{
	NONE,
	ISendBattleStateType,
	INotifyMonsterPerception,
	ISetBattleTag,
	INotifyMonsterPlayStandbyTags
}
