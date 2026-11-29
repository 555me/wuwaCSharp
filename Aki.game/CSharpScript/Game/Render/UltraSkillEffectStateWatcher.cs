using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;

namespace CSharpScript.Game.Render;

public class UltraSkillEffectStateWatcher
{
	private readonly Dictionary<int, BaseTagComponent.TTagSwitchedCallback> UltraSkillTagCallbacks = new Dictionary<int, BaseTagComponent.TTagSwitchedCallback>();

	private readonly HashSet<int> UltraSkillEntityIds = new HashSet<int>();

	private bool Initialized;

	private static int UltraSkillTagId => GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"];

	public void Init()
	{
		if (!Initialized)
		{
			Initialized = true;
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
			EventSystem.Instance.Add(EEventName.OnSequenceCameraStatus, (Delegate)new Action<bool, string>(OnSequenceCameraStatus));
			RefreshUltraSkillListeners();
		}
	}

	public void Clear()
	{
		if (!Initialized)
		{
			return;
		}
		Initialized = false;
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		EventSystem.Instance.Remove(EEventName.OnSequenceCameraStatus, (Delegate)new Action<bool, string>(OnSequenceCameraStatus));
		foreach (int item in new List<int>(UltraSkillTagCallbacks.Keys))
		{
			UnregisterUltraSkillListener(item);
		}
		UltraSkillTagCallbacks.Clear();
		UltraSkillEntityIds.Clear();
	}

	private void OnUpdateSceneTeam()
	{
		RefreshUltraSkillListeners();
	}

	private void OnSequenceCameraStatus(bool status, string cameraName)
	{
		if (status || cameraName != "MainCamera")
		{
			return;
		}
		foreach (int ultraSkillEntityId in UltraSkillEntityIds)
		{
			EffectSystem.Instance.SetEntityUltraSkillState(ultraSkillEntityId, inUltraSkill: false);
		}
		UltraSkillEntityIds.Clear();
	}

	private void RefreshUltraSkillListeners()
	{
		SceneTeamModel instance = SceneTeamModel.Instance;
		if (instance == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SceneTeamItem teamItem in instance.GetTeamItems())
		{
			EntityHandle entityHandle = teamItem.EntityHandle;
			if (teamItem.IsMyRole() && entityHandle != null)
			{
				hashSet.Add(entityHandle.Id);
			}
		}
		foreach (int item in new List<int>(UltraSkillTagCallbacks.Keys))
		{
			if (!hashSet.Contains(item))
			{
				UnregisterUltraSkillListener(item);
			}
		}
		foreach (int item2 in hashSet)
		{
			if (!UltraSkillTagCallbacks.ContainsKey(item2))
			{
				RegisterUltraSkillListener(item2);
			}
		}
	}

	private void RegisterUltraSkillListener(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		RoleTagComponent roleTagComponent = ((val != null) ? val.GetComponent<RoleTagComponent>() : null);
		if (roleTagComponent != null)
		{
			roleTagComponent.AddTagAddOrRemoveListener(UltraSkillTagId, Callback);
			UltraSkillTagCallbacks[entityId] = Callback;
			if (roleTagComponent.HasTag(UltraSkillTagId))
			{
				UltraSkillEntityIds.Add(entityId);
			}
			EffectSystem.Instance.SetEntityUltraSkillState(entityId, roleTagComponent.HasTag(UltraSkillTagId));
		}
		void Callback(int tagId, bool tagExist)
		{
			if (tagId == UltraSkillTagId)
			{
				if (tagExist)
				{
					UltraSkillEntityIds.Add(entityId);
				}
				else
				{
					UltraSkillEntityIds.Remove(entityId);
				}
				EffectSystem.Instance.SetEntityUltraSkillState(entityId, tagExist);
			}
		}
	}

	private void UnregisterUltraSkillListener(int entityId)
	{
		if (UltraSkillTagCallbacks.TryGetValue(entityId, out BaseTagComponent.TTagSwitchedCallback value))
		{
			UltraSkillTagCallbacks.Remove(entityId);
			UltraSkillEntityIds.Remove(entityId);
			Entity val = EntitySystem.Instance.Get(entityId);
			if (val != null)
			{
				val.GetComponent<RoleTagComponent>()?.RemoveTagAddOrRemoveListener(UltraSkillTagId, value);
			}
			EffectSystem.Instance.SetEntityUltraSkillState(entityId, inUltraSkill: false);
		}
	}
}
