using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class RoleInheritComponent : EntityComponent
{
	private CreatureDataComponent? CreatureDataComponent;

	private CharacterBuffComponent? BuffComponent;

	public override bool NeedStartInternal => true;

	protected override bool OnStart()
	{
		CreatureDataComponent = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		BuffComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterBuffComponent>();
		return true;
	}

	public static void StateInherit(RoleInheritComponent? last, RoleInheritComponent? newly, ERoleInheritType inheritType, bool skill)
	{
		if (last != null && newly != null)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)20, "换人进入StateInherit", default(ReadOnlySpan<(string, object)>));
			if (!last.CreatureDataComponent.GetRemoveState())
			{
				last.BuffComponent.TriggerEvents(EBuffTriggerType.ForGoDown, newly.BuffComponent, new Partial_RequirementPayload());
				newly.BuffComponent.TriggerEvents(EBuffTriggerType.ForGoBattle, last.BuffComponent, new Partial_RequirementPayload());
				InheritBuffs(last, newly);
			}
			Log.Instance.Info((ELogModule)35, (ELogAuthor)20, "换人进入RoleOnStateInherit", default(ReadOnlySpan<(string, object)>));
			bool flag = ((EntityComponent)newly).Entity.GetComponent<BaseTagComponent>()?.HasAnyTag((IEnumerable<int>)new int[3]
			{
				GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"],
				GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台Ai控制"],
				GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"]
			}) ?? false;
			bool flag2 = (inheritType == ERoleInheritType.QTE) | skill | flag;
			bool flag3 = last.CreatureDataComponent.GetSubEntityType() == newly.CreatureDataComponent?.GetSubEntityType();
			EventSystem.Instance.EmitWithTarget<Entity, bool>(((EntityComponent)newly).Entity, EEventName.RoleOnStateInherit, ((EntityComponent)last).Entity, flag2 || !flag3);
		}
	}

	private static void InheritBuffs(RoleInheritComponent last, RoleInheritComponent newly)
	{
		IActiveBuff[] allBuffs = last.BuffComponent.GetAllBuffs();
		foreach (IActiveBuff activeBuff in allBuffs)
		{
			int stackCount = activeBuff.StackCount;
			if (stackCount <= 0)
			{
				continue;
			}
			int handle = activeBuff.Handle;
			long? instigatorId = activeBuff.InstigatorId;
			BuffDefinition config = activeBuff.Config;
			if (config.FormationPolicy == EBuffFormationPolicy.InheritedWhenChangeRole || config.FormationPolicy == EBuffFormationPolicy.InheritedWhenChangeRoleAndRemoveSelf)
			{
				float num = activeBuff.GetRemainDuration();
				if (activeBuff.Duration > 0f && num <= 0f)
				{
					num = 0.0001f;
				}
				newly.BuffComponent.AddBuff(activeBuff.Id, new AddBuffParam
				{
					Level = activeBuff.Level,
					ServerId = activeBuff.ServerId,
					InstigatorId = instigatorId.GetValueOrDefault(),
					OuterStackCount = stackCount,
					Duration = num,
					IsIterable = false,
					PreMessageId = activeBuff.MessageId,
					Reason = "因为状态继承导致的buff添加"
				});
				if (config.FormationPolicy == EBuffFormationPolicy.InheritedWhenChangeRoleAndRemoveSelf)
				{
					last.BuffComponent.RemoveBuffByHandle(handle, -1, "因为状态继承导致的移除");
				}
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleInheritComponent roleInheritComponent = (RoleInheritComponent)(object)componentTemplate;
		if (roleInheritComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (roleInheritComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		return true;
	}
}
