using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Skin;

namespace CSharpScript.Game.Module.RoleUi;

public static class RoleUtils
{
	private const int HEALTH_ATTR_ID = 3;

	public static bool IsTrialRole(int id)
	{
		return id > 100000;
	}

	public static ETrialRoleType GetTrialRoleType(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(id);
		if (!trialRoleConfig.HasValue)
		{
			return ETrialRoleType.None;
		}
		TrialRoleInfo value = trialRoleConfig.Value;
		return (ETrialRoleType)value.Type;
	}

	public static bool IsSpecialTrialRole(int id)
	{
		if (!IsTrialRole(id))
		{
			return false;
		}
		ETrialRoleType trialRoleType = GetTrialRoleType(id);
		if (trialRoleType != ETrialRoleType.None)
		{
			return trialRoleType != ETrialRoleType.NormalTrial;
		}
		return false;
	}

	public static int GetTrailRoleRealRoleId(int id)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		TrialRoleInfo value = RoleConfig.Instance.GetTrialRoleConfig(id).Value;
		return value.ParentId;
	}

	public static string GetTrailRoleLabelIconById(int trialRoleId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(trialRoleId);
		if (!trialRoleConfig.HasValue)
		{
			return string.Empty;
		}
		TrialRoleInfo value = trialRoleConfig.Value;
		return GetTrialRoleLabelIconByType((ETrialRoleType)value.Type);
	}

	public static string GetTrialRoleLabelIconByType(ETrialRoleType trialRoleType)
	{
		return trialRoleType switch
		{
			ETrialRoleType.NormalTrial => "SP_TagRoleTrial00", 
			ETrialRoleType.NewbieSupportTrial => "SP_TagRoleTrial02", 
			ETrialRoleType.ReturnSupportTrial => "SP_TagRoleTrial01", 
			ETrialRoleType.NewbieSupportTrialV2 => "SP_TagRoleTrial02", 
			_ => "SP_TagRoleTrial00", 
		};
	}

	public static int GetRoleRealId(int roleId)
	{
		if (!IsTrialRole(roleId))
		{
			return roleId;
		}
		return GetTrailRoleRealRoleId(roleId);
	}

	public static bool NeedInstantAttributeBlend(int roleId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int roleRealId = GetRoleRealId(roleId);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleRealId);
		if (!roleConfig.HasValue)
		{
			return false;
		}
		RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
		return valueOrDefault.InstantAttributeBlend;
	}

	public static bool HasMultiTrialRole(int roleId, int[] roleIdList, int? replaceIndex = null)
	{
		if (FindRoleIdIndex(roleId, roleIdList) != -1)
		{
			return false;
		}
		int[] array = BuildSimulatedList(roleId, roleIdList, replaceIndex);
		if (IsSpecialTrialRole(roleId))
		{
			int[] array2 = array;
			foreach (int num in array2)
			{
				if (num != roleId && IsSpecialTrialRole(num))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasSameRole(int roleId, int[] roleIdList, int? replaceIndex = null)
	{
		if (FindRoleIdIndex(roleId, roleIdList) != -1)
		{
			return false;
		}
		int[] array = BuildSimulatedList(roleId, roleIdList, replaceIndex);
		foreach (int num in array)
		{
			if (roleId != num && GetRoleRealId(roleId) == GetRoleRealId(num))
			{
				return true;
			}
		}
		return false;
	}

	public static List<int> MergeDefaultOrnaments(List<int> serverWearList, int skinId)
	{
		return RoleOrnamentModel.Instance.MergeDefaultOrnaments(serverWearList, skinId);
	}

	public static int GetSkinOrnamentModelId(int skinId, int ornamentId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Ornament value = RoleConfig.Instance.GetOrnamentConfig(ornamentId).Value;
		RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(skinId).Value;
		if (!RoleModel.Instance.IsMainRole(value2.RoleId))
		{
			return value.ModelId(0);
		}
		MainRoleConfig value3 = RoleConfig.Instance.GetMainRoleById(value2.RoleId).Value;
		if (value3.Gender != 1)
		{
			return value.ModelId(1);
		}
		return value.ModelId(0);
	}

	private static int FindRoleIdIndex(int roleId, int[] roleIdList)
	{
		for (int i = 0; i < roleIdList.Length; i++)
		{
			if (roleIdList[i] == roleId)
			{
				return i;
			}
		}
		return -1;
	}

	private static int[] BuildSimulatedList(int roleId, int[] roleIdList, int? replaceIndex)
	{
		if (!replaceIndex.HasValue || replaceIndex < 0 || replaceIndex >= roleIdList.Length)
		{
			return roleIdList;
		}
		int[] array = new int[roleIdList.Length];
		roleIdList.CopyTo(array, 0);
		array[replaceIndex.Value] = roleId;
		return array;
	}

	public static bool IsRoleDead(int roleConfigId)
	{
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(roleConfigId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true
		});
		if (teamItem != null)
		{
			return teamItem.IsDead();
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleConfigId);
		if (roleDataById == null)
		{
			return true;
		}
		return roleDataById.GetAttributeData().GetAttrValueById(3) <= 0;
	}
}
