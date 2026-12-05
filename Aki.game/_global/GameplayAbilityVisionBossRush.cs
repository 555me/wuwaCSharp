using System.Collections.Generic;
using Aki.Protocol;
using Aki.Protocol.Summon;

public class GameplayAbilityVisionBossRush : GameplayAbilityVisionMorph
{
	public GameplayAbilityVisionBossRush(CharacterVisionComponent visionComponent)
		: base(visionComponent)
	{
	}

	protected override void PreInit()
	{
		int playerId = CreatureDataComponent.GetPlayerId();
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		VisionEntity = ((playerEntity != null) ? PhantomUtil.GetSummonedEntity((Entity)(object)playerEntity, (ESummonType)4) : null);
		EntityHandle? visionEntity = VisionEntity;
		object obj;
		if (visionEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = visionEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		((CreatureDataComponent)obj)?.SetSummonerId(CreatureDataComponent.GetCreatureDataId());
		EntityComponentPb? obj2 = ((CreatureDataComponent)obj)?.ComponentDataMap.GetValueOrDefault("SummonerComponent");
		int? num;
		if (obj2 == null)
		{
			num = null;
		}
		else
		{
			SummonerComponentPb summonerComponent = obj2.SummonerComponent;
			num = ((summonerComponent != null) ? new int?(summonerComponent.SummonSkillId) : ((int?)null));
		}
		int? num2 = num;
		if (num2.HasValue)
		{
			VisionData = PhantomUtil.GetVisionData(num2.Value);
		}
	}

	protected override void SetVisionEnable(bool enable, EntityHandle? visionEntity = null)
	{
		if (visionEntity == null)
		{
			visionEntity = VisionEntity;
		}
		CreatureController.Instance.SetEntityEnable((Entity?)(object)visionEntity.Entity, enable, "GameplayAbilityVisionBossRush.SetVisionEnable", sync: true);
		EntityHandle? visionEntity2 = VisionEntity;
		object obj;
		if (visionEntity2 == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = visionEntity2.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterFollowComponent>() : null);
		}
		CharacterFollowComponent characterFollowComponent = (CharacterFollowComponent)obj;
		if (enable)
		{
			characterFollowComponent?.SetRelationship(EntityHandle);
		}
		else
		{
			characterFollowComponent?.RemoveFromAttributeHolder();
		}
	}
}
