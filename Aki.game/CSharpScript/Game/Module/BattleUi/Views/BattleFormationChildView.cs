namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleFormationChildView : BattleEntityChildView
{
	protected SceneTeamItem? FormationInstance;

	protected override void OnActivate()
	{
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(GetEntityId().Value, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.EntityId
		});
		FormationInstance = teamItem;
	}

	protected override void OnDeactivate()
	{
		FormationInstance = null;
	}

	public SceneTeamItem? GetFormationInstance()
	{
		return FormationInstance;
	}

	public override bool IsValid()
	{
		if (!base.IsValid())
		{
			return false;
		}
		return FormationInstance != null;
	}
}
