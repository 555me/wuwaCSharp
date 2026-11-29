public interface ICooperationHandler
{
	bool Trigger(SceneTeamItem goDownRole, SceneTeamItem goBattleRole, ICooperationParams? @params = null);

	void Clear();
}
