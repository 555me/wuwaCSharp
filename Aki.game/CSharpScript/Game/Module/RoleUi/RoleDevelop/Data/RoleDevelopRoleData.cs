using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

public class RoleDevelopRoleData : RoleDevelopRoleBaseData
{
	public RoleDevelopRoleData(int id)
		: base(id)
	{
	}

	public override ERoleDevelopRoleType GetRoleType()
	{
		return ERoleDevelopRoleType.Normal;
	}

	private RoleDataBase GetRoleData()
	{
		return RoleModel.Instance.GetRoleDataById(Id);
	}

	private bool IsOwned()
	{
		return RoleModel.Instance.IsRoleOwned(Id);
	}

	private RoleInfo GetRoleConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoleConfig.Instance.GetRoleConfig(Id).Value;
	}

	public RoleDevCultivateProject GetCultivateProject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return RoleDevelopUtil.GetCultivateProject(Id).Value;
	}

	public override string GetName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = GetRoleConfig();
		return ConfigMultiTextLang.GetLocalTextNew(roleConfig.Name, (string)null);
	}

	public override int GetElementId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = GetRoleConfig();
		return roleConfig.ElementId;
	}

	public override string GetRoleIconPath()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevelopUtil.IsHotRole(Id) && RoleDevConfig.Instance.GetRoleDevProsListConfig(Id).TypeId == 2 && RoleDevelopUtil.IsRoleInProspectTime(Id))
		{
			return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(Id).RoleHeadIcon;
		}
		RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(Id);
		if (roleSkinDataByRoleId == null)
		{
			RoleInfo roleConfig = GetRoleConfig();
			return roleConfig.RoleHeadIconLarge;
		}
		RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
		return roleSkinConfig.RoleHeadIconLarge;
	}

	public override string GetRoleIllustrationPath()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevelopUtil.IsHotRole(Id) && RoleDevConfig.Instance.GetRoleDevProsListConfig(Id).TypeId == 2 && RoleDevelopUtil.IsRoleInProspectTime(Id))
		{
			return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(Id).FormationRoleCard;
		}
		RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(Id);
		if (roleSkinDataByRoleId == null)
		{
			RoleInfo roleConfig = GetRoleConfig();
			return roleConfig.FormationRoleCard;
		}
		RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
		return roleSkinConfig.FormationRoleCard;
	}

	public override string GetRoleCircleIconPath()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevelopUtil.IsHotRole(Id) && RoleDevConfig.Instance.GetRoleDevProsListConfig(Id).TypeId == 2 && RoleDevelopUtil.IsRoleInProspectTime(Id))
		{
			return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(Id).RoleHeadIconSmall;
		}
		RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(Id);
		if (roleSkinDataByRoleId == null)
		{
			RoleInfo roleConfig = GetRoleConfig();
			return roleConfig.RoleHeadIconCircle;
		}
		RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
		return roleSkinConfig.RoleHeadIconCircle;
	}

	public override string GetRoleSmallIconPath()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (RoleDevelopUtil.IsHotRole(Id) && RoleDevConfig.Instance.GetRoleDevProsListConfig(Id).TypeId == 2 && RoleDevelopUtil.IsRoleInProspectTime(Id))
		{
			return RoleDevConfig.Instance.GetRoleDevProsProjectConfig(Id).RoleHeadIconSmall;
		}
		RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(Id);
		if (roleSkinDataByRoleId == null)
		{
			RoleInfo roleConfig = GetRoleConfig();
			return roleConfig.RoleHeadIcon;
		}
		RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
		return roleSkinConfig.RoleHeadIcon;
	}

	public override int GetKeyProperty()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RoleDevProject value = RoleDevConfig.Instance.GetRoleDevProjectConfig(Id).Value;
		return value.KeyProperty;
	}

	public override int GetRoleLevel()
	{
		if (IsOwned())
		{
			return GetRoleData().GetLevelData().GetLevel();
		}
		return 1;
	}

	public override int GetRoleBreachLevel()
	{
		if (IsOwned())
		{
			return GetRoleData().GetLevelData().GetBreachLevel();
		}
		return 0;
	}

	public override int GetRoleExp()
	{
		if (IsOwned())
		{
			return GetRoleData().GetLevelData().GetExp();
		}
		return 0;
	}

	public override bool IsRoleMaxLevel()
	{
		if (IsOwned())
		{
			return GetRoleData().GetLevelData().GetRoleIsMaxLevel();
		}
		return false;
	}

	public override bool IsRoleNeedBreakUp()
	{
		if (IsOwned())
		{
			return GetRoleData().GetLevelData().GetRoleNeedBreakUp();
		}
		return true;
	}

	public override int GetRoleTargetLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCultivateProject cultivateProject = GetCultivateProject();
		return cultivateProject.RoleLevel;
	}

	public override int GetRoleTargetBreachLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCultivateProject cultivateProject = GetCultivateProject();
		return cultivateProject.RoleBreachLevel;
	}

	public override int GetWeaponType()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		RoleDevProject value = RoleDevConfig.Instance.GetRoleDevProjectConfig(Id).Value;
		return value.WeaponType;
	}

	public override WeaponInstance GetWeaponInstance()
	{
		if (!IsOwned())
		{
			return null;
		}
		return WeaponModel.Instance.GetWeaponInstanceByRoleId(Id);
	}

	public override string GetWeaponName()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponInstance = GetWeaponInstance();
		if (weaponInstance != null)
		{
			WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(weaponInstance.GetItemId()).Value;
			return value.WeaponName;
		}
		RoleDevWeaponItem value2 = RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(GetWeaponType()).Value;
		return value2.WeaponTypeDescribe;
	}

	public override int GetWeaponLevel()
	{
		return GetWeaponInstance()?.GetLevel() ?? 0;
	}

	public override int GetWeaponBreachLevel()
	{
		return GetWeaponInstance()?.GetBreachLevel() ?? 0;
	}

	public override int GetWeaponExp()
	{
		return GetWeaponInstance()?.GetExp() ?? 0;
	}

	public override int GetWeaponTargetLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCultivateProject cultivateProject = GetCultivateProject();
		return cultivateProject.WeaponLevel;
	}

	public override int GetWeaponTargetBreachLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCultivateProject cultivateProject = GetCultivateProject();
		int num = cultivateProject.WeaponBreachLevel;
		WeaponInstance weaponInstance = GetWeaponInstance();
		if (weaponInstance != null)
		{
			Nullable weaponConfig = weaponInstance.GetWeaponConfig();
			if (weaponConfig.HasValue)
			{
				WeaponModel instance = WeaponModel.Instance;
				WeaponConf value = weaponConfig.Value;
				int weaponBreachMaxLevel = instance.GetWeaponBreachMaxLevel(value.BreachId);
				num = Math.Min(num, weaponBreachMaxLevel);
			}
		}
		return num;
	}

	public override bool IsWeaponMaxLevel()
	{
		WeaponInstance weaponInstance = GetWeaponInstance();
		if (weaponInstance != null)
		{
			return weaponInstance.GetLevel() >= weaponInstance.GetMaxLevel();
		}
		return false;
	}

	public override bool IsWeaponNeedBreakUp()
	{
		WeaponInstance weaponInstance = GetWeaponInstance();
		if (weaponInstance == null)
		{
			return false;
		}
		return weaponInstance.GetBreachLevel() < GetWeaponTargetBreachLevel();
	}

	public override List<int> GetPhantomIdList()
	{
		if (!RoleModel.Instance.IsRoleOwned(Id))
		{
			return new List<int>();
		}
		return PhantomBattleModel.Instance.GetBattleDataById(Id).GetIncrIdList();
	}

	public override bool CanDevelopPhantom()
	{
		return RoleModel.Instance.IsRoleOwned(Id);
	}

	public override List<RoleDevelopPhantomSuitData> GetRecommendPhantomSuits(int? planId = null, int? firstVisionMonsterId = null)
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(Id);
		if (roleFetterRecommendInfo == null)
		{
			return new List<RoleDevelopPhantomSuitData>();
		}
		RoleDevelopUtil.SortVisionFetterRecommendInfo(roleFetterRecommendInfo);
		int recommendPlanId = planId ?? RoleDevelopUtil.GetDefaultRecommendPlanId(Id);
		return RoleDevelopUtil.CreatePhantomSuitDataList(Id, roleFetterRecommendInfo, recommendPlanId, firstVisionMonsterId);
	}

	public override int GetRecommendPlanId()
	{
		if (RoleDevelopModel.Instance.DevTargetRoleId == Id)
		{
			int selectPlanId = RoleDevelopModel.Instance.SelectPlanId;
			if (selectPlanId != 0)
			{
				return selectPlanId;
			}
		}
		return RoleDevelopUtil.GetDefaultRecommendPlanId(Id);
	}

	public override int GetRecommendFirstVisionMonsterId()
	{
		List<VisionFetterRecommendInfo> roleFetterRecommendInfo = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(Id);
		if (roleFetterRecommendInfo == null || roleFetterRecommendInfo.Count == 0)
		{
			return 0;
		}
		RoleDevelopUtil.SortVisionFetterRecommendInfo(roleFetterRecommendInfo);
		if (RoleDevelopModel.Instance.DevTargetRoleId != Id)
		{
			List<MainPhantomRecommendInfo> mainPhantomList = roleFetterRecommendInfo[0].GetMainPhantomList();
			if (mainPhantomList.Count <= 0)
			{
				return 0;
			}
			return mainPhantomList[0].GetMonsterId();
		}
		int planId = GetRecommendPlanId();
		List<MainPhantomRecommendInfo> mainPhantomList2 = (roleFetterRecommendInfo.Find((VisionFetterRecommendInfo recommend) => recommend.GetPlanId() == planId) ?? roleFetterRecommendInfo.Find((VisionFetterRecommendInfo recommend) => recommend.GetRecommendFetterGroupId() == planId) ?? roleFetterRecommendInfo[0]).GetMainPhantomList();
		int selectFirstVisionMonsterId = RoleDevelopModel.Instance.SelectFirstVisionMonsterId;
		if (selectFirstVisionMonsterId != 0 && mainPhantomList2.Exists((MainPhantomRecommendInfo info) => info.GetMonsterId() == selectFirstVisionMonsterId))
		{
			return selectFirstVisionMonsterId;
		}
		if (mainPhantomList2.Count <= 0)
		{
			return 0;
		}
		return mainPhantomList2[0].GetMonsterId();
	}
}
