using AkiClient.Game.Aki.Character.Role.Common;
using UnrealEngine;

public class RoleFrozenComponent : BaseFrozenComponent
{
	[StaticVariableRuleIgnore]
	protected static readonly Vector TmpVector = Vector.Create();

	protected int? MoveForbidHandle;

	protected int? AnimForbidHandle;

	protected int? AbilityForbidHandle;

	protected int? SkillForbidHandle;

	protected int FrozenCueHandle;

	protected bool IsFrozenInternal;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool IsFrozen()
	{
		return IsFrozenInternal;
	}

	protected override void SetFrozen(bool bFrozen)
	{
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		if (IsFrozenInternal == bFrozen)
		{
			return;
		}
		IsFrozenInternal = bFrozen;
		CharacterMoveComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		UeSkeletalTickManageComponent component2 = ((EntityComponent)this).Entity.GetComponent<UeSkeletalTickManageComponent>();
		CharacterAbilityComponent component3 = ((EntityComponent)this).Entity.GetComponent<CharacterAbilityComponent>();
		CharacterSkillComponent component4 = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		CharacterGameplayCueComponent cueComponent = ((EntityComponent)this).Entity.GetComponent<CharacterGameplayCueComponent>();
		TagContainer tagContainer = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.TagContainer;
		UeMovementTickManageComponent component5 = ((EntityComponent)this).Entity.GetComponent<UeMovementTickManageComponent>();
		if (component5 != null)
		{
			component5.Frozen = bFrozen;
		}
		if (bFrozen)
		{
			int? moveForbidHandle = MoveForbidHandle;
			if (!moveForbidHandle.HasValue)
			{
				MoveForbidHandle = ((component != null) ? new int?(((EntityComponent)component).Disable("RoleFrozen")) : ((int?)null));
			}
			moveForbidHandle = AnimForbidHandle;
			if (!moveForbidHandle.HasValue)
			{
				AnimForbidHandle = ((component2 != null) ? new int?(((EntityComponent)component2).Disable("RoleFrozen")) : ((int?)null));
			}
			moveForbidHandle = AbilityForbidHandle;
			if (!moveForbidHandle.HasValue)
			{
				AbilityForbidHandle = ((component3 != null) ? new int?(((EntityComponent)component3).Disable("RoleFrozen")) : ((int?)null));
			}
			moveForbidHandle = SkillForbidHandle;
			if (!moveForbidHandle.HasValue)
			{
				SkillForbidHandle = ((component4 != null) ? new int?(((EntityComponent)component4).Disable("RoleFrozen")) : ((int?)null));
			}
			if (FrozenCueHandle == 0)
			{
				FrozenCueHandle = cueComponent?.AddCue(1003L) ?? 0;
			}
			if (tagContainer != null)
			{
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["Damage.Frozen"]);
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.快速攀爬禁止"]);
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.滑翔禁止"]);
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止交互.冰冻"]);
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"]);
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止攀爬"]);
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止行走"]);
				tagContainer.AddExactTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止跳跃"]);
			}
			ChangeMovementModeInFrozen(component);
			if (ActorComponent != null)
			{
				TmpVector.DeepCopy(ActorComponent.ActorVelocityProxy);
				if (TmpVector.Z > 0.0)
				{
					TmpVector.Z = 0.0;
					component?.SetForceSpeed((IVector)(object)TmpVector);
				}
			}
			return;
		}
		if (MoveForbidHandle.HasValue)
		{
			if (component != null)
			{
				((EntityComponent)component).Enable((int?)MoveForbidHandle.Value, "[RoleFrozenComponent.SetFrozen] this.MoveForbidHandle !== undefined");
			}
			MoveForbidHandle = null;
		}
		if (AnimForbidHandle.HasValue)
		{
			if (component2 != null)
			{
				((EntityComponent)component2).Enable((int?)AnimForbidHandle.Value, "[RoleFrozenComponent.SetFrozen] this.AnimForbidHandle !== undefined");
			}
			AnimForbidHandle = null;
		}
		if (AbilityForbidHandle.HasValue)
		{
			if (component3 != null)
			{
				((EntityComponent)component3).Enable((int?)AbilityForbidHandle.Value, "[RoleFrozenComponent.SetFrozen] this.AbilityForbidHandle !== undefined");
			}
			AbilityForbidHandle = null;
		}
		if (SkillForbidHandle.HasValue)
		{
			if (component4 != null)
			{
				((EntityComponent)component4).Enable((int?)SkillForbidHandle.Value, "[RoleFrozenComponent.SetFrozen] this.SkillForbidHandle !== undefined");
			}
			SkillForbidHandle = null;
		}
		cueComponent?.RemoveCueByHandle(FrozenCueHandle);
		FrozenCueHandle = cueComponent?.AddCue(100302L, new GameplayCueParam
		{
			EndCallback = () =>
			{
				cueComponent?.RemoveCueByHandle(FrozenCueHandle);
				FrozenCueHandle = 0;
			}
		}) ?? 0;
		if (tagContainer != null)
		{
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["Damage.Frozen"]);
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.快速攀爬禁止"]);
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.滑翔禁止"]);
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止交互.冰冻"]);
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止冲刺"]);
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止攀爬"]);
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止行走"]);
			tagContainer.RemoveTag(ETagChannel.Frozen, GameplayTagDefine.EGameplayTagId["战斗状态.行为限制.禁止跳跃"]);
		}
		CharacterAnimationComponent component6 = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (component6 != null)
		{
			UAnimInstance mainAnimInstance = component6.MainAnimInstance;
			if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)mainAnimInstance, CharacterNameDefines.Instance.ABP_BASEROLE))
			{
				(mainAnimInstance as ABP_BaseRole_C)?.冰冻结束事件();
			}
		}
	}

	protected void ChangeMovementModeInFrozen(CharacterMoveComponent? moveComp)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (moveComp?.CharacterMovement != null)
		{
			TEnumAsByte<EMovementMode> movementMode = moveComp.CharacterMovement.MovementMode;
			byte customMovementMode = moveComp.CharacterMovement.CustomMovementMode;
			if (movementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1) && movementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)3) && (!(movementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6)) || customMovementMode != 1) && (!(movementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6)) || customMovementMode != 11))
			{
				moveComp.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)3,
					Context = "[RoleFrozenComponent.ChangeMovementModeInFrozen]"
				});
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleFrozenComponent roleFrozenComponent = (RoleFrozenComponent)(object)componentTemplate;
		MoveForbidHandle = roleFrozenComponent.MoveForbidHandle;
		AnimForbidHandle = roleFrozenComponent.AnimForbidHandle;
		AbilityForbidHandle = roleFrozenComponent.AbilityForbidHandle;
		SkillForbidHandle = roleFrozenComponent.SkillForbidHandle;
		FrozenCueHandle = roleFrozenComponent.FrozenCueHandle;
		IsFrozenInternal = roleFrozenComponent.IsFrozenInternal;
		return true;
	}
}
