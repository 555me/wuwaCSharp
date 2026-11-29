using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Battle;

public class BaseSkillCdComponent : EntityComponent
{
	protected BaseBuffComponent? BuffComp;

	public bool HasModifyCdEffect;

	private Dictionary<long, PassiveSkillCdInfo>? PassiveSkillCdInfoMap;

	private WorldPassiveSkillCdData? CurWorldPassiveSkillCdData;

	public override bool NeedInitInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInit()
	{
		BuffComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseBuffComponent>();
		PassiveSkillCdInfoMap = new Dictionary<long, PassiveSkillCdInfo>();
		CurWorldPassiveSkillCdData = SkillCdModel.Instance.GetCurWorldPassiveSkillCdData();
		return true;
	}

	protected override bool OnEnd()
	{
		((EntityComponent)this).OnEnd();
		if (CurWorldPassiveSkillCdData != null)
		{
			CurWorldPassiveSkillCdData.RemoveEntity(((EntityComponent)this).Entity);
			CurWorldPassiveSkillCdData = null;
		}
		return true;
	}

	public void UpdateModifyCdEffect(bool bAdd, ModifyCd modifyCdEffect)
	{
		if (BuffComp == null)
		{
			HasModifyCdEffect = false;
			return;
		}
		if (bAdd)
		{
			HasModifyCdEffect = true;
			return;
		}
		foreach (ModifyCd item in BuffComp.BuffEffectManager.FilterById<ModifyCd>(EExtraEffectId.ModifyCd))
		{
			if (modifyCdEffect != item && item.SkillIdOrGenres.Count > 0)
			{
				HasModifyCdEffect = true;
				return;
			}
		}
		HasModifyCdEffect = false;
	}

	public PassiveSkillCdInfo InitPassiveSkill(PassiveSkill passiveSkill)
	{
		long id = passiveSkill.Id;
		if (PassiveSkillCdInfoMap.TryGetValue(id, out PassiveSkillCdInfo value))
		{
			return value;
		}
		value = CurWorldPassiveSkillCdData.InitPassiveSkillCd(((EntityComponent)this).Entity, in passiveSkill);
		PassiveSkillCdInfoMap.Add(id, value);
		return value;
	}

	public bool IsPassiveSkillInCd(long skillId, int entityId)
	{
		if (!PassiveSkillCdInfoMap.TryGetValue(skillId, out PassiveSkillCdInfo value))
		{
			return false;
		}
		return value.IsInCd(entityId);
	}

	public bool StartPassiveCd(long skillId, int entityId, float cdTime = -1f)
	{
		if (!PassiveSkillCdInfoMap.TryGetValue(skillId, out PassiveSkillCdInfo value))
		{
			return false;
		}
		value.StartCd(value.SkillId, entityId, cdTime);
		return true;
	}

	public PassiveSkillCdInfo GetPassiveSkillCdInfo(long skillId)
	{
		return PassiveSkillCdInfoMap[skillId];
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseSkillCdComponent baseSkillCdComponent = (BaseSkillCdComponent)(object)componentTemplate;
		if (baseSkillCdComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		HasModifyCdEffect = baseSkillCdComponent.HasModifyCdEffect;
		if (baseSkillCdComponent.PassiveSkillCdInfoMap == null)
		{
			PassiveSkillCdInfoMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PassiveSkillCdInfoMap), "PassiveSkillCdInfoMap"))
		{
			return false;
		}
		if (baseSkillCdComponent.CurWorldPassiveSkillCdData == null)
		{
			CurWorldPassiveSkillCdData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurWorldPassiveSkillCdData), "CurWorldPassiveSkillCdData"))
		{
			return false;
		}
		return true;
	}
}
