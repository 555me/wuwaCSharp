using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Audio;

public class RoleVolumeMapInfo
{
	public List<int> TeamEntityIdList = new List<int>();

	public Dictionary<int, RoleVolumeInfo> RoleVolumeMap = new Dictionary<int, RoleVolumeInfo>();

	public int CurrentPlayEntityId;

	public int LastPlayEntityId = -1;

	private readonly PriorityQueue<RoleVolumeInfo> TempQueue = new PriorityQueue<RoleVolumeInfo>((Comparison<RoleVolumeInfo>)RoleVolumeInfo.Compare);

	public void OnUpdateTeam()
	{
		MaintainCurrentList();
		MaintainMapData();
		LastPlayEntityId = -1;
	}

	public void UpdateVolume()
	{
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (Empty() || characterActorComponent == null)
		{
			return;
		}
		EEventVolumePriority eEventVolumePriority = EEventVolumePriority.Mute;
		List<int> list = new List<int>();
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities())
		{
			WorldEntity? entity = teamEntity.Entity;
			CharacterActorComponent characterActorComponent2 = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			int id = teamEntity.Id;
			if (characterActorComponent2 != null && RoleVolumeMap.ContainsKey(id))
			{
				RoleVolumeInfo roleVolumeInfo = RoleVolumeMap[id];
				RoleModel instance = RoleModel.Instance;
				double value;
				if (instance == null || !instance.GetRoleBackgroundMusicEnabled(roleVolumeInfo.RoleId))
				{
					value = RoleAudioVolumeInfo.MaxDistanceSquared;
				}
				else
				{
					value = ((id == ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id) ? 0.0 : Vector.DistSquared(characterActorComponent.ActorLocationProxy, characterActorComponent2.ActorLocationProxy));
				}
				roleVolumeInfo.UpdateDistSquared(value);
				if (eEventVolumePriority < roleVolumeInfo.Priority)
				{
					eEventVolumePriority = roleVolumeInfo.Priority;
					list.Clear();
					list.Add(id);
				}
				else if (eEventVolumePriority == roleVolumeInfo.Priority)
				{
					list.Add(id);
				}
			}
		}
		if (list.Count == 0 || eEventVolumePriority == EEventVolumePriority.Mute)
		{
			CurrentPlayEntityId = 0;
		}
		else if (list.Count == 1)
		{
			CurrentPlayEntityId = list[0];
		}
		else if (list.Count > 1)
		{
			TempQueue.Clear();
			foreach (int item in list)
			{
				TempQueue.Push(RoleVolumeMap[item]);
			}
			CurrentPlayEntityId = TempQueue.Top?.EntityId ?? 0;
		}
		if (LastPlayEntityId == CurrentPlayEntityId)
		{
			return;
		}
		foreach (KeyValuePair<int, RoleVolumeInfo> item2 in RoleVolumeMap)
		{
			item2.Value.SetPlayEvent(item2.Key == CurrentPlayEntityId);
		}
		LastPlayEntityId = CurrentPlayEntityId;
	}

	public void MaintainCurrentList()
	{
		TeamEntityIdList.Clear();
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities())
		{
			WorldEntity? entity = teamEntity.Entity;
			CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
			if (characterActorComponent != null)
			{
				TeamEntityIdList.Add(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
			}
		}
	}

	public void MaintainMapData()
	{
		if (RoleVolumeMap.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int key in RoleVolumeMap.Keys)
		{
			if (!TeamEntityIdList.Contains(key))
			{
				list.Add(key);
			}
		}
		foreach (int item in list)
		{
			RoleVolumeMap.Remove(item);
		}
	}

	public void AddEvent(int entityId, int roleId, int handle, string eventName, AActor owner)
	{
		EventVolumeInfo info = new EventVolumeInfo(handle, eventName, owner);
		GetRoleVolumeInfo(entityId, roleId).AddEvent(handle, info);
		UpdateVolume();
	}

	public void RemoveEvent(int entityId, int handle)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		if (RoleVolumeMap.ContainsKey(entityId))
		{
			RoleVolumeMap[entityId].RemoveEvent(handle);
		}
		if (!RoleVolumeMap.ContainsKey(entityId) || !RoleVolumeMap[entityId].Empty())
		{
			return;
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (RoleVolumeMap.ContainsKey(entityId) && RoleVolumeMap[entityId].Empty())
			{
				RoleVolumeMap.Remove(entityId);
				if (CurrentPlayEntityId == entityId)
				{
					LastPlayEntityId = -1;
				}
			}
		}), (float)RoleAudioVolumeInfo.DelayTime, (Stat)null, (string)null, true, 1f);
	}

	private RoleVolumeInfo GetRoleVolumeInfo(int entityId, int roleId)
	{
		if (!RoleVolumeMap.ContainsKey(entityId))
		{
			RoleVolumeMap[entityId] = new RoleVolumeInfo(roleId, entityId);
		}
		return RoleVolumeMap[entityId];
	}

	public bool Empty()
	{
		if (RoleVolumeMap.Count == 0)
		{
			return true;
		}
		foreach (KeyValuePair<int, RoleVolumeInfo> item in RoleVolumeMap)
		{
			if (!item.Value.Empty())
			{
				return false;
			}
		}
		return true;
	}
}
