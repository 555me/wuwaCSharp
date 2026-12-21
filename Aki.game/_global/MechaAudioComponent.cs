using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

public class MechaAudioComponent : CharacterAudioComponent
{
	private enum ECollisionAudioType
	{
		None,
		Light,
		Heavy
	}

	private struct CollisionContact
	{
		public UPrimitiveComponent? Component;

		public int Item;

		public FVectorDouble Normal;

		public ECollisionAudioType AudioType;
	}

	private Nullable Config;

	private BaseAttributeComponent? AttributeComponent;

	private readonly List<ITagTask> AudioTagTasks = new List<ITagTask>();

	private bool AudioEventsBound;

	private const string IMPACT_LIGHT_EVENT = "play_sfx_suikai_mech_impact_light";

	private const string IMPACT_HEAVY_EVENT = "play_sfx_suikai_mech_impact_heavy";

	private const string BE_HIT_EVENT = "play_sfx_suikai_mech_behit";

	private const string HOVER_DOWN_START_EVENT = "play_sfx_suikai_floatingmode_down_start";

	private const string HOVER_MOVE_EVENT = "play_sfx_suikai_floatingmode_moving_f";

	private const string FLIGHT_MOVE_EVENT = "play_sfx_suikai_flymode_f";

	private const string FLIGHT_SPRINT_MOVE_EVENT = "play_sfx_suikai_flymode_push_f";

	private const string FLIGHT_SPRINT_TAG = "行为状态.动作状态.机甲喷射飞行.冲刺状态";

	private const double SAME_CONTACT_NORMAL_COS = 0.99;

	private ACharacter? CollisionActor;

	private readonly Vector CollisionNormal = Vector.Create();

	private readonly Vector CollisionDirection = Vector.Create();

	private List<CollisionContact> CollisionContacts = new List<CollisionContact>(2);

	private List<CollisionContact> PreviousCollisionContacts = new List<CollisionContact>(2);

	private string? MoveAudioEvent;

	private int? MoveAudioHandle;

	private const string NON_COMBAT_VOICE_TAG = "角色.机甲通用.功能开关.禁用机甲语音.非战斗状态";

	private TagContainer? NonCombatVoiceTags;

	public override Type[] Dependencies
	{
		get
		{
			Type[] dependencies = base.Dependencies;
			int num = 0;
			Type[] array = new Type[2 + dependencies.Length];
			ReadOnlySpan<Type> readOnlySpan = new ReadOnlySpan<Type>(dependencies);
			readOnlySpan.CopyTo(new Span<Type>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			array[num] = typeof(BaseTagComponent);
			num++;
			array[num] = typeof(BaseAttributeComponent);
			return array;
		}
	}

	private static bool ShouldBlockNonCombatVoice
	{
		get
		{
			if (GameSettingsUtils.IsNonCombatMechaVoiceBlocked)
			{
				return !FormationDataController.Instance.GlobalIsInFight;
			}
			return false;
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInit()
	{
		base.OnInit();
		EnableControlledAudioBinding();
		AttributeComponent = ((EntityComponent)this).Entity.GetComponent<BaseAttributeComponent>();
		Config = MechaAudioConfig.Instance.GetAudioConfig();
		MechaAudioController.Instance.Register(this);
		BindAudioEvents();
		return true;
	}

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		CollisionActor = (ACharacter?)(object)ActorComp.Actor;
		((UPrimitiveComponent)CollisionActor.CapsuleComponent).OnComponentHit.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, FVector, FHitResult>)OnMovementHit);
		CollisionActor.OnCharacterMovementUpdated.Add((Action<float, FVector, FVector>)OnMovementUpdated);
		return true;
	}

	protected override bool OnEnd()
	{
		StopSoundEffects();
		UnbindAudioEvents();
		UnbindCollisionEvents();
		MechaAudioController.Instance.Unregister(this);
		return base.OnEnd();
	}

	protected override bool OnClear()
	{
		StopSoundEffects();
		UnbindAudioEvents();
		UnbindCollisionEvents();
		MechaAudioController.Instance.Unregister(this);
		Config = null;
		AttributeComponent = null;
		return base.OnClear();
	}

	protected override void OnActivate()
	{
		((EntityComponent)this).OnActivate();
		RefreshSoundEffects();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		RefreshSoundEffects();
	}

	protected override void OnDisable(string reason)
	{
		base.OnDisable(reason);
		StopSoundEffects();
	}

	protected override void OnTick(float delta)
	{
		UpdatePlayerAudioEnvironment();
	}

	private void BindAudioEvents()
	{
		if (!AudioEventsBound)
		{
			AudioEventsBound = true;
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUnpossessed, (Delegate)new Action<Entity, AController>(OnSoundEffectsUnpossessed));
			EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChanged);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharOnAnyRevive, RefreshSoundEffects);
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnBeDamage));
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.CharKillTarget, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnKillTarget));
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharDodgeVoice, OnDodgeVoice);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharDeathVoice, OnDeath);
			EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
			EventSystem.Instance.AddWithTarget<int>(((EntityComponent)this).Entity, EEventName.CharHoverVerticalDirectionChanged, OnHoverDirectionChanged);
			EventSystem.Instance.AddWithTarget<float>(((EntityComponent)this).Entity, EEventName.CharFirstEnemyAggro, OnFirstEnemyAggro);
			EventSystem.Instance.Add<int>(EEventName.OpenTreasureBox, OnOpenTreasureBox);
			FormationAttributeController.Instance.AddValueListener(EFormationAttributeId.MechaFlyStrength, OnEnergyChanged);
			ITagTask tagTask = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>().ListenForTagAddOrRemove(MechaWaterComponent.WaterTagId, OnWaterTagChanged);
			if (tagTask != null)
			{
				AudioTagTasks.Add(tagTask);
			}
			ITagTask tagTask2 = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>().ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.冲刺状态"], OnFlightSprintTagChanged);
			if (tagTask2 != null)
			{
				AudioTagTasks.Add(tagTask2);
			}
			BindRegionTag("角色.Common.探索技能.禁止下机甲", EMechaAudioType.MechaOnlyArea);
			BindRegionTag("角色.Common.探索技能.禁用机甲", EMechaAudioType.ForbiddenArea);
			BindRegionTag("角色.Common.探索技能.禁用机甲高速模式", EMechaAudioType.SpeedLimitArea);
			BindRegionTag("关卡.Common.旧战之殇.进入区域", EMechaAudioType.RedNameArea);
			BindNonCombatVoiceSetting();
		}
	}

	private void UnbindAudioEvents()
	{
		if (!AudioEventsBound)
		{
			return;
		}
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharUnpossessed, (Delegate)new Action<Entity, AController>(OnSoundEffectsUnpossessed));
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChanged);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharOnAnyRevive, RefreshSoundEffects);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharBeDamage, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnBeDamage));
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.CharKillTarget, (Delegate)new Action<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(OnKillTarget));
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharDodgeVoice, OnDodgeVoice);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharDeathVoice, OnDeath);
		EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
		EventSystem.Instance.RemoveWithTarget<int>(((EntityComponent)this).Entity, EEventName.CharHoverVerticalDirectionChanged, OnHoverDirectionChanged);
		EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)this).Entity, EEventName.CharFirstEnemyAggro, OnFirstEnemyAggro);
		EventSystem.Instance.Remove(EEventName.OpenTreasureBox, (Delegate)new Action<int>(OnOpenTreasureBox));
		FormationAttributeController.Instance.RemoveValueListener(EFormationAttributeId.MechaFlyStrength, OnEnergyChanged);
		foreach (ITagTask audioTagTask in AudioTagTasks)
		{
			audioTagTask.EndTask();
		}
		AudioTagTasks.Clear();
		AudioEventsBound = false;
		UnbindNonCombatVoiceSetting();
	}

	private bool CanPlayAudio(out string? rejectReason)
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			AActor? owner = actorComp.Owner;
			if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) == true)
			{
				if (!ActorComp.IsMyRoleAndCtrlByMe() || ((ObjectBase)((EntityComponent)this).Entity).Id != Global.BaseCharacter?.EntityId)
				{
					rejectReason = "不是本地玩家当前驾驶的实体";
					return false;
				}
				rejectReason = null;
				return true;
			}
		}
		rejectReason = "音频 Actor 无效";
		return false;
	}

	internal AActor? GetAudioOwner()
	{
		return ActorComp?.Owner;
	}

	protected override EAudioMoveState? ResolveAudioMoveState(EMovementMode movementMode, byte customMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		return ((int)movementMode == 3) ? EAudioMoveState.Fall : EAudioMoveState.None;
	}

	private bool CanPlaySoundEffects()
	{
		if (((EntityComponent)this).Active && !GameModeModel.Instance.IsTeleport && CanPlayAudio(out string _))
		{
			BaseDeathComponent component = ((EntityComponent)this).Entity.GetComponent<BaseDeathComponent>();
			if (component == null)
			{
				return true;
			}
			return !component.IsDead();
		}
		return false;
	}

	internal void RefreshSoundEffects()
	{
		if (!CanPlaySoundEffects())
		{
			StopSoundEffects();
			return;
		}
		ChangeMoveAudioEvent(((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>()?.MoveState switch
		{
			ECharMoveState.MechHoverMoving => "play_sfx_suikai_floatingmode_moving_f", 
			ECharMoveState.MechJetFlight => ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.冲刺状态"]) ? "play_sfx_suikai_flymode_push_f" : "play_sfx_suikai_flymode_f", 
			_ => null, 
		});
	}

	private void OnMoveStateChanged(ECharMoveState oldState, ECharMoveState newState)
	{
		RefreshSoundEffects();
	}

	private void OnFlightSprintTagChanged(int tagId, bool isSprinting)
	{
		RefreshSoundEffects();
	}

	private void OnMovementHit(UPrimitiveComponent? hitComp, AActor? otherActor, UPrimitiveComponent? otherComp, FVector normalImpulse, FHitResult hitResult)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		if (!CanPlaySoundEffects() || !hitResult.bBlockingHit || hitResult.bStartPenetrating)
		{
			return;
		}
		UCharacterMovementComponent val = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>()?.CharacterMovement;
		if (val == null || val.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) || (val.CustomMovementMode != 16 && val.CustomMovementMode != 17))
		{
			return;
		}
		Vector collisionNormal = CollisionNormal;
		FVector_NetQuantizeNormal normal = hitResult.Normal;
		collisionNormal.FromUeVector(ref normal);
		Vector collisionDirection = CollisionDirection;
		FVector velocity = ((UMovementComponent)val).Velocity;
		collisionDirection.FromUeVector(ref velocity);
		if (CollisionNormal.Normalize(9.99999993922529E-09) && CollisionDirection.Normalize(9.99999993922529E-09))
		{
			FVector_NetQuantizeNormal impactNormal = hitResult.ImpactNormal;
			CollisionContact contact = new CollisionContact
			{
				Component = otherComp,
				Item = hitResult.Item,
				Normal = new FVectorDouble((double)impactNormal.X, (double)impactNormal.Y, (double)impactNormal.Z),
				AudioType = ((!(CollisionDirection.DotProduct(CollisionNormal) < -0.866)) ? ECollisionAudioType.Light : ECollisionAudioType.Heavy)
			};
			int num = FindCollisionContact(CollisionContacts, in contact);
			if (num < 0)
			{
				CollisionContacts.Add(contact);
			}
			else if (contact.AudioType > CollisionContacts[num].AudioType)
			{
				CollisionContacts[num] = contact;
			}
		}
	}

	private void OnMovementUpdated(float deltaSeconds, FVector oldLocation, FVector oldVelocity)
	{
		CollisionContact contact = default;
		for (int i = 0; i < CollisionContacts.Count; i++)
		{
			CollisionContact contact2 = CollisionContacts[i];
			int num = FindCollisionContact(PreviousCollisionContacts, in contact2);
			ECollisionAudioType eCollisionAudioType = ((num >= 0) ? PreviousCollisionContacts[num].AudioType : ECollisionAudioType.None);
			if (contact2.AudioType > eCollisionAudioType && contact2.AudioType > contact.AudioType)
			{
				contact = contact2;
			}
			if (eCollisionAudioType > contact2.AudioType)
			{
				contact2.AudioType = eCollisionAudioType;
				CollisionContacts[i] = contact2;
			}
		}
		List<CollisionContact> collisionContacts = CollisionContacts;
		List<CollisionContact> previousCollisionContacts = PreviousCollisionContacts;
		PreviousCollisionContacts = collisionContacts;
		CollisionContacts = previousCollisionContacts;
		CollisionContacts.Clear();
		if (contact.AudioType != ECollisionAudioType.None)
		{
			PlayCollisionAudio(in contact);
		}
	}

	private static int FindCollisionContact(List<CollisionContact> contacts, in CollisionContact contact)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < contacts.Count; i++)
		{
			CollisionContact collisionContact = contacts[i];
			if (collisionContact.Component == contact.Component && collisionContact.Item == contact.Item && collisionContact.Normal.X * contact.Normal.X + collisionContact.Normal.Y * contact.Normal.Y + collisionContact.Normal.Z * contact.Normal.Z >= 0.99)
			{
				return i;
			}
		}
		return -1;
	}

	private void UnbindCollisionEvents()
	{
		ACharacter? collisionActor = CollisionActor;
		if (collisionActor != null && ((UnrealObject)collisionActor).IsValid())
		{
			((UPrimitiveComponent)CollisionActor.CapsuleComponent).OnComponentHit.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, FVector, FHitResult>)OnMovementHit);
			CollisionActor.OnCharacterMovementUpdated.Remove((Action<float, FVector, FVector>)OnMovementUpdated);
		}
		CollisionActor = null;
	}

	private void PlayCollisionAudio(in CollisionContact contact)
	{
		if (CanPlaySoundEffects())
		{
			string text = ((contact.AudioType == ECollisionAudioType.Heavy) ? "play_sfx_suikai_mech_impact_heavy" : "play_sfx_suikai_mech_impact_light");
			AudioSystem.Instance.PostEvent(text, ActorComp.Owner, (Nullable)null);
		}
	}

	private void ChangeMoveAudioEvent(string? eventName)
	{
		if (!(MoveAudioEvent == eventName))
		{
			if (MoveAudioHandle.HasValue)
			{
				AudioSystem.Instance.ExecuteAction(MoveAudioHandle.Value, (EAudioActionType)0, (Nullable)null);
				MoveAudioHandle = null;
			}
			MoveAudioEvent = eventName;
			if (eventName != null)
			{
				MoveAudioHandle = AudioSystem.Instance.PostEvent(eventName, ActorComp.Owner, (Nullable)null);
			}
		}
	}

	private void OnSoundEffectsUnpossessed(Entity entity, AController? oldController)
	{
		StopSoundEffects();
	}

	internal void StopSoundEffects()
	{
		ChangeMoveAudioEvent(null);
		CollisionContacts.Clear();
		PreviousCollisionContacts.Clear();
	}

	private void BindNonCombatVoiceSetting()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (playerId != 0)
		{
			CreatureDataComponent? creatureData = CreatureData;
			if (creatureData != null && creatureData.GetPlayerId() == playerId)
			{
				NonCombatVoiceTags = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>().TagContainer;
				GameSettingsUtils.NonCombatMechaVoiceSettingChanged += RefreshNonCombatVoiceTag;
				EventSystem.Instance.Add<bool>(EEventName.OnBattleStateChanged, OnVoiceBattleStateChanged);
				RefreshNonCombatVoiceTag();
			}
		}
	}

	private void UnbindNonCombatVoiceSetting()
	{
		TagContainer nonCombatVoiceTags = NonCombatVoiceTags;
		if (nonCombatVoiceTags != null)
		{
			NonCombatVoiceTags = null;
			GameSettingsUtils.NonCombatMechaVoiceSettingChanged -= RefreshNonCombatVoiceTag;
			EventSystem.Instance.Remove<bool>(EEventName.OnBattleStateChanged, OnVoiceBattleStateChanged);
			nonCombatVoiceTags.RemoveExactTag(ETagChannel.Common, GameplayTagDefine.EGameplayTagId["角色.机甲通用.功能开关.禁用机甲语音.非战斗状态"]);
		}
	}

	private void OnVoiceBattleStateChanged(bool _)
	{
		if (GameSettingsUtils.IsNonCombatMechaVoiceBlocked)
		{
			RefreshNonCombatVoiceTag();
		}
	}

	private void RefreshNonCombatVoiceTag()
	{
		TagContainer nonCombatVoiceTags = NonCombatVoiceTags;
		if (nonCombatVoiceTags == null)
		{
			return;
		}
		int tagId = GameplayTagDefine.EGameplayTagId["角色.机甲通用.功能开关.禁用机甲语音.非战斗状态"];
		bool shouldBlockNonCombatVoice = ShouldBlockNonCombatVoice;
		if (nonCombatVoiceTags.GetRawTagCount(ETagChannel.Common, tagId) > 0 != shouldBlockNonCombatVoice)
		{
			if (shouldBlockNonCombatVoice)
			{
				nonCombatVoiceTags.AddExactTag(ETagChannel.Common, tagId);
			}
			else
			{
				nonCombatVoiceTags.RemoveExactTag(ETagChannel.Common, tagId);
			}
		}
	}

	private void PlayVoice(EMechaAudioType type, string? eventOverride = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		int id = ((ObjectBase)((EntityComponent)this).Entity).Id;
		string text = eventOverride ?? (Config.HasValue ? MechaAudioConfig.Instance.GetVoiceEvent(Config.Value, type) : null);
		if (!CanPlayAudio(out string rejectReason))
		{
			LogVoiceRequest(id, type, text, "拦截：" + rejectReason);
			return;
		}
		if (((EntityComponent)this).Entity.GetComponent<BaseTagComponent>().HasTag(GameplayTagDefine.EGameplayTagId["角色.机甲通用.功能开关.禁用机甲语音.始终"]))
		{
			LogVoiceRequest(id, type, text, "拦截：命中禁用机甲语音.始终 Tag");
			return;
		}
		if (ShouldBlockNonCombatVoice)
		{
			LogVoiceRequest(id, type, text, "拦截：设置已屏蔽非战斗机甲语音");
			return;
		}
		if (!Config.HasValue)
		{
			LogVoiceRequest(id, type, text, "拦截：缺少机甲音频配置 Id 1");
			return;
		}
		if (CreatureData == null)
		{
			LogVoiceRequest(id, type, text, "拦截：缺少实体数据");
			return;
		}
		if (string.IsNullOrEmpty(text) || text == "None" || text == "none")
		{
			LogVoiceRequest(id, type, text, "拦截：未配置有效 Event");
			return;
		}
		Nullable audioRule = MechaAudioConfig.Instance.GetAudioRule(type);
		if (!audioRule.HasValue)
		{
			LogVoiceRequest(id, type, text, "拦截：缺少对应的机甲语音规则");
			return;
		}
		AudioCoolDownWithTagInfo globalRule = null;
		MechaAudioRules value;
		if ((uint)(type - 2) > 1u)
		{
			Nullable audioRule2 = MechaAudioConfig.Instance.GetAudioRule(EMechaAudioType.Global);
			if (!audioRule2.HasValue)
			{
				LogVoiceRequest(id, type, text, "拦截：缺少机甲公共冷却规则 Id 0");
				return;
			}
			AudioCoolDownWithTagInfo audioCoolDownWithTagInfo = new AudioCoolDownWithTagInfo();
			value = audioRule2.Value;
			audioCoolDownWithTagInfo.DefaultCooldownTime = value.CharacterColdTime;
			value = audioRule2.Value;
			audioCoolDownWithTagInfo.DefaultProbability = (double)value.PostProbability / 100.0;
			globalRule = audioCoolDownWithTagInfo;
		}
		AudioCoolDownWithTagInfo audioCoolDownWithTagInfo2 = new AudioCoolDownWithTagInfo();
		value = audioRule.Value;
		audioCoolDownWithTagInfo2.DefaultCooldownTime = value.CharacterColdTime;
		value = audioRule.Value;
		audioCoolDownWithTagInfo2.DefaultProbability = (double)value.PostProbability / 100.0;
		AudioCoolDownWithTagInfo rule = audioCoolDownWithTagInfo2;
		if (!MechaAudioModel.Instance.TryConsume(CreatureData.GetPlayerId(), CreatureData.GetCreatureDataId(), id, type, rule, globalRule, out rejectReason))
		{
			LogVoiceRequest(id, type, text, "拦截：" + rejectReason);
			return;
		}
		LogVoiceRequest(id, type, text, "触发播放");
		AudioSystem.Instance.PostEvent(text, ActorComp.Owner, (Nullable)null);
	}

	private static void LogVoiceRequest(int entityId, EMechaAudioType type, string? eventName, string result)
	{
	}

	private void OnEnergyChanged(EFormationAttributeId attrId, float newValue, float oldValue)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (newValue >= oldValue || !((EntityComponent)this).Active || ((ObjectBase)((EntityComponent)this).Entity).Id != Global.BaseCharacter?.EntityId)
		{
			return;
		}
		Nullable config = Config;
		if (!config.HasValue)
		{
			return;
		}
		MechaAudio valueOrDefault = config.GetValueOrDefault();
		float max = FormationAttributeController.Instance.GetMax(attrId);
		if (max <= 0f)
		{
			return;
		}
		double num = 100.0 * (double)newValue / (double)max;
		double num2 = 100.0 * (double)oldValue / (double)max;
		int num3 = int.MaxValue;
		Nullable val = null;
		int lostEnergyEventMapLength = valueOrDefault.LostEnergyEventMapLength;
		for (int i = 0; i < lostEnergyEventMapLength; i++)
		{
			Nullable val2 = valueOrDefault.LostEnergyEventMap(i);
			if (!val2.HasValue)
			{
				continue;
			}
			DicIntString valueOrDefault2 = val2.GetValueOrDefault();
			int key = valueOrDefault2.Key;
			num3 = Math.Min(num3, key);
			if (!(num <= (double)key) || !((double)key < num2))
			{
				continue;
			}
			if (val.HasValue)
			{
				DicIntString value = val.Value;
				if (key >= value.Key)
				{
					continue;
				}
			}
			val = valueOrDefault2;
		}
		if (val.HasValue)
		{
			DicIntString valueOrDefault3 = val.GetValueOrDefault();
			EMechaAudioType type = ((valueOrDefault3.Key == num3) ? EMechaAudioType.EnergyDepleted : EMechaAudioType.LowEnergy);
			PlayVoice(type, valueOrDefault3.Value);
		}
	}

	private void OnDodgeVoice()
	{
		PlayVoice(EMechaAudioType.Dodge);
	}

	private void OnBeDamage(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (victim == ((EntityComponent)this).Entity && damageResult.ChangeLife > 0f && CanPlaySoundEffects())
		{
			AudioSystem.Instance.PostEvent("play_sfx_suikai_mech_behit", ActorComp.Owner, (Nullable)null);
		}
		if (attacker == victim || damageResult.ChangeLife <= 0f || AttributeComponent == null || ((ObjectBase)victim).Id != Global.BaseCharacter?.EntityId)
		{
			return;
		}
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)2);
		float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)3);
		if (ActorComp?.Owner == null || !Config.HasValue || currentValue == 0f)
		{
			return;
		}
		float num = 100f * (currentValue2 / currentValue);
		float num2 = 100f * ((currentValue2 + damageResult.ChangeLife) / currentValue);
		int num3 = 100;
		string text = "";
		int num4 = 0;
		while (true)
		{
			int num5 = num4;
			MechaAudio value = Config.Value;
			if (num5 >= value.LostHealthEventMapLength)
			{
				break;
			}
			value = Config.Value;
			DicIntString value2 = value.LostHealthEventMap(num4).Value;
			int key = value2.Key;
			string value3 = value2.Value;
			if (!(num > (float)key) && !(num2 < (float)key) && num3 > key)
			{
				num3 = key;
				text = value3;
			}
			num4++;
		}
		if (text != "")
		{
			PlayVoice(EMechaAudioType.LowHealth, text);
		}
	}

	private void OnDeath()
	{
		StopSoundEffects();
		PlayVoice(EMechaAudioType.Death);
	}

	private void OnKillTarget(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		if (attacker == ((EntityComponent)this).Entity && victim != ((EntityComponent)this).Entity)
		{
			PlayVoice(EMechaAudioType.KillTarget);
		}
	}

	private void OnFirstEnemyAggro(float distance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Config.HasValue)
		{
			MechaAudio value = Config.Value;
			if (!(distance < (float)value.EnterFightDistance))
			{
				PlayVoice(EMechaAudioType.EnterBattle);
			}
		}
	}

	private void OnWaterTagChanged(int tagId, bool inWater)
	{
		if (((ObjectBase)((EntityComponent)this).Entity).Valid && ((EntityComponent)this).Active && !GameModeModel.Instance.IsTeleport)
		{
			MechaWaterComponent component = ((EntityComponent)this).Entity.GetComponent<MechaWaterComponent>();
			if (component == null || component.CanNotifyWaterTransition)
			{
				PlayVoice(inWater ? EMechaAudioType.EnterWater : EMechaAudioType.LeaveWater);
			}
		}
	}

	private void OnHoverDirectionChanged(int direction)
	{
		if (direction < 0 && CanPlaySoundEffects())
		{
			AudioSystem.Instance.PostEvent("play_sfx_suikai_floatingmode_down_start", ActorComp.Owner, (Nullable)null);
		}
		if (direction != 0)
		{
			PlayVoice((direction > 0) ? EMechaAudioType.HoverUp : EMechaAudioType.HoverDown);
		}
	}

	private void OnUseSkill(int entityId, int skillId, bool isAutonomousProxy)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (entityId != ((ObjectBase)((EntityComponent)this).Entity).Id || !Config.HasValue)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			MechaAudio value = Config.Value;
			if (num2 < value.StuntSkillIdsLength)
			{
				value = Config.Value;
				if (value.StuntSkillIds(num) == skillId)
				{
					PlayVoice(EMechaAudioType.Stunt);
					break;
				}
				num++;
				continue;
			}
			break;
		}
	}

	private void OnOpenTreasureBox(int treasureBoxEntityId)
	{
		if (((ObjectBase)((EntityComponent)this).Entity).Id == Global.BaseCharacter?.EntityId)
		{
			PlayVoice(EMechaAudioType.OpenTreasureBox);
		}
	}

	private void BindRegionTag(string tagName, EMechaAudioType type)
	{
		ITagTask tagTask = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId[tagName], (int _, bool added) =>
		{
			if (added)
			{
				PlayVoice(type);
			}
		});
		if (tagTask != null)
		{
			AudioTagTasks.Add(tagTask);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaAudioComponent mechaAudioComponent = (MechaAudioComponent)(object)componentTemplate;
		Config = mechaAudioComponent.Config;
		if (mechaAudioComponent.AttributeComponent == null)
		{
			AttributeComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AttributeComponent), "AttributeComponent"))
		{
			return false;
		}
		if (mechaAudioComponent.AudioTagTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AudioTagTasks), "AudioTagTasks"))
		{
			return false;
		}
		AudioEventsBound = mechaAudioComponent.AudioEventsBound;
		if (mechaAudioComponent.CollisionActor == null)
		{
			CollisionActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CollisionActor), "CollisionActor"))
		{
			return false;
		}
		if (mechaAudioComponent.CollisionNormal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CollisionNormal), "CollisionNormal"))
		{
			return false;
		}
		if (mechaAudioComponent.CollisionDirection != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CollisionDirection), "CollisionDirection"))
		{
			return false;
		}
		if (mechaAudioComponent.CollisionContacts == null)
		{
			CollisionContacts = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CollisionContacts), "CollisionContacts"))
		{
			return false;
		}
		if (mechaAudioComponent.PreviousCollisionContacts == null)
		{
			PreviousCollisionContacts = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PreviousCollisionContacts), "PreviousCollisionContacts"))
		{
			return false;
		}
		MoveAudioEvent = mechaAudioComponent.MoveAudioEvent;
		MoveAudioHandle = mechaAudioComponent.MoveAudioHandle;
		if (mechaAudioComponent.NonCombatVoiceTags == null)
		{
			NonCombatVoiceTags = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NonCombatVoiceTags), "NonCombatVoiceTags"))
		{
			return false;
		}
		return true;
	}
}
