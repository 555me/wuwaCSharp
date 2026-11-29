using Aki.Config;

public class RoleGrowComponent : EntityComponent
{
	private BaseTagComponent? TagComponent;

	private RoleDataBase? RoleInstance;

	private int WeaponType;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		InitStartingRestriction();
		CreatureDataComponent creatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		int playerId = creatureDataComponent.GetPlayerId();
		bool isSelf = PlayerInfoModel.Instance.GetId() == playerId;
		int roleId = creatureDataComponent.GetRoleId();
		RoleInfo value = creatureDataComponent.GetRoleConfig().Value;
		WeaponType = value.WeaponType;
		RoleInstance = RoleModel.Instance.GetRoleDataById(roleId, isSelf);
		return true;
	}

	protected override bool OnEnd()
	{
		return true;
	}

	private void InitStartingRestriction()
	{
		TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.快速攀爬禁止.出生专用"]);
		TagComponent.AddTag(GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.滑翔禁止.出生专用"]);
	}

	public int GetWeaponType()
	{
		if (WeaponType != 0)
		{
			return WeaponType;
		}
		return 0;
	}

	public int GetSkillLevelBySkillInfoId(long skillInfoId)
	{
		if (RoleInstance != null)
		{
			return RoleInstance.GetSkillData().GetReferencedSkillLevel(skillInfoId, ERoleSkillReferenceType.SkillInfo);
		}
		return 0;
	}

	public int GetSkillLevelByBuffId(long buffId)
	{
		if (RoleInstance != null)
		{
			return RoleInstance.GetSkillData().GetReferencedSkillLevel(buffId, ERoleSkillReferenceType.Buff);
		}
		return 0;
	}

	public int GetSkillLevelByDamageId(long damageId)
	{
		if (RoleInstance != null)
		{
			return RoleInstance.GetSkillData().GetReferencedSkillLevel(damageId, ERoleSkillReferenceType.Damage);
		}
		return 0;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleGrowComponent roleGrowComponent = (RoleGrowComponent)(object)componentTemplate;
		if (roleGrowComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (roleGrowComponent.RoleInstance == null)
		{
			RoleInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoleInstance), "RoleInstance"))
		{
			return false;
		}
		WeaponType = roleGrowComponent.WeaponType;
		return true;
	}
}
