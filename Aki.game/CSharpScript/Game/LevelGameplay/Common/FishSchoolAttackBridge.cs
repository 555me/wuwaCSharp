using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common;

internal static class FishSchoolAttackBridge
{
	public static void OnCharUseSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		if (!isAutonomousProxy)
		{
			return;
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return;
		}
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		if (component == null || !component.IsRole())
		{
			return;
		}
		Skill skill = val.GetComponent<BaseSkillComponent>()?.GetSkill(skillId);
		if (skill == null)
		{
			return;
		}
		AActor val2 = val.GetComponent<BaseActorComponent>()?.Owner;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			return;
		}
		foreach (ESkillGenre skillGenre in skill.SkillGenres)
		{
			if ((skillGenre <= ESkillGenre.极限闪避反击5 || skillGenre == ESkillGenre.战斗幻象技9) ? true : false)
			{
				AKuroNiagaraFishSimulation.NotifyPlayerAttackFromActor(val2, 0);
				break;
			}
		}
	}
}
