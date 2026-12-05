using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

public class GameplayAbilityVisionShowNew : GameplayAbilityVisionBase, IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRemoveSummonVision_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public GameplayAbilityVisionShowNew _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Expected Obj, but got Unknown
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameplayAbilityVisionShowNew gameplayAbilityVisionShowNew = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0158;
				}
				if (TimerSystem.Instance.Has(gameplayAbilityVisionShowNew.RemoveEntityHandle))
				{
					TimerSystem.Instance.Remove(gameplayAbilityVisionShowNew.RemoveEntityHandle);
					gameplayAbilityVisionShowNew.RemoveEntityHandle = null;
				}
				if (gameplayAbilityVisionShowNew.VisionCreatureDataId.HasValue && _visionEntity != null && _visionEntity.Valid)
				{
					int playerId = CreatureModel.Instance.GetPlayerId();
					WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
					long? num2 = ((playerEntity == null) ? ((long?)null) : ((Entity)playerEntity).GetComponent<CreatureDataComponent>()?.GetCreatureDataId());
					RemoveSummonEntityRequest val2 = RemoveSummonEntityRequest.Create();
					val2.RemoveEntityIds.Add(_visionEntity.CreatureDataId);
					val2.RemoveType = (ERemoveEntityType)0;
					val2.SkillId = 210008;
					val2.SummonerId = num2.Value;
					val = Net.Instance.CallAsync((ERequestMessageId)17165, (IMessage)(object)val2, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRemoveSummonVision_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_0158;
				}
				gameplayAbilityVisionShowNew.OnceCallSummonEndCb();
				result = false;
				goto end_IL_000e;
				IL_0158:
				RemoveSummonEntityResponse val3 = (RemoveSummonEntityResponse)val.GetResult();
				if ((int)val3.ErrCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrCode, (EResponseMessageId)28927);
					result = false;
				}
				else
				{
					gameplayAbilityVisionShowNew.VisionCreatureDataId = null;
					_visionEntity = null;
					gameplayAbilityVisionShowNew.VisionActorComp = null;
					gameplayAbilityVisionShowNew.VisionSkillComponent = null;
					gameplayAbilityVisionShowNew.PlayerBuffComp?.RemoveBuff(70067005L, 1, "GameplayAbilityVisionShowNew");
					gameplayAbilityVisionShowNew.RemoveEvent();
					gameplayAbilityVisionShowNew.OnceCallSummonEndCb();
					result = true;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSummonRequestInternal_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Summon3Request request;

		public long newEntityServerEntityId;

		public GameplayAbilityVisionShowNew _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Expected Obj, but got Unknown
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GameplayAbilityVisionShowNew gameplayAbilityVisionShowNew = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)29752, (IMessage)(object)request, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSummonRequestInternal_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Summon3Response val2 = (Summon3Response)val.GetResult();
				if ((int)val2.ErrorCode != 0)
				{
					CreatureController.Instance.RemoveEntity(newEntityServerEntityId, "GameplayAbilityVisionShowNew", (ERemoveEntityType)0);
					if (_waitVisionTask != null)
					{
						_waitVisionTask.Cancel();
					}
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, (EResponseMessageId)25946);
					gameplayAbilityVisionShowNew.PlayerBuffComp?.RemoveBuff(70067005L, 1, "GameplayAbilityVisionShowNew");
					gameplayAbilityVisionShowNew.RemoveEvent();
				}
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string CREATE_VISION_EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/Common/Vision/DA_Fx_Group_Vision_Summon_Loop.DA_Fx_Group_Vision_Summon_Loop";

	private const long CANNOT_SHOW_VISION_BUFF_ID = 70067005L;

	private static WaitEntityTask? _waitVisionTask;

	protected bool HasNoNewTag = true;

	private bool IsWorldInteractable;

	private int? VisionEffectHandleId;

	private long? VisionCreatureDataId;

	private CharacterGameplayCueComponent? VisionCueComponent;

	private TimerHandle? RemoveEntityHandle;

	private BaseTagComponent? CurMotorTagComp;

	private Action? SummonEndCb;

	private static EntityHandle? _visionEntity;

	private CharacterActorComponent? VisionActorComp;

	private CharacterSkillComponent? VisionSkillComponent;

	private ITagTask? WaitSummonTagRemoveTask;

	private int CueHandle;

	private int? BulletEntityId;

	private static readonly int _disableVisionTag;

	private static readonly int _visionSkillTag;

	protected Entity? PlayerEntity
	{
		get
		{
			int playerId = CreatureModel.Instance.GetPlayerId();
			return (Entity?)(object)FormationDataController.Instance.GetPlayerEntity(playerId);
		}
	}

	protected BaseTagComponent? PlayerTagComp
	{
		get
		{
			Entity? playerEntity = PlayerEntity;
			if (playerEntity == null)
			{
				return null;
			}
			return playerEntity.GetComponent<BaseTagComponent>();
		}
	}

	protected BaseBuffComponent? PlayerBuffComp
	{
		get
		{
			Entity? playerEntity = PlayerEntity;
			if (playerEntity == null)
			{
				return null;
			}
			return playerEntity.GetComponent<BaseBuffComponent>();
		}
	}

	private BaseTagComponent? MotorcycleTagComp
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Invalid comparison between Unknown and I4
			CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
			if (characterActorComponent == null)
			{
				return null;
			}
			CharacterDriveVehicleComponent characterDriveVehicleComponent = ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>();
			if (characterDriveVehicleComponent == null || (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() != 5)
			{
				return null;
			}
			Entity? vehicleEntity = characterDriveVehicleComponent.VehicleEntity;
			BaseTagComponent baseTagComponent = ((vehicleEntity != null) ? vehicleEntity.CheckGetComponent<BaseTagComponent>() : null);
			if (baseTagComponent == null)
			{
				return null;
			}
			return baseTagComponent;
		}
	}

	static GameplayAbilityVisionShowNew()
	{
		_waitVisionTask = null;
		_visionEntity = null;
		_disableVisionTag = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用声骸显像"];
		_visionSkillTag = GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.声骸显像技能中"];
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public GameplayAbilityVisionShowNew(CharacterVisionComponent visionComponent)
		: base(visionComponent)
	{
	}

	protected override void OnCreate()
	{
		EventSystem.Instance.AddWithTarget((object)Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnBulletDestroy));
		EventSystem.Instance.AddWithTarget<Action>(Entity, EEventName.VisionSummonEndByAction, OnSummonEndByAction);
	}

	protected override void OnDestroy()
	{
		EventSystem.Instance.RemoveWithTarget((object)Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnBulletDestroy));
		EventSystem.Instance.RemoveWithTarget<Action>(Entity, EEventName.VisionSummonEndByAction, OnSummonEndByAction);
		if (_visionEntity == null && _waitVisionTask == null)
		{
			PlayerBuffComp?.RemoveBuff(70067005L, 1, "GameplayAbilityVisionShowNew");
		}
		if (RemoveEntityHandle != null)
		{
			TimerSystem.Instance.Remove(RemoveEntityHandle);
			RemoveEntityHandle = null;
		}
		RemoveEvent();
		OnceCallSummonEndCb();
	}

	protected override bool OnActivateAbility()
	{
		if (_visionEntity != null && _visionEntity.Valid)
		{
			SkillComponent.EndSkill(SkillComponent.CurrentSkill?.SkillId ?? 0, "GameplayAbilityVisionShow.HadVisionEntity");
			return false;
		}
		HasNoNewTag = !(PlayerTagComp?.HasTag(GameplayAbilityVisionMisc.newVisionInteractTag) ?? false);
		if (!IsPlayerRideMotorcycle())
		{
			SkillComponent.PlaySkillMontage(0, "", 0f, (bool _) =>
			{
				SkillComponent.EndSkill(SkillComponent.CurrentSkill?.SkillId ?? 0, "GameplayAbilityVisionShow.OnActivateAbility");
			});
		}
		else
		{
			SkillComponent.EndSkill(SkillComponent.CurrentSkill?.SkillId ?? 0, "GameplayAbilityVisionShow.OnActivateAbility");
		}
		AddEvent();
		return true;
	}

	private void OnBulletDestroy(BulletInfo bulletInfo)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (GameplayTagExtensions.TagId(bulletInfo.BulletDataMain.Execution.SendGameplayEventTagToAttackerOnEnd) != GameplayTagDefine.EGameplayTagId["幻象.展示.葫芦落地"])
		{
			return;
		}
		BaseActorComponent? attackerActorComp = bulletInfo.AttackerActorComp;
		if (attackerActorComp != null && attackerActorComp.IsAutonomousProxy && PhantomInteractModel.Instance.SummonMonsterId > 0)
		{
			if (GameplayTagComponent.HasTag(GameplayAbilityVisionMisc.morphTag))
			{
				PlayerBuffComp?.RemoveBuff(70067005L, 1, "GameplayAbilityVisionShowNew");
				return;
			}
			ShowVisionEffect(bulletInfo.MoveInfo.LastFramePosition);
			Summon(bulletInfo.MoveInfo.LastFramePosition.ToUeVector(false));
		}
	}

	private void OnSummonEndByAction(Action cb)
	{
		if (!VisionCreatureDataId.HasValue || _visionEntity == null || !_visionEntity.Valid)
		{
			cb();
			return;
		}
		SummonEndCb = cb;
		SummonEnd();
	}

	private void OnceCallSummonEndCb()
	{
		SummonEndCb?.Invoke();
		SummonEndCb = null;
	}

	private void OnMonsterBulletDestroy(BulletInfo bulletInfo)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (BulletEntityId.HasValue && bulletInfo.BulletEntityId == BulletEntityId)
		{
			UniTaskExtensions.Forget<bool>(RemoveSummonVision());
		}
	}

	private void ShowVisionEffect(Vector location)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (VisionEffectHandleId.HasValue)
		{
			EffectSystem.Instance.StopEffectById(VisionEffectHandleId.Value, "NeedShowNewEffect", immediately: true);
			VisionEffectHandleId = null;
		}
		string path = ActorComponent.GetReplaceEffect("/Game/Aki/Effect/EffectGroup/Common/Vision/DA_Fx_Group_Vision_Summon_Loop.DA_Fx_Group_Vision_Summon_Loop") ?? "/Game/Aki/Effect/EffectGroup/Common/Vision/DA_Fx_Group_Vision_Summon_Loop.DA_Fx_Group_Vision_Summon_Loop";
		FTransformDouble value = new FTransformDouble();
		FVectorDouble val = location.ToUeVector(false);
		value.SetLocation(ref val);
		VisionEffectHandleId = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), path, "WaitVisionEntityCreate");
	}

	protected void Summon(FVectorDouble location)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		int summonMonsterId = PhantomInteractModel.Instance.SummonMonsterId;
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(summonMonsterId);
		int isWorldInteractable;
		if (!calabashDevelopRewardByMonsterId.HasValue)
		{
			isWorldInteractable = 0;
		}
		else
		{
			CalabashDevelopReward valueOrDefault = calabashDevelopRewardByMonsterId.GetValueOrDefault();
			isWorldInteractable = (valueOrDefault.IsWorldInteractable ? 1 : 0);
		}
		IsWorldInteractable = (byte)isWorldInteractable != 0;
		long creatureDataId = ActorComponent.CreatureData.GetCreatureDataId();
		long num = CreatureController.Instance.GenUniqueId();
		SummonRequestInfo val = SummonRequestInfo.Create();
		val.SkillId = 210008;
		val.IsVisible = false;
		val.Pos = WorldGlobal.ToTsVector(location);
		Rotator val2 = Rotator.Create();
		Rotator actorRotationProxy = ActorComponent.ActorRotationProxy;
		val2.Pitch = 0f;
		val2.Yaw = actorRotationProxy.Yaw;
		val2.Roll = 0f;
		val.Rot = val2;
		val.SummonConfigId = summonMonsterId;
		val.SummonEntityId = MathUtils.Instance.NumberToLong(num);
		Summon3Request val3 = Summon3Request.Create();
		val3.SummonInfo = val;
		val3.SummonerEntityId = MathUtils.Instance.NumberToLong(creatureDataId);
		_waitVisionTask = WaitEntityTask.Create("[GameplayAbilityVisionShow.Summon] WaitVisionSummon", num, OnWaitVisionSummon, -1, checkExist: false, waitUntil: true);
		UniTaskExtensions.Forget<bool>(SummonRequestInternal(val3, num));
		VisionCreatureDataId = num;
	}

	[AsyncStateMachine(typeof(_003CSummonRequestInternal_003Ed__22))]
	private UniTask<bool> SummonRequestInternal(Summon3Request request, long newEntityServerEntityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSummonRequestInternal_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.request = request;
		obj.newEntityServerEntityId = newEntityServerEntityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSummonRequestInternal_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWaitVisionSummon(bool? result)
	{
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)4, (ELogAuthor)32, "[GameplayAbilityVisionShowNew.OnWaitVisionSummon] ", new ReadOnlySpan<(string, object)>(("result", (object)result)));
		if (_waitVisionTask != null)
		{
			_waitVisionTask = null;
		}
		if (VisionEffectHandleId.HasValue)
		{
			EffectSystem.Instance.StopEffectById(VisionEffectHandleId.Value, "VisionEffectCreated", immediately: true);
			VisionEffectHandleId = null;
		}
		if (result != true || !VisionCreatureDataId.HasValue)
		{
			PlayerBuffComp?.RemoveBuff(70067005L, 1, "GameplayAbilityVisionShowNew");
			RemoveEvent();
			return;
		}
		_visionEntity = CreatureModel.Instance.GetEntity(VisionCreatureDataId.Value);
		if (_visionEntity == null || !_visionEntity.Valid)
		{
			return;
		}
		VisionActorComp = ((Entity)_visionEntity.Entity).GetComponent<CharacterActorComponent>();
		if (VisionActorComp == null || !((EntityComponent)VisionActorComp).Valid)
		{
			return;
		}
		VisionCueComponent = ((Entity)_visionEntity.Entity).GetComponent<CharacterGameplayCueComponent>();
		if (VisionCueComponent == null || !((EntityComponent)VisionCueComponent).Valid)
		{
			return;
		}
		BaseBuffComponent component = ((Entity)_visionEntity.Entity).GetComponent<BaseBuffComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		component.AddBuff(1900000015L, new AddBuffParam
		{
			InstigatorId = component.CreatureDataId,
			Reason = "GameplayAbilityVisionShow.Summon"
		});
		CreatureController.Instance.SetEntityEnable((Entity?)(object)_visionEntity.Entity, enable: true, "GameplayAbilityVisionSummon.SetVisionEnable", sync: true);
		SetCollision(enable: false);
		PlayerTagComp?.AddTag(GameplayAbilityVisionMisc.newShowVisionTag);
		if (WaitSummonTagRemoveTask == null)
		{
			WaitSummonTagRemoveTask = PlayerTagComp?.ListenForTagAddOrRemove(GameplayAbilityVisionMisc.newShowVisionTag, (int tagId, bool tagExist) =>
			{
				if (!tagExist)
				{
					Log.Instance.Info((ELogModule)35, (ELogAuthor)29, "召唤幻象正常结束", default(ReadOnlySpan<(string, object)>));
					SummonEnd();
				}
			});
		}
		VisionSkillComponent = ((Entity)_visionEntity.Entity).GetComponent<CharacterSkillComponent>();
		if (VisionSkillComponent != null && ((EntityComponent)VisionSkillComponent).Valid)
		{
			if (HasNoNewTag || !IsWorldInteractable)
			{
				UniTaskExtensions.Forget<bool>(VisionSkillComponent.BeginSkillAsync(1200000, new SkillParam
				{
					Reason = "GameplayAbilityVisionShow.PostSummon"
				}));
			}
			EventSystem.Instance.Add(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	private void SetCollision(bool enable)
	{
		CollisionUtils.Instance.SetCollisionResponseToPawn(((ACharacter)VisionActorComp.Actor).CapsuleComponent, EPawnChannel.PawnPlayer, (ECollisionResponse)(enable ? 2 : 0));
		((UPrimitiveComponent)((ACharacter)VisionActorComp.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)ActorComponent.Actor, !enable);
		((UPrimitiveComponent)((ACharacter)ActorComponent.Actor).CapsuleComponent).IgnoreActorWhenMoving((AActor)(object)VisionActorComp.Actor, !enable);
	}

	private void SummonEnd()
	{
		EndAllTask();
		PlayEndEffect();
	}

	private void EndAllTask()
	{
		if (WaitSummonTagRemoveTask != null)
		{
			WaitSummonTagRemoveTask.EndTask();
			WaitSummonTagRemoveTask = null;
		}
	}

	private void PlayEndEffect()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		TimerHandle capturedVisionHiddenTimer = null;
		VisionCueComponent?.AddCue(19000000162L, new GameplayCueParam
		{
			Sync = true,
			Instant = true
		});
		CueHandle = VisionCueComponent.AddCue(19000000181L, new GameplayCueParam
		{
			EndCallback = () =>
			{
				if (capturedVisionHiddenTimer != null && TimerSystem.Instance.Has(capturedVisionHiddenTimer))
				{
					TimerSystem.Instance.Remove(capturedVisionHiddenTimer);
					capturedVisionHiddenTimer = null;
					VisionDisable();
				}
			},
			Sync = true
		});
		capturedVisionHiddenTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)29, "幻象消失材质没有正常结束，被保底", default(ReadOnlySpan<(string, object)>));
			capturedVisionHiddenTimer = null;
			VisionDisable();
		}), 1000f, (Stat)null, (string)null, true, 1f);
	}

	private void VisionDisable()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		EntityHandle? visionEntity = _visionEntity;
		if (visionEntity != null && visionEntity.Valid)
		{
			BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)_visionEntity.Entity, "210000004", null);
			if (bulletEntity != null && ((ObjectBase)bulletEntity).Valid)
			{
				BulletEntityId = ((ObjectBase)bulletEntity).Id;
				EventSystem.Instance.OnceWithTarget((object)_visionEntity.Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnMonsterBulletDestroy));
			}
			SetVisionEnable(enable: false);
			RemoveEntityHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				if (EventSystem.Instance.HasWithTarget((object)_visionEntity.Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnMonsterBulletDestroy)))
				{
					EventSystem.Instance.RemoveWithTarget((object)_visionEntity.Entity, EEventName.BulletDestroy, (Delegate)new Action<BulletInfo>(OnMonsterBulletDestroy));
				}
				UniTaskExtensions.Forget<bool>(RemoveSummonVision());
			}), 5000f, (Stat)null, (string)null, true, 1f);
			VisionCueComponent?.RemoveCueByHandle(CueHandle);
		}
		else
		{
			OnceCallSummonEndCb();
		}
	}

	[AsyncStateMachine(typeof(_003CRemoveSummonVision_003Ed__35))]
	private UniTask<bool> RemoveSummonVision()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveSummonVision_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveSummonVision_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (handle.CreatureDataId == VisionCreatureDataId)
		{
			EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
			Log.Instance.Info((ELogModule)4, (ELogAuthor)32, "[GameplayAbilityVisionShowNew.OnRemoveEntity] Vision被移除", new ReadOnlySpan<(string, object)>(("removeType", (object)removeType)));
			EndAllTask();
			PlayerTagComp?.RemoveTag(GameplayAbilityVisionMisc.newShowVisionTag);
			VisionCreatureDataId = null;
			_visionEntity = null;
			VisionActorComp = null;
			VisionSkillComponent = null;
			PlayerBuffComp?.RemoveBuff(70067005L, 1, "GameplayAbilityVisionShowNew");
			RemoveEvent();
			OnceCallSummonEndCb();
		}
	}

	protected void SetVisionEnable(bool enable)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		CreatureController.Instance.SetEntityEnable((Entity?)(object)_visionEntity.Entity, enable, "GameplayAbilityVisionSummon.SetVisionEnable", sync: true);
		if (!BulletEntityId.HasValue)
		{
			UniTaskExtensions.Forget<bool>(RemoveSummonVision());
		}
	}

	private bool IsPlayerRideMotorcycle()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return false;
		}
		CharacterDriveVehicleComponent characterDriveVehicleComponent = ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>();
		if (characterDriveVehicleComponent == null)
		{
			return false;
		}
		return (int)characterDriveVehicleComponent.VehicleType.GetValueOrDefault() == 5;
	}

	private void AddEvent()
	{
		if (!EventSystem.Instance.Has<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle))
		{
			EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		}
		if (!EventSystem.Instance.Has<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle))
		{
			EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		}
		if (!GameplayTagComponent.HasTagAddOrRemoveListener(_disableVisionTag, OnVisionTagChange))
		{
			GameplayTagComponent.AddTagAddOrRemoveListener(_disableVisionTag, OnVisionTagChange);
		}
		if (!GameplayTagComponent.HasTagAddOrRemoveListener(_visionSkillTag, OnVisionTagChange))
		{
			GameplayTagComponent.AddTagAddOrRemoveListener(_visionSkillTag, OnVisionTagChange);
		}
		if (IsPlayerRideMotorcycle())
		{
			if (GameplayTagComponent.HasTag(_disableVisionTag))
			{
				MotorcycleTagComp?.AddTag(_disableVisionTag);
				CurMotorTagComp = MotorcycleTagComp;
			}
			if (GameplayTagComponent.HasTag(_visionSkillTag))
			{
				MotorcycleTagComp?.AddTag(_visionSkillTag);
				CurMotorTagComp = MotorcycleTagComp;
			}
		}
	}

	private void RemoveEvent()
	{
		if (EventSystem.Instance.Has<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle))
		{
			EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		}
		if (EventSystem.Instance.Has<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle))
		{
			EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		}
		if (Entity != null && GameplayTagComponent.HasTagAddOrRemoveListener(_disableVisionTag, OnVisionTagChange))
		{
			GameplayTagComponent.RemoveTagAddOrRemoveListener(_disableVisionTag, OnVisionTagChange);
		}
		if (Entity != null && GameplayTagComponent.HasTagAddOrRemoveListener(_visionSkillTag, OnVisionTagChange))
		{
			GameplayTagComponent.RemoveTagAddOrRemoveListener(_visionSkillTag, OnVisionTagChange);
		}
	}

	private void OnEnterVehicle(VehiclePassengerInfo _, bool byChangeRole)
	{
		CurMotorTagComp = MotorcycleTagComp;
		if (GameplayTagComponent.HasTag(_disableVisionTag))
		{
			CurMotorTagComp?.AddTag(_disableVisionTag);
		}
		if (GameplayTagComponent.HasTag(_visionSkillTag))
		{
			CurMotorTagComp?.AddTag(_visionSkillTag);
		}
	}

	private void OnLeaveVehicle(VehiclePassengerInfo _, bool byChangeRole)
	{
		CurMotorTagComp?.RemoveTag(_disableVisionTag);
		CurMotorTagComp?.RemoveTag(_visionSkillTag);
		CurMotorTagComp = null;
	}

	private void OnVisionTagChange(int tagId, bool tagExist)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("tagId", tagId);
		buffer[1] = ("tagExist", tagExist);
		instance.Info((ELogModule)4, (ELogAuthor)32, "[GameplayAbilityVisionShowNew.OnVisionTagChange] ", (ReadOnlySpan<(string, object)>)buffer);
		if (tagId == _disableVisionTag && (MotorcycleTagComp != null || CurMotorTagComp != null))
		{
			if (tagExist)
			{
				MotorcycleTagComp?.AddTag(_disableVisionTag);
				CurMotorTagComp = MotorcycleTagComp;
			}
			else
			{
				MotorcycleTagComp?.RemoveTag(_disableVisionTag);
				CurMotorTagComp = null;
			}
		}
		if (tagId == _visionSkillTag && (MotorcycleTagComp != null || CurMotorTagComp != null))
		{
			if (tagExist)
			{
				MotorcycleTagComp?.AddTag(_visionSkillTag);
				CurMotorTagComp = MotorcycleTagComp;
			}
			else
			{
				MotorcycleTagComp?.RemoveTag(_visionSkillTag);
				CurMotorTagComp = null;
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_waitVisionTask = null;
		_visionEntity = null;
	}

	public static void ResetStaticDefaultValue()
	{
		_waitVisionTask = null;
		_visionEntity = null;
	}
}
