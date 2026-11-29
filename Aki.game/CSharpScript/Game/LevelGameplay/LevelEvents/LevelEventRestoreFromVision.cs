using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventRestoreFromVision : LevelEventBase
{
	public LevelEventRestoreFromVision(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (!(inParams is RestorePhantom))
		{
			return;
		}
		Entity entity = ((EntityComponent)Global.BaseCharacter.CharacterActorComponent).Entity;
		CharacterSkillComponent characterSkillComponent = ((entity != null) ? entity.GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent == null || entity == null)
		{
			return;
		}
		List<int> list = entity.GetComponent<CharacterFollowComponent>()?.AttributeSharerIds;
		if (list == null)
		{
			return;
		}
		foreach (int item in list)
		{
			Entity val = EntitySystem.Instance.Get(item);
			if (val != null)
			{
				val.GetComponent<BaseTagComponent>()?.AddTag(GameplayTagDefine.EGameplayTagId["幻象.变身.正常结束"]);
				return;
			}
		}
		characterSkillComponent.EndOwnerAndFollowSkills();
	}
}
