using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

[Model(0)]
public class MotionModel : ModelBase
{
	public enum EMotionState
	{
		Lock,
		CanUnlock,
		Unlock
	}

	private readonly Dictionary<int, HashSet<int>> CurrentUnlockMotionsMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, HashSet<int>> CurrentCanUnlockMotionMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, HashSet<int>> CurrentLockMotionMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, Dictionary<int, Dictionary<int, List<int>>>> RoleFavorConditionMap = new Dictionary<int, Dictionary<int, Dictionary<int, List<int>>>>();

	private static MotionModel? _Instance;

	public static MotionModel Instance => _Instance;

	public void OnMotionUnlock(int roleId, int motionId)
	{
		ClearRoleMapMotion(roleId, motionId);
		TryAddUnLockMotion(roleId, motionId);
		EventSystem.Instance.Emit(EEventName.UpdateRoleFavorData, roleId);
		EventSystem.Instance.Emit(EEventName.UnLockRoleFavorItem, roleId, motionId);
	}

	public void OnNewMotionCanUnlock(int roleId, int motionId)
	{
		ClearRoleMapMotion(roleId, motionId);
		TryAddCanUnLockMotion(roleId, motionId);
	}

	public void OnRoleMotionActive(RoleMotionActiveNotify message)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		RoleMotion roleMotionInfo = message.RoleMotionInfo;
		if (roleMotionInfo == null || roleMotionInfo.MotionIds == null)
		{
			return;
		}
		foreach (FavorItem motionId in roleMotionInfo.MotionIds)
		{
			ClearRoleMapMotion(roleMotionInfo.RoleId, motionId.Id);
			if ((int)motionId.Status == 0)
			{
				TryAddLockMotion(roleMotionInfo.RoleId, motionId.Id);
			}
			else if ((int)motionId.Status == 2)
			{
				TryAddUnLockMotion(roleMotionInfo.RoleId, motionId.Id);
			}
			else if ((int)motionId.Status == 1)
			{
				TryAddCanUnLockMotion(roleMotionInfo.RoleId, motionId.Id);
			}
		}
	}

	public void OnGetAllRoleMotionInfo(RoleMotionListNotify message)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		CurrentUnlockMotionsMap.Clear();
		CurrentLockMotionMap.Clear();
		CurrentCanUnlockMotionMap.Clear();
		foreach (RoleMotion motion in message.MotionList)
		{
			if (motion.MotionIds == null)
			{
				continue;
			}
			foreach (FavorItem motionId in motion.MotionIds)
			{
				ClearRoleMapMotion(motion.RoleId, motionId.Id);
				if ((int)motionId.Status == 0)
				{
					TryAddLockMotion(motion.RoleId, motionId.Id);
				}
				else if ((int)motionId.Status == 2)
				{
					TryAddUnLockMotion(motion.RoleId, motionId.Id);
				}
				else if ((int)motionId.Status == 1)
				{
					TryAddCanUnLockMotion(motion.RoleId, motionId.Id);
				}
			}
		}
		foreach (KeyValuePair<int, ConditionInfo> item in message.RoleConditionInfoMap)
		{
			int key = item.Key;
			UpdateCondition(key, item.Value);
		}
	}

	public void OnMotionFinishCondition(RoleMotionFinishConditionNotify message)
	{
		foreach (KeyValuePair<int, ConditionInfo> item in message.RoleConditionInfoMap)
		{
			int key = item.Key;
			UpdateCondition(key, item.Value);
		}
	}

	public EMotionState GetRoleMotionState(int roleId, int motionId)
	{
		if (CurrentUnlockMotionsMap.TryGetValue(roleId, out HashSet<int> value) && value.Contains(motionId))
		{
			return EMotionState.Unlock;
		}
		if (CurrentLockMotionMap.TryGetValue(roleId, out value) && value.Contains(motionId))
		{
			return EMotionState.Lock;
		}
		if (CurrentCanUnlockMotionMap.TryGetValue(roleId, out value) && value.Contains(motionId))
		{
			return EMotionState.CanUnlock;
		}
		return EMotionState.Lock;
	}

	public bool IsCondtionFinish(int roleId, int id, int conditionId)
	{
		if (!RoleFavorConditionMap.TryGetValue(roleId, out Dictionary<int, Dictionary<int, List<int>>> value))
		{
			return false;
		}
		if (!value.TryGetValue(0, out var value2))
		{
			return false;
		}
		if (!value2.TryGetValue(id, out var value3))
		{
			return false;
		}
		int count = value3.Count;
		for (int i = 0; i < count; i++)
		{
			if (value3[i] == conditionId)
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateCondition(int roleId, ConditionInfo conditionInfo)
	{
		if (!RoleFavorConditionMap.TryGetValue(roleId, out Dictionary<int, Dictionary<int, List<int>>> value))
		{
			value = new Dictionary<int, Dictionary<int, List<int>>>();
		}
		foreach (KeyValuePair<int, ConditionItem> item2 in conditionInfo.FinishConditionMap)
		{
			int key = item2.Key;
			MapField<int, ItemFinishList> itemFinishMap = item2.Value.ItemFinishMap;
			if (!value.TryGetValue(key, out var value2))
			{
				value2 = new Dictionary<int, List<int>>();
			}
			foreach (KeyValuePair<int, ItemFinishList> item3 in itemFinishMap)
			{
				int key2 = item3.Key;
				RepeatedField<int> conditionIdList = item3.Value.ConditionIdList;
				if (!value2.TryGetValue(key2, out var value3))
				{
					value3 = new List<int>();
				}
				int count = conditionIdList.Count;
				for (int i = 0; i < count; i++)
				{
					int item = conditionIdList[i];
					value3.Add(item);
				}
				value2[key2] = value3;
			}
			value[key] = value2;
		}
		RoleFavorConditionMap[roleId] = value;
	}

	private void ClearRoleMapMotion(int roleId, int motionId)
	{
		if (CurrentUnlockMotionsMap.TryGetValue(roleId, out HashSet<int> value))
		{
			value.Remove(motionId);
		}
		if (CurrentLockMotionMap.TryGetValue(roleId, out HashSet<int> value2))
		{
			value2.Remove(motionId);
		}
		if (CurrentCanUnlockMotionMap.TryGetValue(roleId, out HashSet<int> value3))
		{
			value3.Remove(motionId);
		}
	}

	private void TryAddUnLockMotion(int roleId, int motionId)
	{
		if (CurrentUnlockMotionsMap.TryGetValue(roleId, out HashSet<int> value))
		{
			value.Add(motionId);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.Add(motionId);
		CurrentUnlockMotionsMap[roleId] = hashSet;
	}

	private void TryAddCanUnLockMotion(int roleId, int motionId)
	{
		if (CurrentCanUnlockMotionMap.TryGetValue(roleId, out HashSet<int> value))
		{
			value.Add(motionId);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.Add(motionId);
		CurrentCanUnlockMotionMap[roleId] = hashSet;
	}

	private void TryAddLockMotion(int roleId, int motionId)
	{
		if (CurrentLockMotionMap.TryGetValue(roleId, out HashSet<int> value))
		{
			value.Add(motionId);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.Add(motionId);
		CurrentLockMotionMap[roleId] = hashSet;
	}

	public bool IfRoleMotionCanUnlock(int roleId)
	{
		if (CurrentCanUnlockMotionMap.TryGetValue(roleId, out HashSet<int> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	public static MotionModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MotionModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MotionModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
