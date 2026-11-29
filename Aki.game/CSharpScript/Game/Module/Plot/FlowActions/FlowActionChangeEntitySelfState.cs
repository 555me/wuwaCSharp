using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionChangeEntitySelfState : FlowActionBase
{
	protected override void OnExecute()
	{
		ActionParams val = ActionInfo.Params;
		int tagIdByName = GameplayTagUtils.GetTagIdByName(((ChangeSelfEntityState)((val is ChangeSelfEntityState) ? val : null)).EntityState);
		EGeneralContextType? type = Context.Context.Type;
		if (type.HasValue)
		{
			int? num;
			switch (type.GetValueOrDefault())
			{
			default:
				return;
			case EGeneralContextType.Entity:
				num = (Context.Context as EntityContext)?.EntityId;
				break;
			case EGeneralContextType.Trigger:
				num = (Context.Context as TriggerContext)?.TriggerEntityId;
				break;
			}
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(num.GetValueOrDefault());
			if (entityById != null && entityById.IsInit)
			{
				LevelGeneralCommons.PrechangeStateTag(CreatureModel.Instance.GetPbDataIdByEntity(entityById), tagIdByName, "ShowInPlotSequence");
			}
		}
	}
}
