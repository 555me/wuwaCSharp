using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TowerDefensePlayerController : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginMontageSkillFollowerAsync_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BaseSkillComponent skillComp;

		public TDPlayerDefine.ISkill skillData;

		public CharacterSkillCdComponent skillCDComp;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = skillComp.BeginSkillAsync(skillData.SkillId, new SkillParam
						{
							Reason = "TDPlayerController.BeginSkillFollower"
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CBeginMontageSkillFollowerAsync_003Ed__45>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					if (val.GetResult())
					{
						DispatchEnterCD(skillData, skillCDComp);
					}
				}
				catch (Exception item)
				{
					KscLog.Warn(KscLog.EModule.Load, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机:播放技能异常", ("error", (object)item));
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	private static TowerDefensePlayerModel? TDPlayerModel;

	public static FOnKSCAttrChange? DelegateSkillCoolDown;

	public static FOnKSCAttrChange? DelegateSkillCoolDownChange;

	private static FName EKSC_REMOVE_REASON_FOLLOWER;

	public static TowerDefensePlayerModel? Model => TDPlayerModel;

	static TowerDefensePlayerController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		TDPlayerModel = new TowerDefensePlayerModel();
		EKSC_REMOVE_REASON_FOLLOWER = new FName("Follower");
	}

	public static void ResetStaticDefaultValue()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		TDPlayerModel = null;
		DelegateSkillCoolDown = null;
		DelegateSkillCoolDownChange = null;
		EKSC_REMOVE_REASON_FOLLOWER = FName.op_Implicit((string)null);
	}

	public static bool OnInit()
	{
		return true;
	}

	public static bool OnStart()
	{
		if (!EventSystem.Instance.Has(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(OnPlayerFollowerEnableChange)))
		{
			EventSystem.Instance.Add(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(OnPlayerFollowerEnableChange));
		}
		if (!EventSystem.Instance.Has(EEventName.OnPlayerFollowerUnPossessed, OnPlayerFollowerUnPossessed))
		{
			EventSystem.Instance.Add(EEventName.OnPlayerFollowerUnPossessed, (Action)OnPlayerFollowerUnPossessed);
		}
		Model.PendingRoleHandle = GetPlayerEntityHandle();
		Model.TowerDefenseWorldDone = true;
		DoPossessRole(Model.PendingRoleHandle);
		EntityHandle playerFollowShooter = FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId());
		if (playerFollowShooter == null || !CheckPlayerFollowerMatch(playerFollowShooter))
		{
			if (!EventSystem.Instance.Has(EEventName.OnPlayerFollowerPossessed, (Delegate)new Action<EntityHandle>(OnPlayerFollowerPossessed)))
			{
				EventSystem.Instance.Add(EEventName.OnPlayerFollowerPossessed, (Delegate)new Action<EntityHandle>(OnPlayerFollowerPossessed));
			}
		}
		else
		{
			OnPlayerFollowerPossessed(playerFollowShooter);
		}
		TryInitKSCEnityt();
		AddRouletteGameplayTag();
		return true;
	}

	public static void SyncMainLocations(float delta)
	{
		Model.PossessedPlayerHandle?.SyncEntityLocation();
		Model.PossessedFollowerHandle?.SyncEntityLocation();
	}

	public static bool OnClear()
	{
		RemoveRouletteGameplayTag();
		ClearFollowerKSCData();
		TDPlayerModel = null;
		return true;
	}

	public static bool OnStop()
	{
		RemoveRouletteGameplayTag();
		if (EventSystem.Instance.Has(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(OnPlayerFollowerEnableChange)))
		{
			EventSystem.Instance.Remove(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(OnPlayerFollowerEnableChange));
		}
		if (EventSystem.Instance.Has(EEventName.OnPlayerFollowerUnPossessed, OnPlayerFollowerUnPossessed))
		{
			EventSystem.Instance.Remove(EEventName.OnPlayerFollowerUnPossessed, (Action)OnPlayerFollowerUnPossessed);
		}
		if (EventSystem.Instance.Has(EEventName.OnPlayerFollowerPossessed, (Delegate)new Action<EntityHandle>(OnPlayerFollowerPossessed)))
		{
			EventSystem.Instance.Remove(EEventName.OnPlayerFollowerPossessed, (Delegate)new Action<EntityHandle>(OnPlayerFollowerPossessed));
		}
		ClearFollowerKSCData();
		Model?.OnStop();
		return true;
	}

	public static bool CheckPlayerFollowerMatch(EntityHandle followerHandle)
	{
		return ((Entity)followerHandle.Entity).GetComponent<CreatureDataComponent>().TrapAuxiliaryConfigIds != null;
	}

	public static EntityHandle? GetPlayerEntityHandle()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		long? num = SceneTeamModel.Instance.GetTeamPlayerData(playerId)?.GetCurrentGroup()?.GetCurrentRole()?.CreatureDataId;
		return CreatureModel.Instance.GetEntity(num.GetValueOrDefault());
	}

	public static void TryInitKSCEnityt()
	{
		if (!Model.TowerDefenseWorldDone || !Model.PendingFollowerCreatureId.HasValue || Model.PendingFollowers == null || Model.HasInitKSCEntity)
		{
			return;
		}
		Model.HasInitKSCEntity = true;
		Model.PossessedFollowerHandle = new KscEntityHandle(null, Model.PendingFollowerCreatureId.Value);
		DoPossessFollowerProxy(Model.PendingFollowers);
		if (!Model.CurrentFollowerProxyId.HasValue)
		{
			TowerDefenseFollowerProxy primaryPossessedFollowerProxy = GetPrimaryPossessedFollowerProxy();
			if (primaryPossessedFollowerProxy != null && primaryPossessedFollowerProxy.ProxyId.HasValue)
			{
				SetFollowerProxy(primaryPossessedFollowerProxy.ProxyId.Value);
			}
		}
		else
		{
			SetFollowerProxy(Model.CurrentFollowerProxyId.Value);
		}
		EnablePlayerFollower(Model.CurrentFollowerEnable);
		DoPlayerFollowerEnableChange(Model.CurrentFollowerEnable);
	}

	private static void SetPendingFollowers(int[] proxyIds)
	{
		if (Model.PendingFollowers == null)
		{
			Model.PendingFollowers = Array.Empty<int>();
		}
		Model.PendingFollowers = proxyIds;
	}

	public static void DoPossessRole(EntityHandle? entityHandle)
	{
		if (KscEnv.Instance.KscWorld == null)
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防感知玩家角色,世界非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (entityHandle == null || !entityHandle.Valid)
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防感知玩家角色,entity非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防感知玩家角色", ("Spawned Player", (object)entityHandle.Id));
		DoPossessRole_Impl(entityHandle);
	}

	private static void DoPossessRole_Impl(EntityHandle entityHandle)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (Model.PossessedPlayerHandle != null)
		{
			long creatureDataId = Model.PossessedPlayerHandle.CreatureDataId;
			Model.PossessedPlayerHandle.CreatureDataId = entityHandle.CreatureDataId;
			TowerDefenseInputController.AddInputLayer();
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("old creature", creatureDataId);
			buffer[1] = ("new creature", entityHandle.CreatureDataId);
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld, "塔防绑定玩家战斗实体刷新", buffer);
			return;
		}
		TowerDefenseInputController.AddInputLayer();
		if (entityHandle.Entity != null)
		{
			TsBaseCharacter tsBaseCharacter = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>()?.Actor;
			FTransformDouble transform = (FTransformDouble)((tsBaseCharacter != null) ? ((AActor)tsBaseCharacter).D_GetTransform() : new FTransformDouble());
			KuroSimpleCombatController.Instance.AddEntityDt(entityHandle.CreatureDataId, TowerDefensePlayerModel.PlayerEntityKey, null, transform, (AKSC_Entity kscEntity) =>
			{
				Model.PossessedPlayerHandle = new KscEntityHandle(kscEntity, entityHandle.CreatureDataId);
				UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("entity", entityHandle.Entity);
				buffer2[1] = ("creature", entityHandle.CreatureDataId);
				KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld2, "塔防绑定玩家战斗实体", buffer2);
			});
		}
		else
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防绑定玩家战斗实体失败", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static KscEntityHandle? GetPossessedPlayer()
	{
		return Model?.PossessedPlayerHandle;
	}

	public static EntityHandle? GetPossessedPlayerEntity()
	{
		return Model?.PendingRoleHandle;
	}

	private static void DoPossessFollowerProxy(int[] proxyIds)
	{
		if (Model.PossessedFollowerProxies == null)
		{
			Model.PossessedFollowerProxies = new Dictionary<int, TowerDefenseFollowerProxy>();
		}
		Model.PossessedFollowerProxies.Clear();
		foreach (int num in proxyIds)
		{
			TowerDefenseFollowerProxy towerDefenseFollowerProxy = new TowerDefenseFollowerProxy(num);
			int[] followerSkillIdsByProxy = KscUtil.GetFollowerSkillIdsByProxy(num);
			int? followerPropertyIdByProxy = KscUtil.GetFollowerPropertyIdByProxy(num);
			towerDefenseFollowerProxy.SkillIds = followerSkillIdsByProxy;
			towerDefenseFollowerProxy.PropertyId = followerPropertyIdByProxy;
			Model.PossessedFollowerProxies[num] = towerDefenseFollowerProxy;
		}
	}

	private static TowerDefenseFollowerProxy? GetPossessedFollowerProxy(int proxyId)
	{
		Dictionary<int, TowerDefenseFollowerProxy>? possessedFollowerProxies = Model.PossessedFollowerProxies;
		if (possessedFollowerProxies == null || !possessedFollowerProxies.TryGetValue(proxyId, out TowerDefenseFollowerProxy value))
		{
			return null;
		}
		return value;
	}

	private static TowerDefenseFollowerProxy? GetPrimaryPossessedFollowerProxy()
	{
		if (Model.PossessedFollowerProxies == null)
		{
			return null;
		}
		using (Dictionary<int, TowerDefenseFollowerProxy>.Enumerator enumerator = Model.PossessedFollowerProxies.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return GetPossessedFollowerProxy(enumerator.Current.Key);
			}
		}
		return null;
	}

	private static void AddRouletteGameplayTag()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		if (playerEntity != null)
		{
			((Entity)playerEntity).GetComponent<BaseTagComponent>()?.AddTag(GameplayTagDefine.EGameplayTagId["TowerDefence.轮盘"]);
		}
	}

	private static void RemoveRouletteGameplayTag()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		if (playerEntity != null)
		{
			((Entity)playerEntity).GetComponent<BaseTagComponent>()?.RemoveTag(GameplayTagDefine.EGameplayTagId["TowerDefence.轮盘"]);
		}
	}

	private static void OnPlayerFollowerEnableChange(bool isEnable)
	{
		if (KscEnv.Instance.KscWorld != null)
		{
			DoPlayerFollowerEnableChange(isEnable);
		}
	}

	private static void OnPlayerFollowerPossessed(EntityHandle followerHandle)
	{
		DoPlayerFollowerCreate(followerHandle);
	}

	private static void OnPlayerFollowerUnPossessed()
	{
		DoPlayerFollowerDestroy();
	}

	public static void TogglePlayerFollower()
	{
		EnablePlayerFollower(!IsPlayerFollowerEnabled());
	}

	public static void EnablePlayerFollower(bool isEnable)
	{
		Model.CurrentFollowerEnable = isEnable;
		FollowUtils.SetPlayerFollowShooterEnable(CreatureModel.Instance.GetPlayerId(), isEnable);
		if (!isEnable)
		{
			RemoveChargeEffect();
			SetFollowerSKillAutoCast(bEnable: false, bForce: true);
		}
	}

	public static void DoPlayerFollowerEnableChange(bool isEnable)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		if (isEnable)
		{
			KscEntityHandle? possessedFollowerHandle = Model.PossessedFollowerHandle;
			if (possessedFollowerHandle != null && !possessedFollowerHandle.Valid && !Model.IsInFollowerInit)
			{
				long creatureDataId = Model.PossessedFollowerHandle.CreatureDataId;
				WorldEntity entity = CreatureModel.Instance.GetEntity(creatureDataId)?.Entity;
				if (entity != null)
				{
					KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防跟随物更新", ("entity", (object)entity));
					TsBaseCharacter tsBaseCharacter = ((Entity)entity).GetComponent<CharacterActorComponent>()?.Actor;
					FTransformDouble transform = (FTransformDouble)((tsBaseCharacter != null) ? ((AActor)tsBaseCharacter).D_GetTransform() : new FTransformDouble());
					KuroSimpleCombatController.Instance.CurSubModel.EntityDataDt.TryGetValue(TowerDefensePlayerModel.FollowerEntityKey, out (FKSCEntityTableRow, string) value);
					string item = value.Item2;
					CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
					SimpleCombatComponentPb combatComponent;
					if (component.ComponentDataMap.TryGetValue("SimpleCombatComponentPb", out EntityComponentPb value2))
					{
						combatComponent = ((value2 != null) ? value2.SimpleCombatComponentPb : null);
					}
					else
					{
						combatComponent = null;
					}
					if (!string.IsNullOrEmpty(item))
					{
						Model.IsInFollowerInit = true;
						KuroSimpleCombatController.Instance.AsyncAddEntity(new KscEntityParam
						{
							CreatureId = creatureDataId,
							SimpleCombatId = TowerDefensePlayerModel.FollowerEntityKey,
							AssetPath = item,
							PropertyId = 0,
							Transform = transform,
							Buffs = ((combatComponent == null) ? null : new Dictionary<int, int>((IDictionary<int, int>)combatComponent.BuffLayers)),
							FinishCallback = (AKSC_Entity kscEntity) =>
							{
								UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
								_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
								buffer2[0] = ("entity", entity);
								ref(string, object) reference = ref buffer2[1];
								SimpleCombatComponentPb val2 = combatComponent;
								reference = ("buff", (val2 != null) ? val2.BuffLayers : null);
								buffer2[2] = ("kscHandle", Model.PossessedFollowerHandle);
								buffer2[3] = ("kscEntity", kscEntity);
								KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld2, "塔防跟随物绑定", buffer2);
								Model.PossessedFollowerHandle?.SetKscEntity(kscEntity);
								InitAllFollowerSkill();
								RefreshFollowerData();
								ListenFollowerCDAttribute();
								Model.IsInFollowerInit = false;
							}
						});
					}
				}
				else
				{
					KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防跟随物更新可用性;绑定实体不存在", ("creatureId", (object)creatureDataId));
				}
				return;
			}
		}
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("isEnable", isEnable);
		buffer[1] = ("kscValid", Model.PossessedFollowerHandle?.Valid);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld, "塔防跟随物更新可用性", buffer);
		AKSC_Entity_AssistMachine possessedFollowerKscEntity = Model.PossessedFollowerKscEntity;
		if (possessedFollowerKscEntity != null)
		{
			((AActor)possessedFollowerKscEntity).SetActorHiddenInGame(!isEnable);
			TArray<AActor> val = new TArray<AActor>();
			((AActor)possessedFollowerKscEntity).GetAttachedActors(ref val, true);
			for (int num = 0; num < val.Num(); num++)
			{
				val.Get(num).SetActorHiddenInGame(!isEnable);
			}
		}
	}

	private static void InitAllFollowerSkill()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, int> followerSkillName2Index = GetFollowerSkillName2Index(Model.PossessedFollowerKscEntity);
		if (followerSkillName2Index == null)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "辅助机技能索引异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Dictionary<int, (FKSCSkillTableRow, string)> allSkillDataDt = KuroSimpleCombatController.Instance.GetAllSkillDataDt();
		if (Model.AllSkillId2SkillData == null)
		{
			Model.AllSkillId2SkillData = new Dictionary<int, TDPlayerDefine.ISkill>();
		}
		else
		{
			Model.AllSkillId2SkillData.Clear();
		}
		foreach (KeyValuePair<int, (FKSCSkillTableRow, string)> item3 in allSkillDataDt)
		{
			FKSCSkillTableRow item = item3.Value.Item1;
			string item2 = item3.Value.Item2;
			int id = ((FKSCTableRowBase)item).Id;
			int skillId = item.SkillId;
			_ = item.OperateType;
			if (skillId > 0)
			{
				TDPlayerDefine.Skill value = new TDPlayerDefine.Skill
				{
					SkillType = TDPlayerDefine.ESkillType.MontageSkill,
					SkillId = skillId,
					Time = item.PressTime,
					ChargeCueId = item.ChargeCueId,
					ChargeFullCueId = item.ChargeFullCueId,
					PsFeedback = item.PsFeedbackId,
					OperateType = item.OperateType
				};
				Model.AllSkillId2SkillData[id] = value;
				continue;
			}
			string text = KscUtil.AssetPath2Name(item2);
			int value2;
			if (string.IsNullOrEmpty(text))
			{
				KscLog.Info(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "跟随物技能初始化忽略,名称异常", ("rowId", (object)id));
			}
			else if (!followerSkillName2Index.TryGetValue(text, out value2))
			{
				UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("rowId", id);
				buffer[1] = ("name", text);
				KscLog.Info(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)kscWorld, "跟随物技能初始化忽略,索引异常", buffer);
			}
			else
			{
				TDPlayerDefine.Skill value3 = new TDPlayerDefine.Skill
				{
					SkillType = TDPlayerDefine.ESkillType.KscSkill,
					SkillId = value2,
					Time = item.PressTime,
					ChargeCueId = item.ChargeCueId,
					ChargeFullCueId = item.ChargeFullCueId,
					PsFeedback = item.PsFeedbackId,
					OperateType = item.OperateType
				};
				Model.AllSkillId2SkillData[id] = value3;
			}
		}
	}

	public static void SetFollowerProxy(int proxyId)
	{
		Model.CurrentFollowerProxyId = proxyId;
		if (Model.PossessedFollowerProxies == null)
		{
			KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机数据未初始化完成,等待初始化完成", ("id", (object)proxyId));
			return;
		}
		if (Model.PossessedFollowerProxies.Count <= 0)
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机切换索引异常,没有捕获数据", ("id", (object)proxyId));
			return;
		}
		if (!Model.PossessedFollowerProxies.TryGetValue(proxyId, out TowerDefenseFollowerProxy value))
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机切换索引异常,找不到id", ("id", (object)proxyId));
			return;
		}
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("proxy id", proxyId);
		buffer[1] = ("proxy", value);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld, "塔防辅助机切换索引", buffer);
		RefreshFollowerData();
		float followerSkillRemainCD = GetFollowerSkillRemainCD(proxyId);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "TZQ Debug", ("cd", (object)followerSkillRemainCD));
	}

	public static int? GetFollowerProxyId()
	{
		return Model?.CurrentFollowerProxyId;
	}

	private static void RefreshFollowerData()
	{
		UnBindFollowerOperateSkills();
		AKSC_Entity_AssistMachine? possessedFollowerKscEntity = Model.PossessedFollowerKscEntity;
		BindFollowerOperateSkills(possessedFollowerKscEntity, Model.CurrentFollowerProxyId);
		BindFollowerAttrs(possessedFollowerKscEntity, Model.CurrentFollowerProxyId);
		SetListenSkillCD(possessedFollowerKscEntity, Model.CurrentFollowerProxyId);
		UpdateFollowMontageSkillCD();
		RemoveChargeEffect();
		RefreshFollowerCue();
		SetFollowerState(TDPlayerDefine.EFollowerState.None);
		ClearFollowerCdCue();
		RefreshFolloerCdCue();
		Model.IsInCharge = false;
	}

	public static bool IsPlayerFollowerEnabled()
	{
		return Model.PossessedFollowerEnabled;
	}

	public static void DoPlayerFollowerCreate(EntityHandle? followerHandle)
	{
		if (followerHandle != null)
		{
			_ = followerHandle.CreatureDataId;
			int[] trapAuxiliaryConfigIds = ((Entity)followerHandle.Entity).GetComponent<CreatureDataComponent>().TrapAuxiliaryConfigIds;
			if (trapAuxiliaryConfigIds == null)
			{
				UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("entity", followerHandle.Entity);
				buffer[1] = ("creatureId", followerHandle.CreatureDataId);
				KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld, "塔防辅助机监听创建不匹配", buffer);
			}
			else
			{
				UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("entity", followerHandle.Entity);
				buffer2[1] = ("configs", trapAuxiliaryConfigIds);
				KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld2, "检测到塔防辅助机实体加入", buffer2);
				Model.PendingFollowerCreatureId = followerHandle.CreatureDataId;
				SetPendingFollowers(trapAuxiliaryConfigIds);
				TryInitKSCEnityt();
			}
		}
		else
		{
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防跟随物记录Id失败", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static void DoPlayerFollowerDestroy()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		long? num = Model.PossessedFollowerHandle?.CreatureDataId;
		UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("creatureId", num);
		buffer[1] = ("kscEntity", Model.PossessedFollowerHandle?.KscEntity);
		KscLog.Info(KscLog.EModule.Common, (ELogAuthor)85, (UObject?)(object)kscWorld, "塔防跟随物移除战斗实体", buffer);
		if (num.HasValue)
		{
			KuroSimpleCombatController.Instance.RemoveEntity(num.Value, EKSC_REMOVE_REASON_FOLLOWER);
		}
		Model.PossessedFollowerHandle = null;
		UnBindFollowerOperateSkills();
	}

	public static void D_Fire(FTransformDouble transform, int skillIndex)
	{
		AKSC_Entity_AssistMachine? possessedFollowerKscEntity = Model.PossessedFollowerKscEntity;
		if (possessedFollowerKscEntity != null)
		{
			possessedFollowerKscEntity.D_Fire(ref transform, skillIndex);
		}
	}

	public static void BeginSkillFollower(TDPlayerDefine.ISkill skillData)
	{
		if (skillData.SkillType == TDPlayerDefine.ESkillType.KscSkill)
		{
			BeginKSCSkillFollower(skillData);
		}
		else
		{
			BeginMontageSkillFollower(skillData);
		}
	}

	public static void BeginKSCSkillFollower(TDPlayerDefine.ISkill skillData)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AActor possessedFollowerActor = Model.PossessedFollowerActor;
		if (possessedFollowerActor != null)
		{
			D_Fire(possessedFollowerActor.D_GetTransform(), skillData.SkillId);
		}
	}

	private static void DispatchEnterCD(TDPlayerDefine.ISkill skillData, CharacterSkillCdComponent skillCDComp)
	{
		if (!Model.CurrentFollowerProxyId.HasValue)
		{
			return;
		}
		TDPlayerDefine.ISkill followListenSkillData = GetFollowListenSkillData(Model.CurrentFollowerProxyId.Value);
		if (followListenSkillData != null && followListenSkillData == skillData)
		{
			float? num = skillCDComp?.GetGroupSkillCdInfo(skillData.SkillId)?.CurMaxCd;
			if (num.HasValue && num > 0f)
			{
				OnFollowerEnterSkillCd(0, num.Value);
			}
		}
	}

	public static void BeginMontageSkillFollower(TDPlayerDefine.ISkill skillData)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		int skillId = skillData.SkillId;
		Entity? possessedFollowerEntity = Model.PossessedFollowerEntity;
		BaseSkillComponent baseSkillComponent = ((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<BaseSkillComponent>() : null);
		Entity? possessedFollowerEntity2 = Model.PossessedFollowerEntity;
		CharacterSkillCdComponent characterSkillCdComponent = ((possessedFollowerEntity2 != null) ? possessedFollowerEntity2.GetComponent<CharacterSkillCdComponent>() : null);
		if (baseSkillComponent != null && characterSkillCdComponent != null && !characterSkillCdComponent.IsSkillInCd(skillId) && ((EntityComponent)baseSkillComponent).Active)
		{
			UniTaskExtensions.Forget(BeginMontageSkillFollowerAsync(skillData, baseSkillComponent, characterSkillCdComponent));
		}
	}

	[AsyncStateMachine(typeof(_003CBeginMontageSkillFollowerAsync_003Ed__45))]
	private static UniTask BeginMontageSkillFollowerAsync(TDPlayerDefine.ISkill skillData, BaseSkillComponent skillComp, CharacterSkillCdComponent skillCDComp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CBeginMontageSkillFollowerAsync_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.skillData = skillData;
		obj.skillComp = skillComp;
		obj.skillCDComp = skillCDComp;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeginMontageSkillFollowerAsync_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static TDPlayerDefine.ISkill? GetFollowerSkillByOperateType(EKSC_OperateType operateType, float time)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (Model.BindFollowerSkills == null || Model.BindFollowerSkills.Count == 0)
		{
			return null;
		}
		if (!Model.BindFollowerSkills.TryGetValue(operateType, out List<TDPlayerDefine.ISkill> value))
		{
			return null;
		}
		foreach (TDPlayerDefine.ISkill item in value)
		{
			if (time >= item.Time)
			{
				return item;
			}
		}
		return null;
	}

	private static void TryBeginMontageSkillFollower()
	{
		if (Model.BindFollowerSkills == null || !Model.BindFollowerSkills.TryGetValue((EKSC_OperateType)3, out List<TDPlayerDefine.ISkill> value) || value == null)
		{
			return;
		}
		foreach (TDPlayerDefine.ISkill item in value)
		{
			if (item.SkillType == TDPlayerDefine.ESkillType.MontageSkill)
			{
				BeginMontageSkillFollower(item);
			}
		}
	}

	public static void OnCharSkillCountChanged(GroupSkillCdInfo cdInfo)
	{
		TryBeginMontageSkillFollower();
	}

	public static void OnFollowerMontageSkillEnd(int entityId, int skillId)
	{
		TryBeginMontageSkillFollower();
	}

	public static void SetFollowerSKillAutoCast(bool bEnable, bool bForce)
	{
		if (Model.IsInAutoCast == bEnable && !bForce)
		{
			return;
		}
		Model.IsInAutoCast = bEnable;
		bool flag = false;
		if (Model.BindFollowerSkills == null || !Model.BindFollowerSkills.TryGetValue((EKSC_OperateType)3, out List<TDPlayerDefine.ISkill> value) || value == null)
		{
			return;
		}
		AKSC_Entity_AssistMachine possessedFollowerKscEntity = Model.PossessedFollowerKscEntity;
		Entity possessedFollowerEntity = Model.PossessedFollowerEntity;
		if (possessedFollowerKscEntity == null || possessedFollowerEntity == null)
		{
			KscLog.Warn(KscLog.EModule.Input, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机:自动射击更改失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (TDPlayerDefine.ISkill item in value)
		{
			if (item.SkillType == TDPlayerDefine.ESkillType.MontageSkill)
			{
				if (bEnable)
				{
					BeginMontageSkillFollower(item);
				}
				flag = true;
			}
			else
			{
				int skillId = item.SkillId;
				possessedFollowerKscEntity.SetSkillAutoCast(ref skillId, (EKSC_SkillAutoCast)(bEnable ? 1 : 2));
			}
		}
		if (!(flag | bForce))
		{
			return;
		}
		if (bEnable)
		{
			if (!EventSystem.Instance.Has<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, OnCharSkillCountChanged))
			{
				EventSystem.Instance.Add<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, OnCharSkillCountChanged);
			}
			if (!EventSystem.Instance.HasWithTarget<int, int>(possessedFollowerEntity, EEventName.OnSkillEnd, OnFollowerMontageSkillEnd))
			{
				EventSystem.Instance.AddWithTarget<int, int>(possessedFollowerEntity, EEventName.OnSkillEnd, OnFollowerMontageSkillEnd);
			}
		}
		else
		{
			if (EventSystem.Instance.Has<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, OnCharSkillCountChanged))
			{
				EventSystem.Instance.Remove<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, OnCharSkillCountChanged);
			}
			if (EventSystem.Instance.HasWithTarget<int, int>(possessedFollowerEntity, EEventName.OnSkillEnd, OnFollowerMontageSkillEnd))
			{
				EventSystem.Instance.RemoveWithTarget<int, int>(possessedFollowerEntity, EEventName.OnSkillEnd, OnFollowerMontageSkillEnd);
			}
		}
	}

	public static void SetFollowerState(TDPlayerDefine.EFollowerState followerState)
	{
		TDPlayerDefine.EFollowerState followerState2 = Model.FollowerState;
		Model.FollowerState = followerState;
		if (followerState2 != followerState)
		{
			EventSystem.Instance.Emit(EEventName.RefreshTrapDefensePsFeedback);
		}
	}

	public static void ClearFollowerCdCue()
	{
		if (Model.FollowerCdCueHandle == null)
		{
			return;
		}
		Entity? possessedFollowerEntity = Model.PossessedFollowerEntity;
		CharacterGameplayCueComponent characterGameplayCueComponent = ((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterGameplayCueComponent>() : null);
		foreach (int item in Model.FollowerCdCueHandle)
		{
			characterGameplayCueComponent?.RemoveCueByHandle(item);
		}
		Model.FollowerCdCueHandle = new List<int>();
	}

	private static void OnSkillReady()
	{
		RefreshFolloerCdCue();
	}

	public static void RefreshFolloerCdCue(GroupSkillCdInfo _ = null)
	{
		int? currentFollowerProxyId = Model.CurrentFollowerProxyId;
		if (!currentFollowerProxyId.HasValue)
		{
			return;
		}
		TDPlayerDefine.EFollowerState eFollowerState = ((GetFollowerSkillRemainCD(currentFollowerProxyId.Value) > 0f) ? TDPlayerDefine.EFollowerState.InCD : TDPlayerDefine.EFollowerState.CDReady);
		if (eFollowerState == Model.FollowerState)
		{
			return;
		}
		ClearFollowerCdCue();
		SetFollowerState(eFollowerState);
		Entity? possessedFollowerEntity = Model.PossessedFollowerEntity;
		CharacterGameplayCueComponent characterGameplayCueComponent = ((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterGameplayCueComponent>() : null);
		int[] followerCdCueIds = KscUtil.GetFollowerCdCueIds(currentFollowerProxyId.Value, eFollowerState);
		if (followerCdCueIds != null && characterGameplayCueComponent != null)
		{
			if (Model.FollowerCdCueHandle == null)
			{
				Model.FollowerCdCueHandle = new List<int>();
			}
			int[] array = followerCdCueIds;
			foreach (int num in array)
			{
				int item = characterGameplayCueComponent.AddCue(num);
				Model.FollowerCdCueHandle.Add(item);
			}
		}
	}

	public static void RemoveFollowerCue()
	{
		if (Model.FollowCueHandle == null)
		{
			return;
		}
		Entity? possessedFollowerEntity = Model.PossessedFollowerEntity;
		CharacterGameplayCueComponent characterGameplayCueComponent = ((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterGameplayCueComponent>() : null);
		foreach (int item in Model.FollowCueHandle)
		{
			characterGameplayCueComponent?.RemoveCueByHandle(item);
		}
		Model.FollowCueHandle.Clear();
	}

	public static void RefreshFollowerCue()
	{
		RemoveFollowerCue();
		if (!Model.CurrentFollowerProxyId.HasValue)
		{
			return;
		}
		int[] followerCueIds = KscUtil.GetFollowerCueIds(Model.CurrentFollowerProxyId.Value);
		if (followerCueIds == null || followerCueIds.Length == 0)
		{
			return;
		}
		Entity? possessedFollowerEntity = Model.PossessedFollowerEntity;
		CharacterGameplayCueComponent characterGameplayCueComponent = ((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterGameplayCueComponent>() : null);
		if (characterGameplayCueComponent != null)
		{
			if (Model.FollowCueHandle == null)
			{
				Model.FollowCueHandle = new List<int>();
			}
			int[] array = followerCueIds;
			foreach (int num in array)
			{
				int item = characterGameplayCueComponent.AddCue(num);
				Model.FollowCueHandle?.Add(item);
			}
		}
	}

	public static void SetPsFeedbackId(string? PsFeedbackId)
	{
		string? psFeedbackId = Model.PsFeedbackId;
		Model.PsFeedbackId = PsFeedbackId;
		if (psFeedbackId != PsFeedbackId)
		{
			EventSystem.Instance.Emit(EEventName.RefreshTrapDefensePsFeedback);
		}
	}

	public static void RemoveChargeEffect()
	{
		if (Model.ChargeCueHandle > 0)
		{
			Entity? possessedFollowerEntity = Model.PossessedFollowerEntity;
			((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterGameplayCueComponent>() : null)?.RemoveCueByHandle(Model.ChargeCueHandle);
			Model.ChargeCueHandle = 0;
		}
		Model.LastSkillChargeFull = false;
		Model.ChargeSkill = null;
		SetPsFeedbackId(null);
		Model.PsFeedbackId = null;
	}

	public static void TryPlayCharageEffect(EKSC_OperateType operateType, float time)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)operateType != 2)
		{
			RemoveChargeEffect();
		}
		else
		{
			if (Model.BindFollowerSkills == null || !Model.BindFollowerSkills.TryGetValue((EKSC_OperateType)1, out List<TDPlayerDefine.ISkill> value) || value == null || value.Count == 0)
			{
				return;
			}
			bool flag = false;
			TDPlayerDefine.ISkill skill = null;
			int num = -1;
			if (time > value[0].Time)
			{
				flag = true;
				skill = value[0];
				num = 0;
			}
			else
			{
				for (int num2 = value.Count - 1; num2 >= 0; num2--)
				{
					if (time <= value[num2].Time)
					{
						skill = value[num2];
						num = num2;
						break;
					}
				}
			}
			TowerDefensePlayerModel model = Model;
			Entity? possessedFollowerEntity = model.PossessedFollowerEntity;
			CharacterGameplayCueComponent characterGameplayCueComponent = ((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterGameplayCueComponent>() : null);
			if (characterGameplayCueComponent == null)
			{
				return;
			}
			if (flag && !model.LastSkillChargeFull)
			{
				model.LastSkillChargeFull = true;
				if (skill.ChargeFullCueId > 0)
				{
					characterGameplayCueComponent.AddCue(skill.ChargeFullCueId, new GameplayCueParam
					{
						Instant = true
					});
				}
				SetPsFeedbackId(skill.PsFeedback);
			}
			if (model.ChargeSkill == skill)
			{
				return;
			}
			if (model.ChargeSkill != null && model.ChargeSkill.ChargeFullCueId > 0)
			{
				characterGameplayCueComponent.AddCue(model.ChargeSkill.ChargeFullCueId, new GameplayCueParam
				{
					Instant = true
				});
			}
			if (model.ChargeCueHandle > 0)
			{
				characterGameplayCueComponent.RemoveCueByHandle(model.ChargeCueHandle);
				model.ChargeCueHandle = 0;
			}
			if (skill != null)
			{
				_ = skill.ChargeCueId;
				if (skill.ChargeCueId > 0)
				{
					model.ChargeCueHandle = characterGameplayCueComponent.AddCue(skill.ChargeCueId);
				}
			}
			SetPsFeedbackId((num + 1 < value.Count) ? value[num + 1].PsFeedback : null);
			model.ChargeSkill = skill;
		}
	}

	private static Dictionary<string, int>? GetFollowerSkillName2Index(AKSC_Entity_AssistMachine? kscEntity)
	{
		if (kscEntity == null)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "获取跟随物<技能名,索引>异常,错误的逻辑实体", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		UKSC_SkillComp skillComp = ((AKSC_Entity)kscEntity).GetSkillComp();
		TArray<UKSC_Skill> val = ((skillComp != null) ? skillComp.Skills_ : null);
		int? num = val?.Num();
		if (!num.HasValue || num == 0)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "获取跟随物<技能名,索引>异常,实体没有技能", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < num; i++)
		{
			UKSC_Skill val2 = val.Get(i);
			UKSC_DA_Skill val3 = ((val2 != null) ? val2.DaSkill_ : null);
			if (val3 == null)
			{
				KscLog.Info(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "获取跟随物<技能名,索引>忽略", ("index", (object)i));
				continue;
			}
			string name = ((UnrealUObject)val3).GetName();
			dictionary[name] = i;
		}
		return dictionary;
	}

	private static int[]? GetFollowerProxySkillIds(int proxyId)
	{
		if (Model.PossessedFollowerProxies == null || Model.PossessedFollowerProxies.Count <= 0)
		{
			return null;
		}
		return GetPossessedFollowerProxy(proxyId)?.SkillIds;
	}

	public static void BindFollowerOperateSkills(AKSC_Entity_AssistMachine? kscEntity, int? proxyId)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (kscEntity == null)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "跟随物锚定战斗实体非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!proxyId.HasValue)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "跟随物输入非法的proxy id", ("kscEntity", (object)kscEntity));
			return;
		}
		int[] followerProxySkillIds = GetFollowerProxySkillIds(proxyId.Value);
		if (followerProxySkillIds == null)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "跟随物Proxy没有技能", ("kscEntity", (object)kscEntity));
			return;
		}
		if (Model.BindFollowerSkills == null)
		{
			Model.BindFollowerSkills = new Dictionary<EKSC_OperateType, List<TDPlayerDefine.ISkill>>();
		}
		if (Model.SkillId2SkillData == null)
		{
			Model.SkillId2SkillData = new Dictionary<int, TDPlayerDefine.ISkill>();
		}
		int[] array = followerProxySkillIds;
		foreach (int num in array)
		{
			if (Model.AllSkillId2SkillData != null && Model.AllSkillId2SkillData.TryGetValue(num, out TDPlayerDefine.ISkill value))
			{
				EKSC_OperateType operateType = value.OperateType;
				if (!Model.BindFollowerSkills.TryGetValue(operateType, out List<TDPlayerDefine.ISkill> value2) || value2 == null)
				{
					value2 = new List<TDPlayerDefine.ISkill>();
					Model.BindFollowerSkills[operateType] = value2;
				}
				UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("skillId", num);
				buffer[1] = ("skillData", value);
				KscLog.Info(KscLog.EModule.Skill, (ELogAuthor)85, (UObject?)(object)kscWorld, "跟随物技能操作绑定", buffer);
				value2.Add(value);
				Model.SkillId2SkillData[num] = value;
			}
			else
			{
				KscLog.Info(KscLog.EModule.Skill, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "辅助机技能操作绑定失败", ("skillId", (object)num));
			}
		}
		foreach (KeyValuePair<EKSC_OperateType, List<TDPlayerDefine.ISkill>> bindFollowerSkill in Model.BindFollowerSkills)
		{
			bindFollowerSkill.Value.Sort((TDPlayerDefine.ISkill a, TDPlayerDefine.ISkill b) => b.Time.CompareTo(a.Time));
		}
	}

	public static void UnBindFollowerOperateSkills()
	{
		SetFollowerSKillAutoCast(bEnable: false, bForce: true);
		Model.BindFollowerSkills?.Clear();
		Model.SkillId2SkillData?.Clear();
	}

	public static void ClearFollowerKSCData()
	{
		RemoveChargeEffect();
		RemoveFollowerCue();
		ClearFollowerCdCue();
		AKSC_Entity_AssistMachine possessedFollowerKscEntity = Model.PossessedFollowerKscEntity;
		if (possessedFollowerKscEntity != null)
		{
			FOnSkillCD onSkillCD = possessedFollowerKscEntity.OnSkillCD;
			if (onSkillCD != null)
			{
				((FScriptDelegate)onSkillCD).Unbind();
			}
			FOnSkillReady onSkillReady = possessedFollowerKscEntity.OnSkillReady;
			if (onSkillReady != null)
			{
				((FScriptDelegate)onSkillReady).Unbind();
			}
			UKSC_SkillComp skillComp = ((AKSC_Entity)possessedFollowerKscEntity).GetSkillComp();
			UKSC_AttrSet val = ((skillComp != null) ? skillComp.AttrSet_ : null);
			if (val != null)
			{
				if (DelegateSkillCoolDown != null)
				{
					val.RemoveAttrListen((EKSC_AttrType)117, ref DelegateSkillCoolDown);
					DelegateSkillCoolDown = null;
				}
				if (DelegateSkillCoolDownChange != null)
				{
					val.RemoveAttrListen((EKSC_AttrType)118, ref DelegateSkillCoolDownChange);
					DelegateSkillCoolDownChange = null;
				}
			}
		}
		if (EventSystem.Instance.Has<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, RefreshFolloerCdCue))
		{
			EventSystem.Instance.Remove<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, RefreshFolloerCdCue);
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnFollowerCDAttr));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int>(OnFollowerCDChangeAttr));
	}

	public static void ListenFollowerCDAttribute()
	{
		AKSC_Entity_AssistMachine? possessedFollowerKscEntity = Model.PossessedFollowerKscEntity;
		object obj;
		if (possessedFollowerKscEntity == null)
		{
			obj = null;
		}
		else
		{
			UKSC_SkillComp skillComp = ((AKSC_Entity)possessedFollowerKscEntity).GetSkillComp();
			obj = ((skillComp != null) ? skillComp.AttrSet_ : null);
		}
		UKSC_AttrSet val = (UKSC_AttrSet)obj;
		if (val == null)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机:监听CD属性异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DelegateSkillCoolDown = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnFollowerCDAttr));
		val.AssignAttrListen((EKSC_AttrType)117, ref DelegateSkillCoolDown);
		DelegateSkillCoolDownChange = DelegateUtils.ToManualReleaseDelegate<FOnKSCAttrChange>((Delegate)new Action<EKSC_AttrType, int>(OnFollowerCDChangeAttr));
		val.AssignAttrListen((EKSC_AttrType)118, ref DelegateSkillCoolDownChange);
	}

	private static void OnFollowerCDAttr(EKSC_AttrType attrType, int value)
	{
		UpdateFollowMontageSkillCD();
	}

	private static void OnFollowerCDChangeAttr(EKSC_AttrType attrType, int value)
	{
		UpdateFollowMontageSkillCD();
	}

	private static void UpdateFollowMontageSkillCD()
	{
		AKSC_Entity_AssistMachine? possessedFollowerKscEntity = Model.PossessedFollowerKscEntity;
		UKSC_SkillComp val = ((possessedFollowerKscEntity != null) ? ((AKSC_Entity)possessedFollowerKscEntity).GetSkillComp() : null);
		if (val == null)
		{
			return;
		}
		float skillCollDown = val.GetSkillCollDown();
		Entity? possessedFollowerEntity = Model.PossessedFollowerEntity;
		CharacterSkillCdComponent characterSkillCdComponent = ((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterSkillCdComponent>() : null);
		if (characterSkillCdComponent == null)
		{
			return;
		}
		Dictionary<int, TDPlayerDefine.ISkill> skillId2SkillData = Model.SkillId2SkillData;
		if (skillId2SkillData == null)
		{
			return;
		}
		foreach (KeyValuePair<int, TDPlayerDefine.ISkill> item in skillId2SkillData)
		{
			TDPlayerDefine.ISkill value = item.Value;
			if (value.SkillType == TDPlayerDefine.ESkillType.MontageSkill)
			{
				characterSkillCdComponent.ModifyCdInfo(value.SkillId, (int)skillCollDown);
			}
		}
	}

	public static void OnFollowerEnterSkillCd(int skillIndex, float cd)
	{
		if (Model.CurrentFollowerProxyId.HasValue)
		{
			RefreshFolloerCdCue();
			EventSystem.Instance.Emit(EEventName.TrapFollowerSkillCd, Model.CurrentFollowerProxyId.Value, cd);
		}
	}

	public static TDPlayerDefine.ISkill? GetFollowListenSkillData(int proxyId)
	{
		if (KscUtil.GetFollowerCdSkillByProxy(proxyId) != 1)
		{
			return null;
		}
		int[] followerProxySkillIds = GetFollowerProxySkillIds(proxyId);
		if (followerProxySkillIds == null || followerProxySkillIds.Length != 1)
		{
			return null;
		}
		Dictionary<int, TDPlayerDefine.ISkill>? allSkillId2SkillData = Model.AllSkillId2SkillData;
		if (allSkillId2SkillData == null || !allSkillId2SkillData.TryGetValue(followerProxySkillIds[0], out TDPlayerDefine.ISkill value))
		{
			return null;
		}
		return value;
	}

	public static TDPlayerDefine.ISkill? GetSkillDataByRowId(int CDSkillRowId)
	{
		Dictionary<int, TDPlayerDefine.ISkill>? skillId2SkillData = Model.SkillId2SkillData;
		if (skillId2SkillData == null || !skillId2SkillData.TryGetValue(CDSkillRowId, out TDPlayerDefine.ISkill value))
		{
			return null;
		}
		return value;
	}

	public static void SetListenSkillCD(AKSC_Entity_AssistMachine? kscEntity, int? proxyId)
	{
		if (!proxyId.HasValue || kscEntity == null)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机输入非法的proxy id", ("proxyId", (object)proxyId));
			return;
		}
		FOnSkillCD onSkillCD = kscEntity.OnSkillCD;
		if (onSkillCD != null)
		{
			((FScriptDelegate)onSkillCD).Unbind();
		}
		FOnSkillReady onSkillReady = kscEntity.OnSkillReady;
		if (onSkillReady != null)
		{
			((FScriptDelegate)onSkillReady).Unbind();
		}
		TDPlayerDefine.ISkill followListenSkillData = GetFollowListenSkillData(proxyId.Value);
		if (followListenSkillData == null)
		{
			if (EventSystem.Instance.Has<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, RefreshFolloerCdCue))
			{
				EventSystem.Instance.Remove<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, RefreshFolloerCdCue);
			}
		}
		else if (followListenSkillData.SkillType == TDPlayerDefine.ESkillType.KscSkill)
		{
			KscLog.Info(KscLog.EModule.Skill, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机监听KSC技能CD", ("KSCSkillId", (object)followListenSkillData.SkillId));
			kscEntity.ListenCDSkillIndex = followListenSkillData.SkillId;
			FOnSkillCD onSkillCD2 = kscEntity.OnSkillCD;
			if (onSkillCD2 != null)
			{
				onSkillCD2.Bind((Action<int, float>)OnFollowerEnterSkillCd);
			}
			kscEntity.ListenSkillReadyIndex = followListenSkillData.SkillId;
			FOnSkillReady onSkillReady2 = kscEntity.OnSkillReady;
			if (onSkillReady2 != null)
			{
				onSkillReady2.Bind((Action)OnSkillReady);
			}
		}
		else if (!EventSystem.Instance.Has<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, RefreshFolloerCdCue))
		{
			EventSystem.Instance.Add<GroupSkillCdInfo>(EEventName.CharSkillCountChanged, RefreshFolloerCdCue);
		}
	}

	public static float GetFollowerSkillRemainCD(int proxyId)
	{
		return GetFollowerSkillCDInner(proxyId, bRemainCd: true);
	}

	public static float GetFollowerSkillCD(int proxyId)
	{
		return GetFollowerSkillCDInner(proxyId, bRemainCd: false);
	}

	private static float GetFollowerSkillCDInner(int proxyId, bool bRemainCd)
	{
		TDPlayerDefine.ISkill followListenSkillData = GetFollowListenSkillData(proxyId);
		if (followListenSkillData == null)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机没有CD技能", ("proxyId", (object)proxyId));
			return 0f;
		}
		AKSC_Entity_AssistMachine possessedFollowerKscEntity = Model.PossessedFollowerKscEntity;
		if (possessedFollowerKscEntity == null)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防监听辅助机实体不存在", ("proxyId", (object)proxyId));
			return 0f;
		}
		if (followListenSkillData.SkillType == TDPlayerDefine.ESkillType.MontageSkill)
		{
			Entity? possessedFollowerEntity = Model.PossessedFollowerEntity;
			GroupSkillCdInfo groupSkillCdInfo = ((possessedFollowerEntity != null) ? possessedFollowerEntity.GetComponent<CharacterSkillCdComponent>() : null)?.GetGroupSkillCdInfo(followListenSkillData.SkillId);
			if (groupSkillCdInfo == null)
			{
				return 0f;
			}
			if (!bRemainCd)
			{
				return groupSkillCdInfo.CurMaxCd;
			}
			return groupSkillCdInfo.CurRemainingCd;
		}
		UKSC_SkillComp skillComp = ((AKSC_Entity)possessedFollowerKscEntity).GetSkillComp();
		TArray<UKSC_Skill> val = ((skillComp != null) ? skillComp.Skills_ : null);
		int? num = val?.Num();
		int skillId = followListenSkillData.SkillId;
		if (!num.HasValue || skillId >= num)
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机CDSkill不合法", ("proxyId", (object)proxyId));
			return 0f;
		}
		UKSC_Skill val2 = val.Get(skillId);
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			KscLog.Warn(KscLog.EModule.Skill, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防辅助机技能不合法", ("proxyId", (object)proxyId));
			return 0f;
		}
		if (bRemainCd)
		{
			return val2.GetSkillCoolDownRemain();
		}
		return val2.GetSkillCoolDownMax();
	}

	private static void BindFollowerAttrs(AKSC_Entity_AssistMachine? kscEntity, int? proxyId)
	{
		if (kscEntity == null)
		{
			KscLog.Warn(KscLog.EModule.Attr, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "跟随物锚定战斗实体非法", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!proxyId.HasValue)
		{
			KscLog.Warn(KscLog.EModule.Attr, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "跟随物输入非法的proxy id", ("kscEntity", (object)kscEntity));
			return;
		}
		if (Model.PossessedFollowerProxies == null || !Model.PossessedFollowerProxies.TryGetValue(proxyId.Value, out TowerDefenseFollowerProxy value) || value == null)
		{
			UKSC_World? kscWorld = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("kscEntity", kscEntity);
			buffer[1] = ("proxy id", proxyId);
			KscLog.Warn(KscLog.EModule.Attr, (ELogAuthor)85, (UObject?)(object)kscWorld, "跟随物输入非法的proxy", buffer);
			return;
		}
		int? propertyId = value.PropertyId;
		if (!propertyId.HasValue)
		{
			UKSC_World? kscWorld2 = KscEnv.Instance.KscWorld;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("kscEntity", kscEntity);
			buffer2[1] = ("proxy id", proxyId);
			KscLog.Warn(KscLog.EModule.Attr, (ELogAuthor)85, (UObject?)(object)kscWorld2, "跟随物proxy的属性数据异常", buffer2);
		}
		else
		{
			KuroSimpleCombatController.Instance.CurSubController?.SetAttrs((AKSC_Entity)(object)kscEntity, propertyId.Value);
		}
	}

	private static void DoCommit(EKSC_OperateType operateType, float time)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlayerFollowerEnabled())
		{
			if ((int)operateType == 0 || Model.IsInCharge)
			{
				if ((int)operateType == 0)
				{
					Model.IsInCharge = true;
				}
				else if ((int)operateType == 1)
				{
					Model.IsInCharge = false;
				}
				TryPlayCharageEffect(operateType, time);
				if ((int)operateType == 0)
				{
					SetFollowerSKillAutoCast(!Model.IsInAutoCast, bForce: false);
				}
				TDPlayerDefine.ISkill followerSkillByOperateType = GetFollowerSkillByOperateType(operateType, time);
				if (followerSkillByOperateType != null)
				{
					BeginSkillFollower(followerSkillByOperateType);
				}
			}
		}
		else if ((int)operateType == 0 && !Info.Instance.IsInTouch())
		{
			KscLog.Info(KscLog.EModule.Input, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防输入层请求陷阱", default(ReadOnlySpan<(string, object)>));
			TowerDefenseEventController.Instance.OccupyTrap();
		}
		else if ((int)operateType == 1 && Info.Instance.IsInTouch())
		{
			KscLog.Info(KscLog.EModule.Input, (ELogAuthor)85, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防输入层请求陷阱", default(ReadOnlySpan<(string, object)>));
			TowerDefenseEventController.Instance.OccupyTrap();
		}
	}

	private static void DoUseItem()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (!RouletteModel.Instance.IsExploreRouletteOpen() || !TrapDefenseModel.Instance.GetCurInstToLevelDataHasShop())
		{
			return;
		}
		int? exploreSkillId = TrapDefenseModel.Instance.BattleData.GetExploreSkillId();
		if (!exploreSkillId.HasValue)
		{
			return;
		}
		Nullable trapDefenseItemByExploreToolId = TrapDefenseConfig.Instance.GetTrapDefenseItemByExploreToolId(exploreSkillId.Value);
		if (trapDefenseItemByExploreToolId.HasValue)
		{
			TrapDefenseModel instance = TrapDefenseModel.Instance;
			object obj;
			TrapDefenseItem value;
			if (instance == null)
			{
				obj = null;
			}
			else
			{
				TrapDefenseBattleInventoryData battleInventoryData = instance.BattleInventoryData;
				value = trapDefenseItemByExploreToolId.Value;
				obj = battleInventoryData.GetItemData(value.Id);
			}
			TrapDefenseBattleItemData trapDefenseBattleItemData = (TrapDefenseBattleItemData)obj;
			if (trapDefenseBattleItemData != null && trapDefenseBattleItemData.InventoryCount > 0)
			{
				TrapDefenseController instance2 = TrapDefenseController.Instance;
				value = trapDefenseItemByExploreToolId.Value;
				instance2.RequestTrapDefenseUseItem(value.Id);
			}
		}
	}

	public static void HandleUseItem()
	{
		DoUseItem();
	}

	public static void HandleTowerDefenseCommitFast()
	{
		DoCommit((EKSC_OperateType)0, 0f);
	}

	public static void HandleTowerDefenseCommit(EKSC_OperateType operateType, float time)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		DoCommit(operateType, time);
	}

	public static void HandleTowerFollowerSelect(int proxyId)
	{
		TowerDefenseEventController.Instance.CancelCurrentPreviewTrap();
		SetFollowerProxy(proxyId);
		EnablePlayerFollower(isEnable: true);
	}

	public static void PlayerDoSkill(int skillIndex)
	{
		WorldEntity worldEntity = Model?.PendingRoleHandle?.Entity;
		if (worldEntity != null)
		{
			DoSkill((Entity)(object)worldEntity, skillIndex);
		}
	}

	public static void DoSkill(Entity entity, int skillIndex)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		long? num = entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
		if (!num.HasValue)
		{
			KscLog.Warn(KscLog.EModule.Input, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防触发技能失败:无creatureId", default(ReadOnlySpan<(string, object)>));
			return;
		}
		KscEntityHandle kscEntityHandle = KuroSimpleCombatController.Instance.CurSubModel.GetKscEntityHandle(num.Value);
		if (kscEntityHandle == null || !kscEntityHandle.Valid)
		{
			KscLog.Warn(KscLog.EModule.Input, (ELogAuthor)86, (UObject?)(object)KscEnv.Instance.KscWorld, "塔防触发技能失败:无绑定的kscEntity", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AKSC_Entity kscEntity = kscEntityHandle.KscEntity;
		if (kscEntity == null)
		{
			return;
		}
		if (kscEntity is AKSC_Entity_AssistMachine)
		{
			TsBaseCharacter tsBaseCharacter = entity.GetComponent<CharacterActorComponent>()?.Actor;
			if (tsBaseCharacter != null)
			{
				FTransformDouble val = ((AActor)tsBaseCharacter).D_GetTransform();
				((AKSC_Entity_AssistMachine)kscEntity).D_Fire(ref val, skillIndex);
			}
		}
		else
		{
			kscEntity.TryActiveSKill(skillIndex);
		}
	}
}
