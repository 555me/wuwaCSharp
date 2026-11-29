using System;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RoleUi;

public class BattleTeamDungeonContext
{
	private const int LIMIT_COUNT_FULL_LENGTH = 3;

	private int? InstanceDungeonIdInternal;

	private bool MultiEntryFlag;

	public int? InstanceDungeonId => InstanceDungeonIdInternal;

	public bool IsMultiEntry => MultiEntryFlag;

	public bool IsMultiInstanceDungeon
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Invalid comparison between Unknown and I4
			Nullable dungeonConfig = GetDungeonConfig();
			if (!dungeonConfig.HasValue)
			{
				return MultiEntryFlag;
			}
			InstanceDungeon value = dungeonConfig.Value;
			if ((int)value.OnlineType != 1)
			{
				return MultiEntryFlag;
			}
			return false;
		}
	}

	public bool HasAnyLimit
	{
		get
		{
			if (!HasLimitRole && !HasLimitCount && !HasLimitElement)
			{
				return HasLimitExtra;
			}
			return true;
		}
	}

	public bool HasLimitRole
	{
		get
		{
			int[] currentLimitRoleIdList = CurrentLimitRoleIdList;
			if (currentLimitRoleIdList != null)
			{
				return currentLimitRoleIdList.Length != 0;
			}
			return false;
		}
	}

	public bool HasLimitCount
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable fightFormation = GetFightFormation();
			if (!fightFormation.HasValue)
			{
				return false;
			}
			FightFormation value = fightFormation.Value;
			int limitCountLength = value.LimitCountLength;
			if (limitCountLength != 3)
			{
				return limitCountLength > 0;
			}
			return false;
		}
	}

	public bool HasLimitElement
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable fightFormation = GetFightFormation();
			int num;
			if (!fightFormation.HasValue)
			{
				num = 0;
			}
			else
			{
				FightFormation valueOrDefault = fightFormation.GetValueOrDefault();
				num = valueOrDefault.LitmitElementLength;
			}
			return num > 0;
		}
	}

	public bool HasLimitExtra => IsMowingInstance;

	public bool IsMowingInstance
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable dungeonConfig = GetDungeonConfig();
			if (!dungeonConfig.HasValue)
			{
				return false;
			}
			InstanceDungeon value = dungeonConfig.Value;
			return value.InstSubType == 19;
		}
	}

	public int[]? CurrentLimitRoleIdList
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable fightFormation = GetFightFormation();
			if (!fightFormation.HasValue)
			{
				return null;
			}
			FightFormation valueOrDefault = fightFormation.GetValueOrDefault();
			return valueOrDefault.GetLimitRoleArray();
		}
	}

	public int[]? LimitRoleCountList
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			Nullable fightFormation = GetFightFormation();
			if (!fightFormation.HasValue)
			{
				return null;
			}
			FightFormation value = fightFormation.Value;
			if (value.LimitCountLength == 0)
			{
				return null;
			}
			value = fightFormation.Value;
			return value.GetLimitCountArray();
		}
	}

	public int MaxLimitRoleCount
	{
		get
		{
			int[] limitRoleCountList = LimitRoleCountList;
			if (limitRoleCountList == null)
			{
				return 0;
			}
			return limitRoleCountList[^1];
		}
	}

	public void SetInstanceDungeonId(int? instanceDungeonId)
	{
		InstanceDungeonIdInternal = instanceDungeonId;
	}

	public void SetMultiEntry(bool value)
	{
		MultiEntryFlag = value;
	}

	public Nullable GetDungeonConfig()
	{
		if (!InstanceDungeonIdInternal.HasValue)
		{
			return null;
		}
		return InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonIdInternal.Value);
	}

	public Nullable GetFightFormation()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable dungeonConfig = GetDungeonConfig();
		int? num;
		if (!dungeonConfig.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = dungeonConfig.GetValueOrDefault();
			num = valueOrDefault.FightFormationId;
		}
		int? num2 = num;
		if (!num2.HasValue || num2.Value == 0)
		{
			return null;
		}
		return FormationConfig.Instance.GetFightFormationConfig(num2.Value);
	}

	public bool IsMatchingTeamLackConfirmBoxCanEnterInstance()
	{
		if (!InstanceDungeonIdInternal.HasValue)
		{
			return false;
		}
		return InstanceDungeonEntranceConfig.Instance?.GetEntranceIdByInstanceId(InstanceDungeonIdInternal.Value) != 9000;
	}

	public bool IsInLimitRoleCount(int roleCount)
	{
		int[] limitRoleCountList = LimitRoleCountList;
		if (limitRoleCountList == null)
		{
			return true;
		}
		return Array.IndexOf(limitRoleCountList, roleCount) != -1;
	}

	public bool IsInLimitRole(int roleConfigId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable fightFormation = GetFightFormation();
		object obj;
		if (!fightFormation.HasValue)
		{
			obj = null;
		}
		else
		{
			FightFormation valueOrDefault = fightFormation.GetValueOrDefault();
			obj = valueOrDefault.GetLimitRoleArray();
		}
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return true;
		}
		return Array.IndexOf(array, roleConfigId) != -1;
	}

	public bool IsInLimitElement(int roleConfigId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable fightFormation = GetFightFormation();
		object obj;
		if (!fightFormation.HasValue)
		{
			obj = null;
		}
		else
		{
			FightFormation valueOrDefault = fightFormation.GetValueOrDefault();
			obj = valueOrDefault.GetLitmitElementArray();
		}
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return true;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleConfigId);
		if (!roleConfig.HasValue)
		{
			return false;
		}
		RoleInfo value = roleConfig.Value;
		return Array.IndexOf(array, value.ElementId) != -1;
	}

	public bool CanAddRoleToEditTeam(int configId)
	{
		if (RoleUtils.IsTrialRole(configId))
		{
			return true;
		}
		if (IsInLimitRole(configId))
		{
			return IsInLimitElement(configId);
		}
		return false;
	}
}
