using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class ConfigOverrideConditionListener : IClear
{
	public class ConfigOverrideRule : IConfigOverrideRule
	{
		public long OverrideConfigId { get; set; }

		public EConfigOverrideConditionType ConditionType { get; set; }

		public string ConditionString { get; set; }
	}

	private class ConfigOverrideListenerRuntime
	{
		public int ListenerId { get; set; }

		public HashSet<EConfigOverrideConditionType> ConditionTypes { get; set; }

		public long? CurrentOverrideConfigId { get; set; }

		public List<IConfigOverrideRule> ConfigOverrides { get; set; }

		public Action Callback { get; set; }
	}

	public class ConfigOverrideListenerRegistration
	{
		public int ListenerId { get; set; }
	}

	private readonly Dictionary<int, ConfigOverrideListenerRuntime> listenerMap = new Dictionary<int, ConfigOverrideListenerRuntime>();

	private int listenerIdGenerator;

	private readonly Dictionary<EConfigOverrideConditionType, int> conditionListenerCountMap = new Dictionary<EConfigOverrideConditionType, int>();

	public IConfigOverrideRule ResolveOverrideConfigRule(List<IConfigOverrideRule> configOverrides)
	{
		if (configOverrides == null || configOverrides.Count == 0)
		{
			return null;
		}
		foreach (IConfigOverrideRule configOverride in configOverrides)
		{
			if (EvaluateOverrideCondition(configOverride))
			{
				return configOverride;
			}
		}
		return null;
	}

	public long? GetCurrentConfigId(int listenerId)
	{
		if (listenerMap.TryGetValue(listenerId, out ConfigOverrideListenerRuntime value))
		{
			return value.CurrentOverrideConfigId;
		}
		return null;
	}

	public ConfigOverrideListenerRegistration AddListener(List<IConfigOverrideRule> configOverrides, Action callback, bool triggerOnRegister, long currentOverrideConfigId)
	{
		if (configOverrides == null || configOverrides.Count == 0)
		{
			return null;
		}
		HashSet<EConfigOverrideConditionType> hashSet = new HashSet<EConfigOverrideConditionType>();
		foreach (IConfigOverrideRule configOverride in configOverrides)
		{
			hashSet.Add(configOverride.ConditionType);
		}
		foreach (EConfigOverrideConditionType item in hashSet)
		{
			RegisterConditionListener(item);
		}
		int num = ++listenerIdGenerator;
		ConfigOverrideListenerRuntime configOverrideListenerRuntime = new ConfigOverrideListenerRuntime
		{
			ListenerId = num,
			ConditionTypes = hashSet,
			CurrentOverrideConfigId = currentOverrideConfigId,
			ConfigOverrides = new List<IConfigOverrideRule>(configOverrides),
			Callback = callback
		};
		listenerMap[num] = configOverrideListenerRuntime;
		if (triggerOnRegister)
		{
			callback?.Invoke();
		}
		return new ConfigOverrideListenerRegistration
		{
			ListenerId = configOverrideListenerRuntime.ListenerId
		};
	}

	public ConfigOverrideListenerRegistration RemoveListener(int listenerId)
	{
		if (!listenerMap.TryGetValue(listenerId, out ConfigOverrideListenerRuntime value))
		{
			return null;
		}
		listenerMap.Remove(listenerId);
		foreach (EConfigOverrideConditionType conditionType in value.ConditionTypes)
		{
			UnregisterConditionListener(conditionType);
		}
		return new ConfigOverrideListenerRegistration
		{
			ListenerId = value.ListenerId
		};
	}

	public void Clear()
	{
		listenerMap.Clear();
		foreach (KeyValuePair<EConfigOverrideConditionType, int> item in conditionListenerCountMap)
		{
			if (item.Value > 0)
			{
				UnregisterConditionEvent(item.Key);
			}
		}
		conditionListenerCountMap.Clear();
	}

	public bool ClearObject()
	{
		return true;
	}

	private bool EvaluateOverrideCondition(IConfigOverrideRule overrideRule)
	{
		if (overrideRule.ConditionType == EConfigOverrideConditionType.FormationRoleHasTag)
		{
			string[] array = overrideRule.ConditionString.Split('#');
			if (array.Length < 2)
			{
				return false;
			}
			if (int.Parse(array[0]) != 1)
			{
				return false;
			}
			string tagName = array[1];
			return CheckFormationRoleHasTag(tagName);
		}
		return false;
	}

	private bool CheckFormationRoleHasTag(string tagName)
	{
		List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities();
		int i = 0;
		for (int count = teamEntities.Count; i < count; i++)
		{
			WorldEntity? entity = teamEntities[i].Entity;
			BaseTagComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
			int tagIdByName = GameplayTagUtils.GetTagIdByName(tagName);
			if (obj != null && obj.HasTag(tagIdByName))
			{
				return true;
			}
		}
		return false;
	}

	private void RegisterConditionListener(EConfigOverrideConditionType conditionType)
	{
		conditionListenerCountMap.TryGetValue(conditionType, out var value);
		if (!conditionListenerCountMap.ContainsKey(conditionType))
		{
			value = 0;
		}
		if (value == 0)
		{
			RegisterConditionEvent(conditionType);
		}
		conditionListenerCountMap[conditionType] = value + 1;
	}

	private void RegisterConditionEvent(EConfigOverrideConditionType conditionType)
	{
		if (conditionType == EConfigOverrideConditionType.FormationRoleHasTag)
		{
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationConditionChanged);
		}
	}

	private void UnregisterConditionListener(EConfigOverrideConditionType conditionType)
	{
		if (conditionListenerCountMap.TryGetValue(conditionType, out var value) && value > 0)
		{
			int num = value - 1;
			conditionListenerCountMap[conditionType] = num;
			if (num == 0)
			{
				UnregisterConditionEvent(conditionType);
			}
		}
	}

	private void UnregisterConditionEvent(EConfigOverrideConditionType conditionType)
	{
		if (conditionType == EConfigOverrideConditionType.FormationRoleHasTag)
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationConditionChanged);
		}
	}

	private void OnFormationConditionChanged()
	{
		DispatchFormationListeners();
	}

	private void DispatchFormationListeners()
	{
		foreach (KeyValuePair<int, ConfigOverrideListenerRuntime> item in listenerMap)
		{
			if (item.Value.ConditionTypes.Contains(EConfigOverrideConditionType.FormationRoleHasTag))
			{
				DispatchListeners(new List<int> { item.Key });
			}
		}
	}

	private void DispatchListeners(List<int> listenerIds)
	{
		foreach (int listenerId in listenerIds)
		{
			if (listenerMap.TryGetValue(listenerId, out ConfigOverrideListenerRuntime value))
			{
				long? num = ResolveOverrideConfigRule(value.ConfigOverrides)?.OverrideConfigId;
				if (num != value.CurrentOverrideConfigId)
				{
					value.CurrentOverrideConfigId = num;
					value.Callback?.Invoke();
				}
			}
		}
	}
}
