using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventChangeToVision : LevelEventBase
{
	public LevelEventChangeToVision(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		ChangePhantom val = (ChangePhantom)(object)((inParams is ChangePhantom) ? inParams : null);
		if (val != null)
		{
			Entity entity = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity;
			entity.GetComponent<CharacterActorComponent>().ClearInput();
			entity.GetComponent<BaseTagComponent>()?.AddTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
			CharacterSkillComponent component = entity.GetComponent<CharacterSkillComponent>();
			if (component != null)
			{
				component.EndOwnerAndFollowSkills();
				component.BeginSkillAsync(val.Id, new SkillParam
				{
					Reason = "LevelEventChangeToVision.ExecuteNew"
				});
			}
		}
	}
}
