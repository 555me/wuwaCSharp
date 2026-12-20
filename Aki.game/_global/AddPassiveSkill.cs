using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class AddPassiveSkill(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected long[] SkillIds = Array.Empty<long>();

	private List<long> TeamCreatureDataIds = new List<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0)
		{
			SkillIds = Array.Empty<long>();
			return;
		}
		string[] array = extraEffectParameters_[0].Split('#');
		SkillIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			SkillIds[i] = long.Parse(array[i]);
		}
	}

	public override void OnCreated()
	{
		UpdateTeamListenAndApply(learn: true);
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		UpdateTeamListenAndApply(learn: false);
	}

	private void UpdateTeamListenAndApply(bool learn)
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent obj = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		if (obj != null && obj.IsTeamBuffComponent())
		{
			if (learn)
			{
				TeamCreatureDataIds = new List<long>();
				EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
				SceneTeamModel instance = SceneTeamModel.Instance;
				if (instance != null && instance.IsTeamReady)
				{
					OnChangeTeam();
				}
				return;
			}
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
			foreach (long teamCreatureDataId in TeamCreatureDataIds)
			{
				ApplyPassiveSkillsByCreatureDataId(teamCreatureDataId, learn: false);
			}
			TeamCreatureDataIds = new List<long>();
		}
		else
		{
			Entity? exactOwnerEntity2 = ExactOwnerEntity;
			CharacterPassiveSkillComponent skillComp = ((exactOwnerEntity2 != null) ? exactOwnerEntity2.CheckGetComponent<CharacterPassiveSkillComponent>() : null);
			ApplyPassiveSkills(skillComp, learn);
		}
	}

	private void ApplyPassiveSkills(CharacterPassiveSkillComponent? skillComp, bool learn)
	{
		if (skillComp == null || !((EntityComponent)skillComp).Valid)
		{
			return;
		}
		if (learn && Buff == null)
		{
			Log.Instance.Warn((ELogModule)113, (ELogAuthor)103, "没有Buff不能加被动技能", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long[] skillIds = SkillIds;
		foreach (long skillId in skillIds)
		{
			if (learn)
			{
				skillComp.LearnPassiveSkill(skillId, new AddPassiveSkillParam
				{
					NeedBroadcast = true,
					PreMessageId = Buff.MessageId,
					CombatMessageId = Buff.MessageId.Value,
					InstigatorId = (Buff?.InstigatorId).GetValueOrDefault()
				});
			}
			else
			{
				skillComp.ForgetPassiveSkill(skillId, needBroadcast: true);
			}
		}
	}

	private void OnChangeTeam()
	{
		List<EntityHandle> obj = SceneTeamModel.Instance?.GetTeamEntities() ?? new List<EntityHandle>();
		List<long> list = obj.ConvertAll((EntityHandle handle) => handle.CreatureDataId);
		foreach (EntityHandle item in obj)
		{
			if (!TeamCreatureDataIds.Contains(item.CreatureDataId))
			{
				WorldEntity? entity = item.Entity;
				CharacterPassiveSkillComponent skillComp = ((entity != null) ? ((Entity)entity).CheckGetComponent<CharacterPassiveSkillComponent>() : null);
				ApplyPassiveSkills(skillComp, learn: true);
			}
		}
		foreach (long teamCreatureDataId in TeamCreatureDataIds)
		{
			if (!list.Contains(teamCreatureDataId))
			{
				ApplyPassiveSkillsByCreatureDataId(teamCreatureDataId, learn: false);
			}
		}
		TeamCreatureDataIds = list;
	}

	private void ApplyPassiveSkillsByCreatureDataId(long creatureDataId, bool learn)
	{
		WorldEntity? worldEntity = CreatureModel.Instance?.GetEntity(creatureDataId)?.Entity;
		CharacterPassiveSkillComponent skillComp = ((worldEntity != null) ? ((Entity)worldEntity).CheckGetComponent<CharacterPassiveSkillComponent>() : null);
		ApplyPassiveSkills(skillComp, learn);
	}

	public override string GetDebugEffectString()
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		BaseBuffComponent obj = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null);
		return ((obj != null && obj.IsTeamBuffComponent()) ? "编队buff" : "非编队buff") + "添加被动技能" + string.Join(",", SkillIds);
	}
}
