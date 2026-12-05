using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.Role.Common.Data.Structure;
using AkiClient.Game.Aki.Data.Level.KeepFollowing;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay;
using NpcSitOnChair;
using UnrealEngine;

public class CharacterHoldingHandsComponent : EntityComponent, IStaticVariableResetter
{
	private const int SKILL_ID_INVITATION_START = 401101;

	private const int SKILL_ID_INVITATION_END = 401102;

	public UKuroAnimInstanceChar? AnimInstance;

	public USkeletalMeshComponent? SkelMesh;

	public UTraceSphereElement? TraceElement;

	public CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private CharacterAnimationComponent? AnimComp;

	private BaseUnifiedStateComponent? UnifiedStateComp;

	public BaseMoveComponent? MoveComp;

	private CreatureDataComponent? CreatureDataComp;

	private BaseSkillComponent? SkillComp;

	private HoldingHandsInputLayer? InputLayer;

	private Dictionary<EHandType, HandRuntime> HandRuntimes = new Dictionary<EHandType, HandRuntime>();

	private Dictionary<EHandType, string> RelationKeys = new Dictionary<EHandType, string>();

	private readonly Vector TempVector = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector MovePoint = Vector.Create();

	private bool IsAutonomous;

	private bool IsAcceptingInvitation;

	private HoldingHandsRelation? SavedRelation;

	private TimerHandle? DelayEndInvitationTimer;

	private TimerHandle? TurnEndTimer;

	private TTimerAction? TurnEndAction;

	public bool CanSkillInterrupt = true;

	private bool EventsAdded;

	private bool DisableInputTagAdded;

	private BP_KeepFollowingConfig_C? KeepFollowingConfigInternal;

	private static HoldingHandsParams? CommonParams;

	private static HashSet<long> ListenSkillIds;

	private static List<int> DisableInputTagIds;

	public HoldingHandsParams Params
	{
		get
		{
			if (CommonParams == null)
			{
				CommonParams = LoadCommonParams();
			}
			return CommonParams;
		}
	}

	public BP_KeepFollowingConfig_C? KeepFollowingConfig
	{
		get
		{
			if (KeepFollowingConfigInternal == null && Params.KeepFollowingDa != (TSoftObjectPtr<BP_KeepFollowingConfig_C>)null)
			{
				KeepFollowingConfigInternal = ResourceSystem.Instance.Load<BP_KeepFollowingConfig_C>(((FSoftObjectPtr)Params.KeepFollowingDa).ToAssetPathName(), "KeepFollowingConfig");
			}
			return KeepFollowingConfigInternal;
		}
	}

	public HoldingHandsModel? Model => HoldingHandsModel.Instance;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterHoldingHandsComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CommonParams = null;
		ListenSkillIds = new HashSet<long>();
		ListenSkillIds.Add(401101L);
		ListenSkillIds.Add(401102L);
		DisableInputTagIds = new List<int>();
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攻击"]);
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止技能"]);
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止大招"]);
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止闪避"]);
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象1"]);
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止跳跃"]);
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止攀爬"]);
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["战斗状态.输入限制.禁止幻象2"]);
		DisableInputTagIds.Add(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]);
	}

	public static void ResetStaticDefaultValue()
	{
		CommonParams = null;
		ListenSkillIds = null;
		DisableInputTagIds = null;
	}

	protected override bool OnStart()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		CreatureDataComp = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		EEntityType entityType = CreatureDataComp.GetEntityType();
		if ((int)entityType == 2 && !CreatureDataComp.IsCharacterMonster())
		{
			((EntityComponent)this).Disable("[CharacterHoldingHandsComponent.OnStart]");
			return true;
		}
		IsAutonomous = (int)entityType == 0;
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterAnimationComponent>();
		TagComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		UnifiedStateComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseUnifiedStateComponent>();
		MoveComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseMoveComponent>();
		SkillComp = ((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>();
		CharacterActorComponent? actorComp = ActorComp;
		SkelMesh = ((actorComp != null) ? ((ACharacter)actorComp.Actor).Mesh : null);
		UAnimInstance? obj = AnimComp?.MainAnimInstance;
		AnimInstance = (UKuroAnimInstanceChar?)(object)((obj is UKuroAnimInstanceChar) ? obj : null);
		return true;
	}

	protected override void OnActivate()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (!UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASEROLENPC) && !UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			((EntityComponent)this).Disable("[CharacterHoldingHandsComponent.OnActivate]");
			return;
		}
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		if (creatureDataComp == null)
		{
			return;
		}
		_ = creatureDataComp.HoldHandTargetEntityId;
		if (true && !CreatureDataComp.HoldHandIsFollow)
		{
			string key = CreatureDataComp.GetCreatureDataId().ToString() + CreatureDataComp.HoldHandTargetEntityId;
			EntityHandle? entity = CreatureModel.Instance.GetEntity(CreatureDataComp.HoldHandTargetEntityId);
			object obj;
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterHoldingHandsComponent>() : null);
			}
			CharacterHoldingHandsComponent characterHoldingHandsComponent = (CharacterHoldingHandsComponent)obj;
			if (characterHoldingHandsComponent != null)
			{
				HoldingHandsController.Instance.AddBinding(key, this, characterHoldingHandsComponent, (EHandType)CreatureDataComp.HoldHandType).NoLerpNextUpdate = true;
			}
		}
	}

	protected override bool OnEnd()
	{
		ReleaseAllHands("实体销毁", lerp: true, sendRequest: false);
		TryRemoveEvents();
		return true;
	}

	protected override void OnTick(float deltaTime)
	{
		if (HandRuntimes.Count == 0)
		{
			return;
		}
		EHoldingHandsRoleState roleState = GetRoleState();
		if (roleState == EHoldingHandsRoleState.None)
		{
			foreach (HandRuntime value in HandRuntimes.Values)
			{
				value.LerpAlphas(Params.IkAlphaDamping, deltaTime);
			}
			return;
		}
		if (CheckDisableTags(roleState))
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)83, "[CharacterHoldingHandsComponent] 因DisableTags断开牵手", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			ReleaseAllHands("DisableTags");
		}
		else
		{
			TickTurnInterrupt();
			TickInputLimit(roleState, deltaTime);
		}
	}

	private bool CheckDisableTags(EHoldingHandsRoleState roleState)
	{
		return TagComp.HasAnyTag(Params.DisableTags);
	}

	private void TickInputLimit(EHoldingHandsRoleState roleState, double deltaTime)
	{
		if (roleState == EHoldingHandsRoleState.Leader)
		{
			double num = Params.WalkRotateSpeedMax;
			BaseUnifiedStateComponent? unifiedStateComp = UnifiedStateComp;
			if (unifiedStateComp != null && unifiedStateComp.MoveState == ECharMoveState.Run)
			{
				num = Params.RunRotateSpeedMax;
			}
			double num2 = num * deltaTime / 1000.0;
			MoveComp.SetInputMaxDegree((float)num2);
			if (UnifiedStateComp.MoveState == ECharMoveState.Run)
			{
				MoveComp.SetInputScale((float)Params.InputScaleRun);
			}
			else
			{
				MoveComp.SetInputScale(1f);
			}
		}
		else
		{
			MoveComp.SetInputMaxDegree(0f);
			MoveComp.SetInputScale(1f);
		}
	}

	public HandRuntime GetHandRuntime(EHandType handType)
	{
		if (!HandRuntimes.TryGetValue(handType, out HandRuntime value))
		{
			value = new HandRuntime();
			value.HandType = handType;
			HandRuntimes[handType] = value;
		}
		return value;
	}

	public HoldingHandsRelation? GetRelationByHand(EHandType handType)
	{
		if (!RelationKeys.TryGetValue(handType, out string value))
		{
			return null;
		}
		return Model?.GetRelation(value);
	}

	public HoldingHandsRelation? GetRelationByFollower(CharacterHoldingHandsComponent follower)
	{
		foreach (string value in RelationKeys.Values)
		{
			HoldingHandsRelation holdingHandsRelation = Model?.GetRelation(value);
			if (holdingHandsRelation != null && holdingHandsRelation.Follower == follower && holdingHandsRelation.Leader == this)
			{
				return holdingHandsRelation;
			}
		}
		return null;
	}

	public IkTarget? GetHandIkTarget(EHandType handType)
	{
		if (!HandRuntimes.TryGetValue(handType, out HandRuntime value))
		{
			return null;
		}
		return value.IkTarget;
	}

	public FIKTarget? GetHandIkTargetUe(EHandType handType)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if (!HandRuntimes.TryGetValue(handType, out HandRuntime value))
		{
			return null;
		}
		if (value.IkTarget == null)
		{
			return null;
		}
		if ((UnrealScriptStructProxy)(object)value.IkTargetUe == (UnrealScriptStructProxy)null)
		{
			value.IkTargetUe = new FIKTarget();
		}
		value.IkTargetUe.Location = value.IkTarget.Location.ToUeVectorOld();
		value.IkTargetUe.Rotation = value.IkTarget.Rotation.ToUeQuat();
		value.IkTargetUe.Alpha = (float)value.IkTarget.Alpha;
		return value.IkTargetUe;
	}

	public EHoldingHandsRoleState GetRoleState()
	{
		if (RelationKeys == null || RelationKeys.Count == 0)
		{
			return EHoldingHandsRoleState.None;
		}
		foreach (string value in RelationKeys.Values)
		{
			HoldingHandsRelation holdingHandsRelation = Model?.GetRelation(value);
			if (holdingHandsRelation != null && holdingHandsRelation is Binding)
			{
				if (holdingHandsRelation.Leader == this)
				{
					return EHoldingHandsRoleState.Leader;
				}
				if (holdingHandsRelation.Follower == this)
				{
					return EHoldingHandsRoleState.Follower;
				}
			}
		}
		return EHoldingHandsRoleState.None;
	}

	public bool GetIsHoldingHands()
	{
		return GetRoleState() == EHoldingHandsRoleState.Leader;
	}

	public bool GetIsBeHoldingHands()
	{
		return GetRoleState() == EHoldingHandsRoleState.Follower;
	}

	public bool GetIsAcceptingInvitation()
	{
		return IsAcceptingInvitation;
	}

	public (EHandType, CharacterHoldingHandsComponent?)? GetLeaderInfo()
	{
		foreach (KeyValuePair<EHandType, string> relationKey in RelationKeys)
		{
			HoldingHandsRelation holdingHandsRelation = Model?.GetRelation(relationKey.Value);
			if (holdingHandsRelation != null && holdingHandsRelation.Follower == this)
			{
				return (relationKey.Key, holdingHandsRelation.Leader);
			}
		}
		return null;
	}

	public (EHandType, CharacterHoldingHandsComponent?)? GetFollowerInfo()
	{
		foreach (KeyValuePair<EHandType, string> relationKey in RelationKeys)
		{
			HoldingHandsRelation holdingHandsRelation = Model?.GetRelation(relationKey.Value);
			if (holdingHandsRelation != null && holdingHandsRelation.Leader == this)
			{
				return (relationKey.Key, holdingHandsRelation.Follower);
			}
		}
		return null;
	}

	public bool GetHandReachable(EHandType hand)
	{
		HoldingHandsRelation relationByHand = GetRelationByHand(hand);
		if (relationByHand == null || !(relationByHand is Binding))
		{
			return false;
		}
		return (relationByHand as Binding).Reachable;
	}

	public bool GetIfHanding()
	{
		return GetRoleState() != EHoldingHandsRoleState.None;
	}

	public static double GetMaxReachableDistance(Binding binding)
	{
		return binding.LeaderRuntime.MaxBendLength + binding.FollowerRuntime.MaxBendLength;
	}

	public Vector GetFollowingPosition(CharacterHoldingHandsComponent leader)
	{
		MoveComp?.MoveController.GetFollowingPosition(TempVector, leader.ActorComp);
		return TempVector;
	}

	public void SetBindingsNoLerp()
	{
		foreach (string value in RelationKeys.Values)
		{
			HoldingHandsRelation holdingHandsRelation = Model?.GetRelation(value);
			if (holdingHandsRelation != null && holdingHandsRelation is Binding)
			{
				(holdingHandsRelation as Binding).NoLerpNextUpdate = true;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("key", holdingHandsRelation.Key);
				ref(string, object) reference = ref buffer[1];
				CharacterHoldingHandsComponent? leader = holdingHandsRelation.Leader;
				reference = ("leader", (leader != null) ? new int?(((ObjectBase)((EntityComponent)leader).Entity).Id) : ((int?)null));
				ref(string, object) reference2 = ref buffer[2];
				CharacterHoldingHandsComponent? follower = holdingHandsRelation.Follower;
				reference2 = ("follower", (follower != null) ? new int?(((ObjectBase)((EntityComponent)follower).Entity).Id) : ((int?)null));
				instance.Info((ELogModule)29, (ELogAuthor)83, "[CharacterHoldingHandsComponent.SetAllBindingsNoLerp]", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public static void StartInvitation(Invitation invitation, EHandType leaderHandType)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		CharacterHoldingHandsComponent leader = invitation.Leader;
		CharacterHoldingHandsComponent follower = invitation.Follower;
		leader.RelationKeys[leaderHandType] = invitation.Key;
		follower.RelationKeys[1 - leaderHandType] = invitation.Key;
		Vector actorLocationProxy = follower.ActorComp.ActorLocationProxy;
		Vector actorLocationProxy2 = leader.ActorComp.ActorLocationProxy;
		Vector toLeader = leader.TempVector;
		actorLocationProxy2.Subtraction(actorLocationProxy, toLeader);
		toLeader.Normalize(9.99999993922529E-09);
		toLeader.MultiplyEqual(leader.Params.InvitationDistance);
		actorLocationProxy.Addition(toLeader, leader.MovePoint);
		float value = leader.MoveComp?.CurrentMovementSettings?.WalkSpeed ?? 100f;
		MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
		{
			Index = 0,
			Position = leader.MovePoint,
			MoveState = (EPatrolMoveState)1,
			MoveSpeed = value
		};
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit(moveCharacterPoint),
			Navigation = false,
			IsFly = false,
			DebugMode = true,
			Loop = false,
			Callback = (ELevelEventState result) =>
			{
				if (result == ELevelEventState.Success)
				{
					leader.MoveComp.StopMoveNew("CharacterHoldingHandsComponent.StartInvitation");
					Vector actorLocationProxy3 = follower.ActorComp.ActorLocationProxy;
					Vector actorLocationProxy4 = leader.ActorComp.ActorLocationProxy;
					Vector tempVector = leader.TempVector2;
					actorLocationProxy3.Subtraction(actorLocationProxy4, tempVector);
					tempVector.Normalize(9.99999993922529E-09);
					tempVector.Multiply(-1.0, toLeader);
					follower.TurnToTarget(toLeader, 0.0);
					leader.TurnToTarget(tempVector, 10.0, () =>
					{
						leader.SkillComp?.BeginSkill(401101, new SkillParam
						{
							Reason = "开始牵手邀约"
						});
					});
				}
				else
				{
					leader.MoveComp.StopMoveNew("CharacterHoldingHandsComponent.StartInvitation");
					leader.ReleaseAllHands("邀请时Leader移动失败");
					Log.Instance.Info((ELogModule)29, (ELogAuthor)83, "[CharacterHoldingHandsComponent] Leader无法走到邀请点，退出牵手", new ReadOnlySpan<(string, object)>(("leader", (object)((ObjectBase)((EntityComponent)leader).Entity).Id)));
				}
			},
			TurnSpeed = leader.Params.InvitationTurnSpeed,
			ReturnTimeoutFailed = 2f,
			ReturnFalseWhenNavigationFailed = false,
			Distance = leader.Params.InvitationDistanceTolerance
		};
		if (leader.SkillComp != null)
		{
			leader.SkillComp.StopAllSkills("牵手邀请");
		}
		leader.MoveComp.MoveAlongPath(config, "CharacterHoldingHandsComponent.StartInvitation");
		leader.AddOrRemoveInvitationTags(add: true, EHoldingHandsRoleState.Leader);
	}

	public void FollowerAccept()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		foreach (string value in RelationKeys.Values)
		{
			Invitation invitation = (Invitation)(Model?.GetRelation(value));
			if (invitation == null || invitation.Follower == null || invitation.Leader == null)
			{
				continue;
			}
			CharacterHoldingHandsComponent follower = invitation.Follower;
			follower.IsAcceptingInvitation = true;
			if (follower.DelayEndInvitationTimer != null)
			{
				follower.DelayEndInvitationTimer.Remove();
			}
			follower.DelayEndInvitationTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
			{
				if (follower != null)
				{
					if (follower.DelayEndInvitationTimer != null)
					{
						follower.DelayEndInvitationTimer.Remove();
						follower.DelayEndInvitationTimer = null;
					}
					follower.ReleaseAllHands("邀请时未触发AN");
					follower.IsAcceptingInvitation = false;
					Log.Instance.Error((ELogModule)29, (ELogAuthor)83, "[CharacterHoldingHandsComponent] Follower邀请接受AN未触发，退出牵手", new ReadOnlySpan<(string, object)>(("follower", (object)((ObjectBase)((EntityComponent)follower).Entity).Id)));
				}
			}), 3000f, (Stat)null, (string)null, true, 1f);
			break;
		}
	}

	public void InvitationToBinding()
	{
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		foreach (string value in RelationKeys.Values)
		{
			Invitation invitation = (Invitation)(Model?.GetRelation(value));
			if (invitation == null || invitation.Follower == null || invitation.Leader == null)
			{
				continue;
			}
			CharacterHoldingHandsComponent follower = invitation.Follower;
			CharacterHoldingHandsComponent leader = invitation.Leader;
			if (follower.DelayEndInvitationTimer != null)
			{
				follower.DelayEndInvitationTimer.Remove();
				follower.DelayEndInvitationTimer = null;
			}
			follower.IsAcceptingInvitation = false;
			HoldingHandsController.Instance.AddBinding(invitation.Key, leader, follower, invitation.LeaderHandType, invitation: true);
			leader.SkillComp?.EndSkill(401101, "牵手邀请结束");
			invitation.Leader.SkillComp?.BeginSkill(401102, new SkillParam
			{
				Reason = "牵手邀请结束回到站立"
			});
			Vector actorLocationProxy = follower.ActorComp.ActorLocationProxy;
			Vector actorLocationProxy2 = leader.ActorComp.ActorLocationProxy;
			Vector tempVector = leader.TempVector;
			actorLocationProxy.Subtraction(actorLocationProxy2, tempVector);
			tempVector.Normalize(9.99999993922529E-09);
			tempVector.MultiplyEqual(leader.Params.InvitationEndDistance);
			actorLocationProxy2.Addition(tempVector, follower.MovePoint);
			((EntityComponent)follower).Entity.GetComponent<BaseUnifiedStateComponent>()?.SetMoveState(ECharMoveState.Walk);
			MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
			{
				Index = 0,
				Position = follower.MovePoint,
				MoveState = (EPatrolMoveState)1,
				MoveSpeed = leader.Params.InvitationEndMoveSpeed
			};
			MoveCharacterConfig moveCharacterConfig = new MoveCharacterConfig();
			moveCharacterConfig.Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)new MoveCharacterPoint[1] { moveCharacterPoint });
			moveCharacterConfig.Navigation = false;
			moveCharacterConfig.IsFly = false;
			moveCharacterConfig.DebugMode = true;
			moveCharacterConfig.Loop = false;
			moveCharacterConfig.Callback = (ELevelEventState result) =>
			{
				if (result != ELevelEventState.Success)
				{
					follower.MoveComp.StopMoveNew("CharacterHoldingHandsComponent.FollowerAccept");
					follower.ReleaseAllHands("邀请时Follower移动失败");
					Log.Instance.Info((ELogModule)29, (ELogAuthor)83, "[CharacterHoldingHandsComponent] Follower无法走到结束邀请点，退出牵手", new ReadOnlySpan<(string, object)>(("follower", (object)((ObjectBase)((EntityComponent)follower).Entity).Id)));
				}
			};
			moveCharacterConfig.ReturnTimeoutFailed = 2f;
			moveCharacterConfig.ReturnFalseWhenNavigationFailed = false;
			moveCharacterConfig.Distance = leader.Params.InvitationEndDistanceTolerance;
			MoveCharacterConfig config = moveCharacterConfig;
			follower.MoveComp.MoveAlongPath(config, "CharacterHoldingHandsComponent.FollowerAccept");
			break;
		}
	}

	public void OnInvitationAnimEnd()
	{
		foreach (string value in RelationKeys.Values)
		{
			HoldingHandsRelation binding = Model?.GetRelation(value);
			if (binding != null && binding is Binding && binding.Follower != null && binding.Leader != null)
			{
				CharacterHoldingHandsComponent? leader = binding.Leader;
				CharacterHoldingHandsComponent follower = binding.Follower;
				Vector actorLocationProxy = leader.ActorComp.ActorLocationProxy;
				Vector actorLocationProxy2 = follower.ActorComp.ActorLocationProxy;
				Vector tempVector = TempVector;
				actorLocationProxy2.Subtraction(actorLocationProxy, tempVector);
				Vector actorUpProxy = leader.ActorComp.ActorUpProxy;
				Vector tempVector2 = TempVector2;
				Vector.CrossProduct(tempVector, actorUpProxy, tempVector2);
				tempVector2.Normalize(9.99999993922529E-09);
				if (binding.LeaderHandType == EHandType.Left)
				{
					tempVector2.MultiplyEqual(-1.0);
				}
				follower.TurnToTarget(tempVector2, 0.0);
				leader.TurnToTarget(tempVector2, 0.0, () =>
				{
					OnInvitationEndTurnComplete((Binding)binding);
				});
				break;
			}
		}
	}

	private static void OnInvitationEndTurnComplete(Binding binding)
	{
		if (binding != null && binding != null && binding.Follower != null && binding.Leader != null)
		{
			CharacterHoldingHandsComponent leader = binding.Leader;
			CharacterHoldingHandsComponent follower = binding.Follower;
			if (leader.TurnEndTimer != null)
			{
				leader.TurnEndTimer.Remove();
				leader.TurnEndTimer = null;
			}
			EventSystem.Instance.Emit(EEventName.ForceReleaseInput, "进入牵手状态");
			leader.OnEnterHoldingHands(binding.LeaderHandType);
			follower.OnEnterHoldingHands(binding.FollowerHandType);
			if (follower.KeepFollowingConfig != null)
			{
				follower.MoveComp?.MoveController.StartKeepFollowingWithDataAsset(leader.ActorComp, follower.KeepFollowingConfig, binding.FollowerHandType);
			}
		}
	}

	private void TurnToTarget(Vector facing, double minAngle, Action? onEnd = null)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected Obj, but got Unknown
		double num = facing.HeadingAngle() * 57.295780181884766;
		double num2 = ActorComp.ActorRotationProxy.Yaw;
		double num3 = Math.Abs(num - num2);
		num3 = ((num3 > 180.0) ? (360.0 - num3) : num3);
		if (num3 < minAngle)
		{
			onEnd?.Invoke();
			return;
		}
		ActorComp.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)facing), clearGravityDirect: true);
		ActorComp.SetOverrideTurnSpeed(Params.InvitationTurnSpeed);
		if (onEnd != null)
		{
			double num4 = num3 / (double)Params.InvitationTurnSpeed * 1000.0 + (double)((num3 > 45.0) ? 500 : 0);
			if (TurnEndTimer != null && TurnEndTimer.Valid())
			{
				TurnEndTimer.Remove();
			}
			TurnEndAction = OnEndAction;
			TurnEndTimer = TimerSystem.FlowTimeInstance.Delay(TurnEndAction, (float)num4, (Stat)null, (string)null, true, 1f);
		}
		void OnEndAction(float deltaTime)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			onEnd();
			ActorComp?.SetActorRotation(ActorComp.InputRotatorProxy.ToUeRotator(), "牵手邀请转向目标", sweep: false);
		}
	}

	private void TickTurnInterrupt()
	{
		if (TurnEndTimer == null || !TurnEndTimer.Valid())
		{
			return;
		}
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp != null && moveComp.HasMoveInput)
		{
			TurnEndTimer.Remove();
			TurnEndTimer = null;
			TTimerAction? turnEndAction = TurnEndAction;
			if (turnEndAction != null)
			{
				turnEndAction.Invoke(0f);
			}
			TurnEndAction = null;
		}
	}

	public void OnAddBinding(EHandType handType, string bindingKey, bool invitation = false)
	{
		RelationKeys[handType] = bindingKey;
		HandRuntime handRuntime = GetHandRuntime(handType);
		handRuntime.InBind = true;
		if (handRuntime.IkTarget == null)
		{
			handRuntime.IkTarget = new IkTarget();
		}
		if (!invitation)
		{
			OnEnterHoldingHands(handType);
		}
	}

	public void OnEnterHoldingHands(EHandType handType)
	{
		EHoldingHandsRoleState roleState = GetRoleState();
		if (roleState != EHoldingHandsRoleState.None)
		{
			SetDisableInputTags(add: false);
			AddOrRemoveInvitationTags(add: false, roleState);
			AddOrRemoveBindingTags(add: true, roleState);
			switch (roleState)
			{
			case EHoldingHandsRoleState.Leader:
				MoveComp.CharacterMovement.HitPriority = Params.LeaderHitPriority;
				MoveComp.CharacterMovement.Mass = Params.LeaderMass;
				break;
			case EHoldingHandsRoleState.Follower:
				MoveComp.CharacterMovement.HitPriority = Params.FollowerHitPriority;
				MoveComp.CharacterMovement.Mass = Params.FollowerMass;
				break;
			}
			EventSystem.Instance.Emit(EEventName.CharHoldingHandsChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, p2: true, roleState, handType);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharHoldingHandsChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, p2: true, roleState, handType);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("entityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("roleState", roleState);
			buffer[2] = ("handType", handType);
			instance.Info((ELogModule)29, (ELogAuthor)43, "[CharacterHoldingHandsComponent] 进入牵手状态", (ReadOnlySpan<(string, object)>)buffer);
			if (IsAutonomous)
			{
				CreateInputLayer();
			}
			TryAddEvents();
		}
	}

	public void ReleaseAllHands(string reason = "", bool lerp = false, bool sendRequest = true)
	{
		foreach (string value in RelationKeys.Values)
		{
			HoldingHandsController.Instance.RequestReleaseHands(value, reason, lerp, sendRequest);
		}
		SetDisableInputTags(add: false);
		if (SavedRelation != null)
		{
			SavedRelation.Follower?.SetDisableInputTags(add: false);
			SavedRelation.Leader?.SetDisableInputTags(add: false);
		}
	}

	public void OnDeleteRelation(EHandType handType, bool isLeader, bool lerp = true)
	{
		HoldingHandsRelation? relationByHand = GetRelationByHand(handType);
		RelationKeys.Remove(handType);
		bool flag = relationByHand is Binding;
		if (flag)
		{
			HandRuntime handRuntime = GetHandRuntime(handType);
			handRuntime.InBind = false;
			handRuntime.TargetAlpha = 0f;
			if (!lerp && handRuntime.IkTarget != null)
			{
				handRuntime.IkTarget.Alpha = 0.0;
			}
		}
		OnExitHoldingHands(isLeader, handType, flag);
	}

	private void OnExitHoldingHands(bool isLeader, EHandType handType, bool isBinding)
	{
		EHoldingHandsRoleState eHoldingHandsRoleState = ((!isLeader) ? EHoldingHandsRoleState.Follower : EHoldingHandsRoleState.Leader);
		SetDisableInputTags(add: false);
		AddOrRemoveBindingTags(add: false, eHoldingHandsRoleState);
		AddOrRemoveInvitationTags(add: false, eHoldingHandsRoleState);
		if (DelayEndInvitationTimer != null)
		{
			DelayEndInvitationTimer.Remove();
			DelayEndInvitationTimer = null;
		}
		if (TurnEndTimer != null && TurnEndTimer.Valid())
		{
			TurnEndTimer.Remove();
			TurnEndTimer = null;
		}
		IsAcceptingInvitation = false;
		if (isLeader)
		{
			SkillComp?.EndSkill(401101, "退出牵手");
		}
		else
		{
			MoveComp?.MoveController.StopKeepHoldingHands();
		}
		if (isBinding)
		{
			OnReachable(reachable: false, handType);
			MoveComp.SetInputMaxDegree(0f);
			MoveComp.SetInputScale(1f);
			MoveComp.ResetHitPriorityAndGoThrough();
			MoveComp.ResetMass();
			EventSystem.Instance.Emit(EEventName.CharHoldingHandsChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, p2: false, eHoldingHandsRoleState, handType);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharHoldingHandsChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, p2: false, eHoldingHandsRoleState, handType);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("entityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("roleState", eHoldingHandsRoleState);
			buffer[2] = ("handType", handType);
			instance.Info((ELogModule)29, (ELogAuthor)43, "[CharacterHoldingHandsComponent] 退出牵手状态", (ReadOnlySpan<(string, object)>)buffer);
			if (IsAutonomous)
			{
				RemoveInputLayer();
			}
		}
		TryRemoveEvents();
	}

	private void AddOrRemoveInvitationTags(bool add, EHoldingHandsRoleState roleState)
	{
		if (roleState != EHoldingHandsRoleState.Leader)
		{
			return;
		}
		if (add)
		{
			foreach (int invitingTag in Params.InvitingTags)
			{
				TagComp?.AddTag(invitingTag);
			}
			return;
		}
		foreach (int invitingTag2 in Params.InvitingTags)
		{
			TagComp?.RemoveTag(invitingTag2);
		}
	}

	private void AddOrRemoveBindingTags(bool add, EHoldingHandsRoleState roleState)
	{
		List<int> list = null;
		switch (roleState)
		{
		case EHoldingHandsRoleState.Leader:
			list = Params.LeadingTags;
			break;
		case EHoldingHandsRoleState.Follower:
			list = Params.FollowingTags;
			break;
		}
		if (list == null)
		{
			return;
		}
		if (add)
		{
			foreach (int item in list)
			{
				TagComp?.AddTag(item);
			}
			return;
		}
		foreach (int item2 in list)
		{
			TagComp?.RemoveTag(item2);
		}
	}

	public void OnReachable(bool reachable, EHandType handType)
	{
		int reachableTag = Params.ReachableTag;
		if (reachable)
		{
			TagComp?.AddTag(reachableTag);
			EnableAdditiveArmAnim(enable: true, handType);
		}
		else
		{
			TagComp?.RemoveTag(reachableTag);
			EnableAdditiveArmAnim(enable: false, handType);
		}
	}

	private void EnableAdditiveArmAnim(bool enable, EHandType handType)
	{
		int value = ((handType == EHandType.Right) ? GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.叠加层仅右手"] : GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.叠加层仅左手"]);
		if (enable)
		{
			TagComp?.AddTag(value);
		}
		else
		{
			TagComp?.RemoveTag(value);
		}
		if (AnimComp != null)
		{
			if (handType == EHandType.Right)
			{
				AnimComp.EnableRightArmBlend = enable;
			}
			else
			{
				AnimComp.EnableLeftArmBlend = enable;
			}
		}
	}

	public void OnlyStopAiMove()
	{
		MoveComp?.MoveController.StopKeepHoldingHands();
	}

	public void OnlyStartAiMove()
	{
		(EHandType, CharacterHoldingHandsComponent)? leaderInfo = GetLeaderInfo();
		if (leaderInfo.HasValue && leaderInfo.Value.Item2 != null && leaderInfo.Value.Item2.ActorComp != null && KeepFollowingConfig != null)
		{
			MoveComp?.MoveController.StartKeepFollowingWithDataAsset(leaderInfo.Value.Item2.ActorComp, KeepFollowingConfig, leaderInfo.Value.Item1);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)46, "[CharacterHoldingHandsComponent]OnlyStartAiMove成功", new ReadOnlySpan<(string, object)>(("entityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		}
	}

	public void TryAddEvents()
	{
		if (!EventsAdded)
		{
			EventSystem.Instance.AddWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnSkillEnd);
			EventSystem.Instance.Add<int, int>(EEventName.CharInterruptSkill, OnSillEndByInterrupt);
			EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.TeleportStart, OnTeleportStart);
			if (IsAutonomous)
			{
				EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			}
			EventsAdded = true;
		}
	}

	public void TryRemoveEvents()
	{
		if (EventsAdded)
		{
			EventSystem.Instance.RemoveWithTarget<int, int>(((EntityComponent)this).Entity, EEventName.OnSkillEnd, OnSkillEnd);
			EventSystem.Instance.Remove<int, int>(EEventName.CharInterruptSkill, OnSillEndByInterrupt);
			EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.TeleportStart, OnTeleportStart);
			if (IsAutonomous)
			{
				EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			}
			EventsAdded = false;
		}
	}

	private void OnSkillEnd(int entityId, int skillId)
	{
		if (ListenSkillIds.Contains(skillId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityId", entityId);
			buffer[1] = ("skillId", skillId);
			instance.Info((ELogModule)29, (ELogAuthor)83, "[CharacterHoldingHandsComponent.OnSkillEnd]", (ReadOnlySpan<(string, object)>)buffer);
			if (skillId == 401102)
			{
				OnInvitationAnimEnd();
			}
		}
	}

	private void OnSillEndByInterrupt(int entityId, int skillId)
	{
		if (entityId == ((ObjectBase)((EntityComponent)this).Entity).Id && ListenSkillIds.Contains(skillId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("entityId", entityId);
			buffer[1] = ("skillId", skillId);
			instance.Info((ELogModule)29, (ELogAuthor)83, "[CharacterHoldingHandsComponent.OnSillEndByInterrupt]", (ReadOnlySpan<(string, object)>)buffer);
			if (CanSkillInterrupt)
			{
				ReleaseAllHands("邀请技能被打断");
			}
		}
	}

	protected void OnStateInherit(Entity other, bool notInheritMoveAndAnim)
	{
		if ((other == null || !((ObjectBase)other).Valid) | notInheritMoveAndAnim)
		{
			return;
		}
		CharacterHoldingHandsComponent component = other.GetComponent<CharacterHoldingHandsComponent>();
		if (component == null)
		{
			return;
		}
		foreach (KeyValuePair<EHandType, string> relationKey in RelationKeys)
		{
			EHandType key = relationKey.Key;
			string value = relationKey.Value;
			HoldingHandsRelation holdingHandsRelation = Model?.GetRelation(value);
			if (holdingHandsRelation == null)
			{
				continue;
			}
			bool flag = holdingHandsRelation is Binding;
			bool isLeader = false;
			if (holdingHandsRelation.Follower == this)
			{
				holdingHandsRelation.Follower = component;
				if (flag)
				{
					(holdingHandsRelation as Binding).FollowerRuntime = component.GetHandRuntime(key);
					(holdingHandsRelation as Binding).FollowerRuntime.IkTarget.Alpha = 1.0;
				}
			}
			else if (holdingHandsRelation.Leader == this)
			{
				holdingHandsRelation.Leader = component;
				if (flag)
				{
					(holdingHandsRelation as Binding).LeaderRuntime = component.GetHandRuntime(key);
					(holdingHandsRelation as Binding).LeaderRuntime.IkTarget.Alpha = 1.0;
				}
				isLeader = true;
			}
			component.OnAddBinding(key, value);
			OnDeleteRelation(key, isLeader, lerp: false);
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		ReleaseAllHands("换人");
	}

	private void OnTeleportStart(bool _)
	{
		ReleaseAllHands("传送开始");
	}

	public bool CheckObstacle(CharacterHoldingHandsComponent other)
	{
		if (ActorComp == null || other.ActorComp == null)
		{
			return false;
		}
		if (TraceElement == null)
		{
			CreateTraceElement();
		}
		TempVector.DeepCopy(ActorComp.ActorLocationProxy);
		TempVector2.DeepCopy(ActorComp.ActorUpProxy);
		TempVector2.MultiplyEqual((double)ActorComp.HalfHeight);
		TempVector.AdditionEqual(TempVector2);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)TempVector);
		TempVector.DeepCopy(other.ActorComp.ActorLocationProxy);
		TempVector2.DeepCopy(other.ActorComp.ActorUpProxy);
		TempVector2.MultiplyEqual((double)other.ActorComp.HalfHeight);
		TempVector.AdditionEqual(TempVector2);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)TempVector);
		return TraceElementCommon.Instance.SphereTrace(TraceElement, "CharacterHoldingHandsComponent.CheckBindingObstacle");
	}

	public void CreateTraceElement()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		TraceElement = new UTraceSphereElement();
		((UTraceBaseElement)TraceElement).bIsSingle = true;
		((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
		((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)ActorComp.Owner;
		TraceElement.Radius = 10f;
		((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
	}

	public static HoldingHandsParams LoadCommonParams()
	{
		string text = "/Game/Aki/Character/Role/Common/Data/DA/DA_HoldingHandsCommon.DA_HoldingHandsCommon";
		BP_HoldingHandsConfig_C bP_HoldingHandsConfig_C = ResourceSystem.Instance.Load<BP_HoldingHandsConfig_C>(text, "js_undefined");
		if (bP_HoldingHandsConfig_C == null || !((UnrealObject)bP_HoldingHandsConfig_C).IsValid())
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)83, "[CharacterHoldingHandsComponent.LoadCommonParams] 获取牵手参数DA失败", new ReadOnlySpan<(string, object)>(("DaPath", (object)text)));
			return new HoldingHandsParams();
		}
		return CommonParams = new HoldingHandsParams(bP_HoldingHandsConfig_C);
	}

	private void CreateInputLayer()
	{
		if (InputLayer != null)
		{
			RemoveInputLayer();
		}
		InputLayer = InputController.Instance.CreateInputLayer(EInputLayer.HoldingHands) as HoldingHandsInputLayer;
		InputLayer.Init(this);
		InputController.Instance.AddInputLayer(((ObjectBase)((EntityComponent)this).Entity).Id, InputLayer);
	}

	private void RemoveInputLayer()
	{
		if (InputLayer != null)
		{
			InputController.Instance.RemoveInputLayer(InputLayer);
			InputLayer.Clear();
			InputLayer = null;
		}
	}

	public double GetLongPressDuration(EInputAction actionType)
	{
		if ((byte)actionType == 6)
		{
			return Params.LongPressDuration;
		}
		return 0.0;
	}

	public bool IsHoldingAction(EInputAction actionType)
	{
		if (InputLayer != null)
		{
			return InputLayer.IsHoldingAction(actionType);
		}
		return false;
	}

	public HoldingHandsRelation? OnLeaderSitDown()
	{
		if (SavedRelation != null)
		{
			return SavedRelation;
		}
		foreach (string value in RelationKeys.Values)
		{
			HoldingHandsRelation relation = Model?.GetRelation(value);
			if (relation == null || !(relation is Binding) || relation.Follower == null)
			{
				continue;
			}
			SavedRelation = relation;
			relation.Follower.SavedRelation = relation;
			CharacterActionComponent actionComp = ((EntityComponent)this).Entity.GetComponent<CharacterActionComponent>();
			if (actionComp != null)
			{
				actionComp.OnLeaveSitDown = () =>
				{
					actionComp.OnLeaveSitDown = null;
					if (relation != null)
					{
						relation.Leader?.SetDisableInputTags(add: false);
						relation.Follower?.SetDisableInputTags(add: false);
						if (!relation.IsValid())
						{
							relation.Leader?.ClearSavedRelation();
							relation.Follower?.ClearSavedRelation();
						}
						else if (!relation.Follower.IsSitDown())
						{
							relation.Leader.OnLeaderAndFollowerStandUp();
						}
					}
				};
			}
			HoldingHandsController.Instance.RequestReleaseHands(value, "坐下临时断开", lerp: false, sendRequest: false);
			SetDisableInputTags();
			relation.Follower.SetDisableInputTags();
			return relation;
		}
		return null;
	}

	public void ClearSavedRelation()
	{
		SavedRelation = null;
	}

	public void OnLeaderAndFollowerStandUp()
	{
		if (SavedRelation != null)
		{
			if (SavedRelation.IsValid())
			{
				HoldingHandsController.Instance.AddBinding(SavedRelation.Key, SavedRelation.Leader, SavedRelation.Follower, SavedRelation.LeaderHandType);
			}
			if (SavedRelation.Follower != null)
			{
				SavedRelation.Follower.ClearSavedRelation();
			}
			ClearSavedRelation();
		}
	}

	public bool IsSitDown()
	{
		Entity entity = ((EntityComponent)this).Entity;
		CharacterActionComponent characterActionComponent = ((entity != null) ? entity.GetComponent<CharacterActionComponent>() : null);
		if (characterActionComponent != null)
		{
			return characterActionComponent.IsSitDown;
		}
		Entity entity2 = ((EntityComponent)this).Entity;
		NpcSitOnChairComponent npcSitOnChairComponent = ((entity2 != null) ? entity2.GetComponent<NpcSitOnChairComponent>() : null);
		if (npcSitOnChairComponent != null)
		{
			return npcSitOnChairComponent.Phase != NpcSitOnChair.ETaskPhase.None;
		}
		return false;
	}

	public bool IsSitDownWithHoldingHands()
	{
		if (SavedRelation != null)
		{
			return IsSitDown();
		}
		return false;
	}

	public Entity? GetHoldingHandsOtherEntity()
	{
		if (IsSitDownWithHoldingHands())
		{
			Entity entity = ((EntityComponent)SavedRelation.Leader).Entity;
			Entity entity2 = ((EntityComponent)SavedRelation.Follower).Entity;
			if (((EntityComponent)this).Entity != entity)
			{
				return entity;
			}
			return entity2;
		}
		return GetRoleState() switch
		{
			EHoldingHandsRoleState.Follower => ((EntityComponent)GetLeaderInfo().Value.Item2).Entity, 
			EHoldingHandsRoleState.Leader => ((EntityComponent)GetFollowerInfo().Value.Item2).Entity, 
			_ => (Entity?)null, 
		};
	}

	public void SetDisableInputTags(bool add = true)
	{
		if (TagComp == null)
		{
			return;
		}
		if (add && !DisableInputTagAdded)
		{
			foreach (int disableInputTagId in DisableInputTagIds)
			{
				TagComp?.AddTag(disableInputTagId);
				DisableInputTagAdded = true;
			}
		}
		if (add || !DisableInputTagAdded)
		{
			return;
		}
		foreach (int disableInputTagId2 in DisableInputTagIds)
		{
			TagComp?.RemoveTag(disableInputTagId2);
			DisableInputTagAdded = false;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterHoldingHandsComponent characterHoldingHandsComponent = (CharacterHoldingHandsComponent)(object)componentTemplate;
		if (characterHoldingHandsComponent.AnimInstance == null)
		{
			AnimInstance = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimInstance), "AnimInstance"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.SkelMesh == null)
		{
			SkelMesh = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkelMesh), "SkelMesh"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.TraceElement == null)
		{
			TraceElement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceElement), "TraceElement"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.UnifiedStateComp == null)
		{
			UnifiedStateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComp), "UnifiedStateComp"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.InputLayer == null)
		{
			InputLayer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputLayer), "InputLayer"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.HandRuntimes == null)
		{
			HandRuntimes = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HandRuntimes), "HandRuntimes"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.RelationKeys == null)
		{
			RelationKeys = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RelationKeys), "RelationKeys"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.TempVector != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.TempVector2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.MovePoint != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovePoint), "MovePoint"))
		{
			return false;
		}
		IsAutonomous = characterHoldingHandsComponent.IsAutonomous;
		IsAcceptingInvitation = characterHoldingHandsComponent.IsAcceptingInvitation;
		if (characterHoldingHandsComponent.SavedRelation == null)
		{
			SavedRelation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SavedRelation), "SavedRelation"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.DelayEndInvitationTimer == null)
		{
			DelayEndInvitationTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DelayEndInvitationTimer), "DelayEndInvitationTimer"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.TurnEndTimer == null)
		{
			TurnEndTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TurnEndTimer), "TurnEndTimer"))
		{
			return false;
		}
		if (characterHoldingHandsComponent.TurnEndAction == null)
		{
			TurnEndAction = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TurnEndAction), "TurnEndAction"))
		{
			return false;
		}
		CanSkillInterrupt = characterHoldingHandsComponent.CanSkillInterrupt;
		EventsAdded = characterHoldingHandsComponent.EventsAdded;
		DisableInputTagAdded = characterHoldingHandsComponent.DisableInputTagAdded;
		if (characterHoldingHandsComponent.KeepFollowingConfigInternal == null)
		{
			KeepFollowingConfigInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)KeepFollowingConfigInternal), "KeepFollowingConfigInternal"))
		{
			return false;
		}
		return true;
	}
}
