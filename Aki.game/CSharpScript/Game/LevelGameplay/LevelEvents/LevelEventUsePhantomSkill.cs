using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventUsePhantomSkill : LevelEventBase
{
	public LevelEventUsePhantomSkill(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		UsePhantomSkill val = (UsePhantomSkill)(object)((inParams is UsePhantomSkill) ? inParams : null);
		if (val == null || !SceneTeamModel.Instance.IsPhantomTeam)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (val.BlackboardPos != null)
		{
			BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)getCurrentEntity.Entity).Id, val.BlackboardPos.Key, val.BlackboardPos.Value.X.GetValueOrDefault(), val.BlackboardPos.Value.Y.GetValueOrDefault(), val.BlackboardPos.Value.Z.GetValueOrDefault());
		}
		if (val.BlackboardRot != null)
		{
			if (Global.BaseCharacter == null)
			{
				return;
			}
			BlackboardController.Instance.SetRotatorValueByEntity(((ObjectBase)getCurrentEntity.Entity).Id, val.BlackboardRot.Key, val.BlackboardRot.Value.Y.GetValueOrDefault(), val.BlackboardRot.Value.X.GetValueOrDefault(), val.BlackboardRot.Value.Z.GetValueOrDefault());
		}
		((Entity)getCurrentEntity.Entity).GetComponent<BaseTagComponent>().AddTag(GameplayTagUtils.GetTagIdByName(EPhantomSkillTypeExtensions.ToEnumString(val.SkillType)));
	}
}
