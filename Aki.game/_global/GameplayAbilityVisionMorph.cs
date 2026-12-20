using System;
using Aki.Protocol.Summon;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Vision;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class GameplayAbilityVisionMorph : GameplayAbilityVisionBase
{
	protected EntityHandle? VisionEntity;

	protected SVisionData? VisionData;

	protected CharacterActorComponent? VisionActorComponent;

	private BaseTagComponent? VisionTagComponent;

	protected CharacterBuffComponent? VisionBuffComponent;

	protected CharacterGameplayCueComponent? VisionCueComponent;

	protected CharacterMoveComponent? VisionMoveComponent;

	protected VisionSkillComponent? VisionSkillComponent;

	protected ITagTask? WaitMorphTagRemoveTask;

	private ITagTask? StealthTagTask;

	protected TimerHandle? CharacterHiddenTimer;

	protected bool IsActivating;

	protected bool IsMorphing;

	protected bool Synchronized;

	protected bool PrintLog;

	public bool IsMorphActivating => IsActivating;

	public GameplayAbilityVisionMorph(CharacterVisionComponent visionComponent)
		: base(visionComponent)
	{
	}

	protected override void OnCreate()
	{
		StealthTagTask = GameplayTagComponent.ListenForTagAddOrRemove(GameplayAbilityVisionMisc.stealthTag, (int tagId, bool tagExist) =>
		{
			if (tagExist)
			{
				VisionTagComponent?.AddTag(GameplayAbilityVisionMisc.stealthTag);
			}
			else
			{
				VisionTagComponent?.RemoveTag(GameplayAbilityVisionMisc.stealthTag);
			}
		});
	}

	protected override void OnDestroy()
	{
		EndAllTask();
		VisionSkillComponent?.OnVisionAbilityDestroy();
		StealthTagTask?.EndTask();
	}

	protected override void OnTick(float delta)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (!Synchronized)
		{
			return;
		}
		float num = VisionActorComponent.ScaledHalfHeight - ActorComponent.ScaledHalfHeight;
		Vector tempVector = GameplayAbilityVisionMisc.tempVector1;
		tempVector.DeepCopy(VisionActorComponent.ActorLocationProxy);
		Vector tempVector2 = GameplayAbilityVisionMisc.tempVector2;
		MoveComponent.GravityUp.Multiply((double)num, tempVector2);
		tempVector.SubtractionEqual(tempVector2);
		if (IsHit(ActorComponent.ActorLocationProxy, tempVector))
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)29, "变身OnTick过程穿墙，需打断幻象变身技能", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.VisionMorphInterrupt);
			SkillComponent.EndSkill(SkillComponent.CurrentSkill?.SkillId ?? 0, "GameplayAbilityVisionMorph.IsHit");
			return;
		}
		ActorComponent.SetActorLocationAndRotation(tempVector.ToUeVector(false), VisionActorComponent.ActorRotation, "GameplayAbilityVisionMorph.OnTick");
		if (PrintLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("人的位置", ActorComponent.ActorLocationProxy);
			buffer[1] = ("幻象的位置", VisionActorComponent.ActorLocationProxy);
			instance.Info((ELogModule)35, (ELogAuthor)29, "GameplayAbilityVisionMorph.OnTick设置位置", (ReadOnlySpan<(string, object)>)buffer);
			PrintLog = false;
		}
	}

	protected override bool OnActivateAbility()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		if (IsActivating || !Init())
		{
			return false;
		}
		IsActivating = true;
		if (!VisionData.空中能否释放)
		{
			SkillComponent.PlaySkillMontage(0, "", 0f);
		}
		SetCollision(enable: false);
		GameplayTagComponent.AddTag(GameplayAbilityVisionMisc.invincibleTag);
		BuffComponent.RemoveBuff(1101004005L, -1, "幻象变身技能激活时移除角色禁止闪避的Buff");
		CueComponent.AddCue(GetRoleHideCueId(), new GameplayCueParam
		{
			Sync = true,
			Instant = true
		});
		CharacterHiddenTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			SetCharacterHidden(hidden: true);
		}), (float)GetRoleHideDelay() * (CharacterModel.Instance?.SelfCenteredTimeDilation ?? 1f), (Stat)null, (string)null, true, 1f);
		MorphBegin();
		return true;
	}

	protected override bool OnEndAbility()
	{
		if (!IsActivating)
		{
			return true;
		}
		IsActivating = false;
		MorphEnd(playMontage: false);
		GameplayTagComponent.RemoveTag(GameplayAbilityVisionMisc.invincibleTag);
		GameplayTagComponent.RemoveTag(GameplayAbilityVisionMisc.morphTag);
		return true;
	}

	public override bool HandlePress(EInputAction action, float time)
	{
		if (VisionSkillComponent != null)
		{
			return VisionSkillComponent.HandlePress(action, time);
		}
		return false;
	}

	protected bool Init()
	{
		PreInit();
		if (VisionEntity == null || !VisionEntity.IsInit)
		{
			return false;
		}
		if (NeedNoActive() && ((Entity)VisionEntity.Entity).Active)
		{
			return false;
		}
		if (NeedNoAi())
		{
			CharacterAiComponent component = ((Entity)VisionEntity.Entity).GetComponent<CharacterAiComponent>();
			if (component != null && component.IsEnabled())
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, (Entity?)(object)VisionEntity.Entity, "变身幻象不能配置AI，请检查一下AI配置", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		VisionActorComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterActorComponent>();
		VisionTagComponent = ((Entity)VisionEntity.Entity).GetComponent<BaseTagComponent>();
		VisionBuffComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterBuffComponent>();
		VisionCueComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterGameplayCueComponent>();
		VisionMoveComponent = ((Entity)VisionEntity.Entity).GetComponent<CharacterMoveComponent>();
		VisionSkillComponent = ((Entity)VisionEntity.Entity).GetComponent<VisionSkillComponent>();
		VisionSkillComponent.InitVisionSkill(EntityHandle, isMorphVision: true, GetCheckVisionType());
		return true;
	}

	protected void SetCollision(bool enable, EntityHandle? visionEntity = null)
	{
		if (visionEntity == null)
		{
			visionEntity = VisionEntity;
		}
		object obj;
		if (visionEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = visionEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent != null)
		{
			CollisionUtils.Instance.SetCollisionResponseToPawn(((ACharacter)characterActorComponent.Actor).CapsuleComponent, EPawnChannel.PawnPlayer, (ECollisionResponse)(enable ? 2 : 0));
			((UPrimitiveComponent)((ACharacter)characterActorComponent.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)ActorComponent.Actor, !enable);
			((UPrimitiveComponent)((ACharacter)ActorComponent.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)characterActorComponent.Actor, !enable);
		}
	}

	protected virtual void MorphBegin()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		IsMorphing = true;
		VisionMoveComponent.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		SetVisionEnable(enable: true);
		Vector tempVector = GameplayAbilityVisionMisc.tempVector1;
		MoveComponent.GravityUp.Multiply((double)(VisionActorComponent.ScaledHalfHeight - ActorComponent.ScaledHalfHeight), tempVector);
		CharacterActorComponent? visionActorComponent = VisionActorComponent;
		FVectorDouble actorLocation = ActorComponent.ActorLocation;
		FVectorDouble val = tempVector.ToUeVector(false);
		visionActorComponent.SetActorLocationAndRotation((ref actorLocation) + (ref val), ActorComponent.ActorRotation, "幻象变身出现位置");
		PrintLog = true;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("人的位置", ActorComponent.ActorLocationProxy);
		buffer[1] = ("幻象的位置", VisionActorComponent.ActorLocationProxy);
		instance.Info((ELogModule)35, (ELogAuthor)29, "GameplayAbilityVisionMorph.MorphBegin设置位置", (ReadOnlySpan<(string, object)>)buffer);
		Synchronized = true;
		GameplayTagComponent.AddTag(GameplayAbilityVisionMisc.morphTag);
		if (WaitMorphTagRemoveTask == null)
		{
			WaitMorphTagRemoveTask = GameplayTagComponent.ListenForTagAddOrRemove(GameplayAbilityVisionMisc.morphTag, (int tagId, bool tagExist) =>
			{
				if (!tagExist)
				{
					MorphEnd(playMontage: true);
				}
			});
		}
		VisionBuffComponent.AddBuff(1900000017L, new AddBuffParam
		{
			InstigatorId = VisionBuffComponent.CreatureDataId,
			Reason = "开始幻象变身时幻象自身的材质和粒子"
		});
		int 技能ID = VisionData.技能ID;
		if (技能ID > 0)
		{
			VisionSkillComponent.BeginSkill(技能ID, new SkillParam
			{
				Target = (Entity?)(object)SkillComponent.SkillTarget?.Entity,
				SocketName = SkillComponent.SkillTargetSocket,
				Reason = "VisionSkill.BeginSkill",
				CheckMultiSkill = true
			});
			SkillComponent.SkillTarget = VisionSkillComponent.SkillTarget;
			SkillComponent.SkillTargetSocket = VisionSkillComponent.SkillTargetSocket;
		}
		RoleAudioController.Instance.PlayRoleAudio(Entity, ERoleAudioType.VisionMorph);
		EventSystem.Instance.Emit(EEventName.VisionMorphBegin, VisionEntity, EntityHandle);
		EventSystem.Instance.EmitWithTargets(new object[2] { EntityHandle.Entity, VisionEntity.Entity }, EEventName.VisionMorphBegin, VisionEntity, EntityHandle);
	}

	protected virtual void MorphEnd(bool playMontage)
	{
		if (!IsMorphing)
		{
			return;
		}
		IsMorphing = false;
		EndAllTask();
		PlayEndEffect();
		SetCharacterHidden(hidden: false);
		MoveComponent.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
		bool flag = FixMovementMode();
		if (playMontage)
		{
			if (flag)
			{
				SkillComponent.PlaySkillMontage(1, "", 0f, (bool _) =>
				{
					endSkill();
				});
			}
			else
			{
				endSkill();
			}
		}
		else
		{
			endSkill();
		}
		VisionSkillComponent.OnMorphEnd();
		EventSystem.Instance.Emit(EEventName.VisionMorphEnd, EntityHandle, VisionEntity);
		EventSystem.Instance.EmitWithTargets(new object[2] { EntityHandle.Entity, VisionEntity.Entity }, EEventName.VisionMorphEnd, EntityHandle, VisionEntity);
		void endSkill()
		{
			SkillComponent.EndSkill(SkillComponent.CurrentSkill?.SkillId ?? 0, "GameplayAbilityVisionMorph.MorphEnd");
		}
	}

	protected void SetCharacterHidden(bool hidden)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (!hidden)
		{
			CueComponent.AddCue(GetRoleAppearCueId(), new GameplayCueParam
			{
				Sync = true,
				Instant = true
			});
			MathUtils.Instance.LookRotationUpFirst(ActorComponent.ActorForwardProxy, MoveComponent.GravityUp, (object)GameplayAbilityVisionMisc.tempRotator);
			ActorComponent.SetActorRotation(GameplayAbilityVisionMisc.tempRotator.ToUeRotator(), "GameplayAbilityVisionMorph.SetCharacterHidden", sweep: false);
		}
		CreatureController.Instance.SetActorVisible(Entity, !hidden, collision: true, movable: true, "幻象变身技能隐藏角色", sync: true);
	}

	protected virtual void EndAllTask()
	{
		Synchronized = false;
		if (WaitMorphTagRemoveTask != null)
		{
			WaitMorphTagRemoveTask.EndTask();
			WaitMorphTagRemoveTask = null;
		}
		if (CharacterHiddenTimer != null && TimerSystem.Instance.Has(CharacterHiddenTimer))
		{
			TimerSystem.Instance.Remove(CharacterHiddenTimer);
			CharacterHiddenTimer = null;
		}
	}

	protected bool FixMovementMode()
	{
		UTraceLineElement staticLineTrace = SkillUtils.GetStaticLineTrace();
		Vector actorLocationProxy = ActorComponent.ActorLocationProxy;
		float num = ActorComponent.ScaledHalfHeight + 20f;
		Vector tempVector = GameplayAbilityVisionMisc.tempVector1;
		MoveComponent.GravityDirect.Multiply((double)num, tempVector);
		tempVector.AdditionEqual(actorLocationProxy);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)staticLineTrace, (IVector)(object)actorLocationProxy);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)staticLineTrace, (IVector)(object)tempVector);
		if (TraceElementCommon.Instance.LineTrace(staticLineTrace, "GameplayAbilityVisionMorph.FixMovementMode"))
		{
			return ((UTraceBaseElement)staticLineTrace).HitResult.bBlockingHit;
		}
		return false;
	}

	protected void PlayEndEffect()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		EntityHandle capturedVisionEntity = VisionEntity;
		CharacterGameplayCueComponent capturedVisionCueComponent = VisionCueComponent;
		TimerHandle capturedVisionHiddenTimer = null;
		capturedVisionCueComponent?.AddCue(GetVisionHideParticleCueId(), new GameplayCueParam
		{
			Sync = true,
			Instant = true
		});
		int cueHandle = 0;
		cueHandle = capturedVisionCueComponent.AddCue(GetVisionHideMaterialCueId(), new GameplayCueParam
		{
			EndCallback = () =>
			{
				if (capturedVisionHiddenTimer != null && TimerSystem.Instance.Has(capturedVisionHiddenTimer))
				{
					TimerSystem.Instance.Remove(capturedVisionHiddenTimer);
					capturedVisionHiddenTimer = null;
					VisionDisable(cueHandle, capturedVisionEntity, capturedVisionCueComponent);
				}
			},
			Sync = true
		});
		capturedVisionHiddenTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)29, "幻象消失材质没有正常结束，被保底", default(ReadOnlySpan<(string, object)>));
			capturedVisionHiddenTimer = null;
			VisionDisable(cueHandle, capturedVisionEntity, capturedVisionCueComponent);
		}), 1000f * (CharacterModel.Instance?.SelfCenteredTimeDilation ?? 1f), (Stat)null, (string)null, true, 1f);
	}

	private bool IsHit(Vector startLocation, Vector endLocation)
	{
		UTraceLineElement staticLineTrace = SkillUtils.GetStaticLineTrace();
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)staticLineTrace, (IVector)(object)startLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)staticLineTrace, (IVector)(object)endLocation);
		if (TraceElementCommon.Instance.LineTrace(staticLineTrace, "GameplayAbilityVisionMorph.FixLocation"))
		{
			return ((UTraceBaseElement)staticLineTrace).HitResult.bBlockingHit;
		}
		return false;
	}

	private void VisionDisable(int cueHandle, EntityHandle? visionEntity, CharacterGameplayCueComponent? visionCueComponent)
	{
		if (IsActivating)
		{
			GameplayTagComponent.RemoveTag(GameplayAbilityVisionMisc.invincibleTag);
		}
		if (visionEntity != null && visionEntity.Valid)
		{
			if (NeedPlayHuluBullet())
			{
				BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)visionEntity.Entity, "210000004", null);
			}
			visionCueComponent?.RemoveCueByHandle(cueHandle);
			SetVisionEnable(enable: false, visionEntity);
			SetCollision(enable: true, visionEntity);
		}
	}

	protected virtual void SetVisionEnable(bool enable, EntityHandle? visionEntity = null)
	{
		if (visionEntity == null)
		{
			visionEntity = VisionEntity;
		}
		CreatureController.Instance.SetEntityEnable((Entity?)(object)visionEntity.Entity, enable, "GameplayAbilityVisionMorph.SetVisionEnable", sync: true);
		EventSystem.Instance.Emit(EEventName.OnPhantomEnableStateChange, enable);
	}

	protected virtual bool NeedPlayHuluBullet()
	{
		return true;
	}

	protected virtual void PreInit()
	{
		VisionEntity = PhantomUtil.GetSummonedEntity(((EntityComponent)VisionComponent).Entity, (ESummonType)1);
		VisionData = PhantomUtil.GetVisionData(VisionComponent.GetVisionId());
	}

	protected virtual bool NeedNoAi()
	{
		return true;
	}

	protected virtual bool NeedNoActive()
	{
		return true;
	}

	protected virtual ECheckVisionType GetCheckVisionType()
	{
		return ECheckVisionType.Vision;
	}

	protected virtual long GetRoleHideCueId()
	{
		return 19000000191L;
	}

	protected virtual long GetRoleAppearCueId()
	{
		return 19000000201L;
	}

	protected virtual int GetRoleHideDelay()
	{
		return 300;
	}

	protected virtual long GetVisionHideParticleCueId()
	{
		return 19000000182L;
	}

	protected virtual long GetVisionHideMaterialCueId()
	{
		return 19000000181L;
	}

	public virtual bool CanInterruptMorph()
	{
		return false;
	}

	public virtual void InterruptMorph()
	{
		((EntityComponent)VisionComponent).Entity.GetComponent<BaseSkillComponent>()?.EndSkill(200001, "GameplayAbilityVisionMorph.InterruptMorph");
	}
}
