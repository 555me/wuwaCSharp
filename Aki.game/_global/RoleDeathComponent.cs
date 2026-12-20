using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;
using Google.Protobuf;
using UnrealEngine;

public class RoleDeathComponent : BaseDeathComponent
{
	private CharacterActorComponent? ActorComponent;

	private CreatureDataComponent? CreatureDataComponent;

	private BaseTagComponent? TagComponent;

	private CharacterSkillComponent? SkillComponent;

	private CharacterBuffComponent? BuffComponent;

	private CharacterUnifiedStateComponent? UnifiedStateComponent;

	private BaseAttributeComponent? AttributeComponent;

	private CharacterMorphComponent? MorphComponent;

	private bool CanResetDrowning;

	private readonly List<int> MaterialHandles = new List<int>();

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInit()
	{
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		CreatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		SkillComponent = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		BuffComponent = ((EntityComponent)this).Entity.GetComponent<CharacterBuffComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		AttributeComponent = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		MorphComponent = ((EntityComponent)this).Entity.GetComponent<CharacterMorphComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (!base.OnStart())
		{
			return false;
		}
		if ((int)CreatureDataComponent.GetLivingStatus().GetValueOrDefault() == 1)
		{
			ExecuteDeath(null);
		}
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.TeleportChangeLocation, ResetDrowning);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.TeleportChangeLocation, ResetDrowning);
		return true;
	}

	protected override bool OnClear()
	{
		MaterialHandles.Clear();
		CanResetDrowning = false;
		return true;
	}

	public override bool ExecuteDeath(long? preMessageId)
	{
		if (!base.ExecuteDeath(preMessageId))
		{
			return false;
		}
		SceneTeamController.Instance.EmitEvent(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadBefore);
		BuffComponent?.RemoveBuffByEffectType(EExtraEffectId.Frozen, "实体死亡移除冰冻buff");
		TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]);
		SkillComponent?.StopAllSkills("RoleDeathComponent.ExecuteDeath");
		ClearUnifiedState("RoleDeathComponent.ExecuteDeath");
		BuffComponent?.RemoveAllDurationBuffs("实体死亡清理持续型buff");
		AttributeComponent?.ClearSpecialEnergy();
		PlayDeathAnimation(preMessageId);
		PlayDeathAudio();
		EventSystem.Instance.Emit(EEventName.CharOnRoleDead, ((ObjectBase)((EntityComponent)this).Entity).Id);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf);
		return true;
	}

	public override bool ExecuteDying(long? contextId)
	{
		if (!base.ExecuteDying(contextId))
		{
			return false;
		}
		BuffComponent?.RemoveBuffByEffectType(EExtraEffectId.Frozen, "实体濒死移除冰冻buff");
		SkillComponent?.StopAllSkills("RoleDeathComponent.ExecuteDying");
		ClearUnifiedState("RoleDeathComponent.ExecuteDying");
		BuffComponent?.RemoveAllDurationBuffs("实体濒死清理持续型buff", ERemoveAllBuffsReasonType.Dying);
		EventSystem.Instance.Emit<Entity>(EEventName.OnDying, ((EntityComponent)this).Entity);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnDying);
		return true;
	}

	public override bool ExecuteLossDying(long? contextId)
	{
		if (!base.ExecuteLossDying(contextId))
		{
			return false;
		}
		EventSystem.Instance.Emit<Entity>(EEventName.OnLossDying, ((EntityComponent)this).Entity);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnLossDying);
		return true;
	}

	protected void ClearUnifiedState(string reason = "")
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		CharacterUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent == null || !((EntityComponent)unifiedStateComponent).Valid || !((EntityComponent)this).Entity.IsInit)
		{
			return;
		}
		UnifiedStateComponent.ResetCharState();
		switch (UnifiedStateComponent.PositionState)
		{
		case ECharPositionState.Air:
			switch (UnifiedStateComponent.MoveState)
			{
			case ECharMoveState.Glide:
				((EntityComponent)this).Entity.GetComponent<CharacterGlideComponent>()?.ExitGlideState(reason);
				break;
			case ECharMoveState.Soar:
				((EntityComponent)this).Entity.GetComponent<CharacterGlideComponent>()?.ExitSoarState((EMovementMode)3, reason);
				break;
			}
			break;
		case ECharPositionState.Climb:
			((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>()?.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)3,
				CustomMode = 0,
				Context = reason
			});
			break;
		}
		UnifiedStateComponent.ExitHitState(reason);
	}

	protected void PlayDeathAudio()
	{
		if (((EntityComponent)this).Entity != null)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharDeathVoice);
		}
	}

	protected void PlayDeathAnimation(long? preMessageId)
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]))
		{
			return;
		}
		if (!DeadReviveModel.Instance.SkipDeathAnim)
		{
			BaseTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 == null || !tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不播放死亡动画"]))
			{
				BaseMontageComponent? montageComponent = MontageComponent;
				if (montageComponent != null && ((EntityComponent)montageComponent).Valid && ((EntityComponent)this).Entity.IsInit && ((EntityComponent)this).Entity.Active)
				{
					ECharPositionState? eCharPositionState = UnifiedStateComponent?.PositionState;
					if (eCharPositionState.HasValue && eCharPositionState == ECharPositionState.Water)
					{
						PlayDeathMontageWithType(ECharacterDeathMontageType.DieInWater, OnDeathEnded, preMessageId);
					}
					else
					{
						PlayDeathMontageWithType(ECharacterDeathMontageType.Die, OnDeathEnded, preMessageId);
					}
					if (RoverlikeController.Instance.CheckInRoverlike())
					{
						RoverlikeController.Instance.RoleDeathStart(((EntityComponent)this).Entity);
					}
					return;
				}
			}
		}
		OnDeathEnded();
	}

	protected override UAnimMontage? GetDeathMontage(ECharacterDeathMontageType montageType)
	{
		UAnimMontage val = null;
		if (MorphComponent != null && MorphComponent.IsMorphing())
		{
			string deathMontageName = GetDeathMontageName(montageType);
			if (deathMontageName != null)
			{
				val = MorphComponent.GetMontageByName(deathMontageName);
			}
		}
		if (val == null)
		{
			val = base.GetDeathMontage(montageType);
		}
		return val;
	}

	public void OnDeathEnded(bool isInterrupted)
	{
		OnDeathEnded();
	}

	public void OnDeathEnded()
	{
		List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true);
		if (BuffComponent != null && BuffComponent.HasBuffAuthority())
		{
			BuffComponent.TriggerEvents(EBuffTriggerType.WhenOwnerDie, BuffComponent, new Partial_RequirementPayload());
			foreach (EntityHandle item in teamEntities)
			{
				if (((ObjectBase)((EntityComponent)this).Entity).Id != item.Id && item.Valid)
				{
					WorldEntity? entity = item.Entity;
					RoleDeathComponent roleDeathComponent = ((entity != null) ? ((Entity)entity).GetComponent<RoleDeathComponent>() : null);
					if (roleDeathComponent != null && !roleDeathComponent.IsDead())
					{
						roleDeathComponent.BuffComponent?.TriggerEvents(EBuffTriggerType.WhenCompanionDie, BuffComponent, new Partial_RequirementPayload());
					}
				}
			}
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadEnd);
		if (RoverlikeController.Instance.CheckInRoverlike())
		{
			RoverlikeController.Instance.RoleDeathEnded(((EntityComponent)this).Entity);
		}
		else if (IsDead())
		{
			SceneTeamModel.Instance.RoleDeathEnded(((ObjectBase)((EntityComponent)this).Entity).Id);
		}
	}

	public void ExecuteRevive()
	{
		if (!IsDeadInternal && !IsDyingInternal && !IsLossDyingInternal)
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)20, "实体重复复活", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Entity", ((object)((EntityComponent)this).Entity).ToString());
		ref(string, object) reference = ref buffer[1];
		Entity entity = ((EntityComponent)this).Entity;
		reference = ("PbDataId", (entity == null) ? ((int?)null) : entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
		instance.Info((ELogModule)35, (ELogAuthor)20, "[DeathComponent]执行角色复活逻辑", (ReadOnlySpan<(string, object)>)buffer);
		IsDeadInternal = false;
		IsDyingInternal = false;
		IsLossDyingInternal = false;
		TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]);
		RemoveMaterials();
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnAnyRevive);
		EventSystem.Instance.Emit<Entity>(EEventName.OnAnyRevive, ((EntityComponent)this).Entity);
		CharacterActorComponent? actorComponent = ActorComponent;
		if (actorComponent != null && actorComponent.IsAutonomousProxy)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRevive);
			EventSystem.Instance.Emit<Entity>(EEventName.OnRevive, ((EntityComponent)this).Entity);
			UnifiedStateComponent?.TryClearInFightTags();
			UnifiedStateComponent?.RefreshFightState(FormationDataController.Instance.GlobalIsInFight);
		}
		TsBaseCharacter 角色 = ActorComponent?.Owner as TsBaseCharacter;
		GlobalData.BpEventManager.当有角色复活时.Broadcast(角色);
	}

	public void AddMaterialHandle(int handle)
	{
		MaterialHandles.Add(handle);
	}

	public void RemoveMaterials()
	{
		CharRenderingComponent charRenderingComponent = ActorComponent?.Actor.CharRenderingComponent;
		if (charRenderingComponent == null)
		{
			return;
		}
		foreach (int materialHandle in MaterialHandles)
		{
			charRenderingComponent.RemoveMaterialControllerData(materialHandle);
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void DrownNotify(Entity? entity, DrownNotify data, CombatCommon? combatCommon = null)
	{
		RoleDeathComponent roleDeathComponent = ((entity != null) ? entity.CheckGetComponent<RoleDeathComponent>() : null);
		if (roleDeathComponent != null)
		{
			roleDeathComponent.PlayDeathMontageWithType(ECharacterDeathMontageType.DieInWater);
			CharacterBuffComponent? buffComponent = roleDeathComponent.BuffComponent;
			if (buffComponent != null && buffComponent.HasBuffAuthority())
			{
				roleDeathComponent.BuffComponent.RemoveBuffByEffectType(EExtraEffectId.Frozen, "溺水移除冰冻buff");
			}
		}
	}

	public void Drowning()
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		if (!IsDrowning())
		{
			((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>().AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]);
			BaseAttributeComponent baseAttributeComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseAttributeComponent>();
			float currentValue = baseAttributeComponent.GetCurrentValue((EAttributeType)3);
			BuffComponent.AddBuff(1208L, new AddBuffParam
			{
				InstigatorId = BuffComponent.CreatureDataId,
				Reason = "溺水流程添加"
			});
			float currentValue2 = baseAttributeComponent.GetCurrentValue((EAttributeType)3);
			PlayDeathMontageWithType(ECharacterDeathMontageType.DieInWater, DrowningPunishment);
			CharacterBuffComponent? buffComponent = BuffComponent;
			if (buffComponent != null && buffComponent.HasBuffAuthority())
			{
				BuffComponent.RemoveBuffByEffectType(EExtraEffectId.Frozen, "溺水移除冰冻buff");
			}
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDrownInjure, currentValue > 0f && currentValue2 <= 0f);
		}
		EventSystem.Instance.Emit(EEventName.CharOnRoleDrown, p1: true);
		CombatNet.Instance.Send((EPushMessageId)18601, ((EntityComponent)this).Entity, (IMessage)new DrownPush());
	}

	public bool IsDrowning()
	{
		return TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]) ?? false;
	}

	public void ResetDrowning()
	{
		if (CanResetDrowning)
		{
			RemoveDrowningEffect();
			CanResetDrowning = false;
		}
	}

	private void RemoveDrowningEffect()
	{
		if (!IsDead())
		{
			RemoveMaterials();
		}
	}

	public void DrowningPunishment(bool _)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		BuffComponent.AddBuff(1105L, new AddBuffParam
		{
			InstigatorId = BuffComponent.CreatureDataId,
			Reason = "溺水蒙太奇后添加"
		});
		TagComponent.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]);
		EventSystem.Instance.Emit(EEventName.CharOnRoleDrown, p1: false);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDrown, p1: false);
		if (!SceneTeamModel.Instance.IsAllNormalRoleDid())
		{
			Vector lastPositionOnLand = FormationDataModel.Instance.GetLastPositionOnLand();
			if (GameModeController.Instance.IsInInstance())
			{
				CanResetDrowning = true;
				DrownEndTeleportPush val = new DrownEndTeleportPush();
				if (lastPositionOnLand != null)
				{
					Vector val2 = new Vector();
					val2.X = (float)lastPositionOnLand.X;
					val2.Y = (float)lastPositionOnLand.Y;
					val2.Z = (float)lastPositionOnLand.Z;
					val.TeleportPos = val2;
				}
				CombatNet.Instance.Send((EPushMessageId)24327, ((EntityComponent)this).Entity, (IMessage)(object)val);
			}
			else if (lastPositionOnLand != null)
			{
				UniTaskExtensions.ContinueWith<bool>(TeleportController.Instance.TeleportToPositionNoLoading(lastPositionOnLand.ToUeVector(false), null, "DrowningPunishment"), (Action<bool>)((bool flag) =>
				{
					RemoveDrowningEffect();
				}));
			}
		}
		UnifiedStateComponent?.ResetCharState();
		RoleDeathComponent roleDeathComponent = ((EntityComponent)this).Entity.CheckGetComponent<RoleDeathComponent>();
		if (roleDeathComponent.IsDead())
		{
			roleDeathComponent.OnDeathEnded();
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleDeathComponent roleDeathComponent = (RoleDeathComponent)(object)componentTemplate;
		if (roleDeathComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (roleDeathComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		if (roleDeathComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (roleDeathComponent.SkillComponent == null)
		{
			SkillComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComponent), "SkillComponent"))
		{
			return false;
		}
		if (roleDeathComponent.BuffComponent == null)
		{
			BuffComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComponent), "BuffComponent"))
		{
			return false;
		}
		if (roleDeathComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		if (roleDeathComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		if (roleDeathComponent.MorphComponent == null)
		{
			MorphComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MorphComponent), "MorphComponent"))
		{
			return false;
		}
		CanResetDrowning = roleDeathComponent.CanResetDrowning;
		if (roleDeathComponent.MaterialHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MaterialHandles), "MaterialHandles"))
		{
			return false;
		}
		return true;
	}
}
