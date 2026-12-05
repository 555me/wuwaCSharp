using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

public class AiTeam
{
	public int TeamId;

	public readonly Dictionary<AiController, AiScheduleGroup?> TeamMemberToGroup = new Dictionary<AiController, AiScheduleGroup>();

	public Nullable AiTeamLevel;

	public List<AiTeamAreaNew>? AiTeamAreas;

	public List<AiTeamAttack>? AiTeamAttacks;

	public readonly List<Dictionary<int, int>> AreaCharTypeToPriority = new List<Dictionary<int, int>>();

	private readonly Dictionary<EntityHandle, AiScheduleGroup> TeamScheduleGroups = new Dictionary<EntityHandle, AiScheduleGroup>();

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		if (oldEntityHandle != null && TeamScheduleGroups.TryGetValue(oldEntityHandle, out AiScheduleGroup value))
		{
			TeamScheduleGroups.Remove(oldEntityHandle);
			TeamScheduleGroups[newEntityHandle] = value;
			value.Target = newEntityHandle;
		}
	}

	public void Init(int levelId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		AiConfig.Instance.LoadAiTeamConfigNew(this, levelId);
		EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		foreach (AiTeamAreaNew aiTeamArea in AiTeamAreas)
		{
			AiTeamAreaNew current = aiTeamArea;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			AreaCharTypeToPriority.Add(dictionary);
			int num = 0;
			float[] array = current.CharTypes();
			for (int i = 0; i < array.Length; i++)
			{
				int key = (int)array[i];
				num = (dictionary[key] = num + 1);
			}
		}
	}

	public void Clear()
	{
		TeamMemberToGroup.Clear();
		TeamScheduleGroups.Clear();
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
	}

	public void AddMember(AiController aiController)
	{
		TeamMemberToGroup[aiController] = null;
	}

	public void RemoveMember(AiController ai)
	{
		if (!TeamMemberToGroup.Remove(ai))
		{
			return;
		}
		foreach (KeyValuePair<EntityHandle, AiScheduleGroup> teamScheduleGroup in TeamScheduleGroups)
		{
			teamScheduleGroup.Value.Remove(ai);
		}
	}

	public void Tick()
	{
		ReorganizeGroup();
		foreach (KeyValuePair<EntityHandle, AiScheduleGroup> teamScheduleGroup in TeamScheduleGroups)
		{
			teamScheduleGroup.Value.ScheduleGroup();
		}
	}

	private void ReorganizeGroup()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EntityHandle, AiScheduleGroup> teamScheduleGroup in TeamScheduleGroups)
		{
			teamScheduleGroup.Value.CheckTargetAndRemove();
		}
		foreach (KeyValuePair<AiController, AiScheduleGroup> item in TeamMemberToGroup)
		{
			AiController key = item.Key;
			EntityHandle currentTarget = key.AiHateList.GetCurrentTarget();
			if (currentTarget == null || !currentTarget.Valid)
			{
				TeamMemberToGroup[key] = null;
				continue;
			}
			WorldEntity? entity = currentTarget.Entity;
			BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			if (baseActorComponent == null)
			{
				continue;
			}
			if ((int)baseActorComponent.CreatureData.GetEntityType() != 0)
			{
				BlackboardController.Instance.SetBooleanValueByEntity(((ObjectBase)((EntityComponent)key.CharAiDesignComp).Entity).Id, "TeamAttacker", value: true);
				TeamMemberToGroup[key] = null;
				continue;
			}
			if (!TeamScheduleGroups.TryGetValue(currentTarget, out AiScheduleGroup value))
			{
				value = new AiScheduleGroup(this, currentTarget);
				TeamScheduleGroups[currentTarget] = value;
			}
			value.TryAdd(key);
			TeamMemberToGroup[key] = value;
		}
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (KeyValuePair<EntityHandle, AiScheduleGroup> teamScheduleGroup2 in TeamScheduleGroups)
		{
			if (teamScheduleGroup2.Value.IsEmpty())
			{
				list.Add(teamScheduleGroup2.Key);
			}
		}
		foreach (EntityHandle item2 in list)
		{
			TeamScheduleGroups.Remove(item2);
		}
	}

	public AiAreaMemberData? GetAiTeamAreaMemberData(AiController ai)
	{
		TeamMemberToGroup.TryGetValue(ai, out AiScheduleGroup value);
		return value?.GetMemberData(ai);
	}
}
