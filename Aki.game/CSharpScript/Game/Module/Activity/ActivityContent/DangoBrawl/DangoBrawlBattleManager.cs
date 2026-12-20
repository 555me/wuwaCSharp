using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Entity.Component;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.FSM.State;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Playback;
using CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBattleManager
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadEntityResourceInternal_003Ed__68 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoBrawlBattleManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DangoBrawlBattleManager dangoBrawlBattleManager = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						List<UniTask> list = new List<UniTask>();
						if (dangoBrawlBattleManager.SelfEntity != null)
						{
							dangoBrawlBattleManager.CollectEntityLoadTasks(dangoBrawlBattleManager.SelfEntity, list);
						}
						if (dangoBrawlBattleManager.OpponentEntity != null)
						{
							dangoBrawlBattleManager.CollectEntityLoadTasks(dangoBrawlBattleManager.OpponentEntity, list);
						}
						UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadEntityResourceInternal_003Ed__68>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val2.GetResult();
					dangoBrawlBattleManager.SelfEntity?.GetComponent<DangoBrawlMontageComponent>()?.ResetTerminalState();
					dangoBrawlBattleManager.OpponentEntity?.GetComponent<DangoBrawlMontageComponent>()?.ResetTerminalState();
					dangoBrawlBattleManager.SelfEntity?.GetComponent<DangoBrawlMontageComponent>()?.PlayMontage(EDangoBrawlMontageState.Idle);
					dangoBrawlBattleManager.OpponentEntity?.GetComponent<DangoBrawlMontageComponent>()?.PlayMontage(EDangoBrawlMontageState.Idle);
				}
				finally
				{
					if (num < 0)
					{
						dangoBrawlBattleManager.LoadEntityTask = null;
					}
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

	private int RoundInternal;

	protected int SelfId;

	protected int OpponentId;

	protected int ChallengeId;

	protected int Coin;

	protected int LoseCount;

	protected int WinCount;

	public bool IsRestoreFight;

	public bool NeedTrashTalk;

	public List<IDangoBrawlBattleAction> BattleReport = new List<IDangoBrawlBattleAction>();

	public int CurrentBattleProgress;

	public bool? IsWin;

	public bool? ReportEnd;

	public bool FinalWin;

	public DangoBrawlRoundSwitchNotify? LastRoundSwitch;

	public ActivityGameplayEntity? SelfEntity;

	public ActivityGameplayEntity? OpponentEntity;

	private Nullable LoadEntityTask;

	public DangoBrawlFightingClock? FightingClock;

	public DangoBrawlBattleReportPlayer? BattleReportPlayer;

	public DangoBrawlDamageReporter? Damage;

	protected bool DangoReady;

	protected DangoBrawlFsm? BattleFsm;

	private const string DAMAGE_DA_REASON = "DangoBrawlDamageDA";

	private readonly Dictionary<string, float> DamageDALastPlayMs = new Dictionary<string, float>();

	private const string HIT_FLASH_REASON = "DangoBrawlHitFlash";

	private readonly Dictionary<int, float> HitFlashLastPlayMs = new Dictionary<int, float>();

	private readonly Dictionary<int, bool> FighterUidToIsSelfMap = new Dictionary<int, bool>();

	public TimerSystemInstance DangoBrawlTimerSystem = new TimerSystemInstance();

	private TimerHandle? TimerHandle;

	protected bool IsPause;

	private int PauseViewCount;

	public bool IsForceEnterFinalState { get; private set; }

	public bool IsLeavingBattle { get; private set; }

	public bool HasEnteredAdditionRound { get; private set; }

	public int Round
	{
		get
		{
			return RoundInternal;
		}
		set
		{
			RoundInternal = value;
		}
	}

	public void SetIsLeavingBattle(bool value)
	{
		IsLeavingBattle = value;
	}

	public void SetForceEnterFinalState(bool force)
	{
		IsForceEnterFinalState = force;
	}

	public void SetHasEnteredAdditionRound(bool value)
	{
		HasEnteredAdditionRound = value;
	}

	public void Init()
	{
		BattleFsm = new DangoBrawlFsm();
		BattleFsm.Init();
		Damage = new DangoBrawlDamageReporter();
		HasEnteredAdditionRound = false;
	}

	public void Destroy()
	{
		DestroyEntity(isSelf: true);
		DestroyEntity(isSelf: false);
		ClearTimerSystem();
		BattleFsm?.Clear();
		BattleFsm = null;
		DestroyBattleReportPlayer();
		Damage?.Reset();
		Damage = null;
		DangoBrawlModel.Instance.ResetPlayRate();
		IsForceEnterFinalState = false;
		HasEnteredAdditionRound = false;
	}

	public void DestroyBattleReportPlayer()
	{
		if (BattleReportPlayer != null)
		{
			BattleReportPlayer.Destroy();
			BattleReportPlayer = null;
		}
	}

	public void OnBaseNotify(DangoBrawlInstBaseNotify resp)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		int selfId = SelfId;
		int opponentId = OpponentId;
		int roleId = resp.RoleId;
		int opponentId2 = resp.OpponentId;
		SelfId = roleId;
		OpponentId = opponentId2;
		ChallengeId = resp.ChallengeId;
		Round = resp.RoundNum;
		Coin = resp.Coin;
		WinCount = resp.WinCount;
		LoseCount = resp.LoseCount;
		IsRestoreFight = (int)resp.Phase == 3;
		RefreshHasEnteredAdditionRound(resp.WinCount);
		bool flag = selfId != roleId;
		if (flag)
		{
			CreateEntity(roleId, isSelf: true);
		}
		bool flag2 = opponentId != opponentId2;
		if (flag2)
		{
			CreateEntity(opponentId2, isSelf: false);
		}
		if (!IsRestoreFight)
		{
			NeedTrashTalk = true;
		}
		if (flag | flag2)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlEntityCreate, flag, flag2);
		}
		DangoBrawlFsm? battleFsm = BattleFsm;
		if (battleFsm != null)
		{
			UniTaskExtensions.Forget(battleFsm.ChangeState(EDangoBrawlFsmState.GameStart));
		}
		UpdateFighterInfo((IList<DangoBrawlFighterInfo>?)resp.Fighters);
	}

	protected void CreateEntity(int dangoId, bool isSelf)
	{
		IDangoBrawlEntityData data = new IDangoBrawlEntityData
		{
			DangoId = dangoId,
			Identity = ((!isSelf) ? EDangoBrawlSide.Opponent : EDangoBrawlSide.Self)
		};
		DestroyEntity(isSelf);
		LoadEntityTask = null;
		if (isSelf)
		{
			SelfEntity = ActivityGameplayEntitySystem.CreateEntity(EActivityEntityKind.DangoBrawlDango, data);
		}
		else
		{
			OpponentEntity = ActivityGameplayEntitySystem.CreateEntity(EActivityEntityKind.DangoBrawlDango, data);
		}
	}

	public ActivityGameplayEntity? GetEntity(bool isSelf)
	{
		if (!isSelf)
		{
			return OpponentEntity;
		}
		return SelfEntity;
	}

	public void ShowSceneDamageText(int sceneDamageConfigId, int targetFighterUid, int value, bool isCrit, bool isCure)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		UDamageUiManager ueDamageUiManager = DamageUiManager.Instance.UeDamageUiManager;
		if (ueDamageUiManager == null)
		{
			return;
		}
		if (!DamageUiManager.Instance.IsUeDamageConfigRegistered(sceneDamageConfigId))
		{
			Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[ShowSceneDamageText] 飘字配置未注册进UE(缺 DamageText 行或未勾 UseForOptimization)，跳过", new ReadOnlySpan<(string, object)>(("sceneDamageConfigId", (object)sceneDamageConfigId)));
			return;
		}
		bool isSelfByFighterUid = GetIsSelfByFighterUid(targetFighterUid);
		DangoBrawlActorComponent dangoBrawlActorComponent = GetEntity(isSelfByFighterUid)?.GetComponent<DangoBrawlActorComponent>();
		if (dangoBrawlActorComponent != null)
		{
			FVectorDouble actorWorldLocation = dangoBrawlActorComponent.GetActorWorldLocation();
			FDamageInfo val = DamageUiManager.Instance.CreateDamageInfoForScene(value, sceneDamageConfigId, actorWorldLocation, isSelfByFighterUid, isCrit, isCure, "");
			ueDamageUiManager.AddDamageInfo(ref val);
		}
	}

	public void ShowUiDamageText(int uiDamageConfigId, UUIItem targetUiItem, bool isSelf, int value, bool isCrit, bool isCure, Nullable offset = null)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		UDamageUiManager ueDamageUiManager = DamageUiManager.Instance.UeDamageUiManager;
		if (ueDamageUiManager != null && targetUiItem != null)
		{
			if (!DamageUiManager.Instance.IsUeDamageConfigRegistered(uiDamageConfigId))
			{
				Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[ShowUiDamageText] 飘字配置未注册进UE(缺 DamageText 行或未勾 UseForOptimization)，跳过", new ReadOnlySpan<(string, object)>(("uiDamageConfigId", (object)uiDamageConfigId)));
				return;
			}
			FVector2D lguiPos = DamageUiManager.Instance.ConvertUiItemToLguiPosition(targetUiItem, offset);
			FDamageInfo val = DamageUiManager.Instance.CreateDamageInfoForLgui(value, uiDamageConfigId, lguiPos, isSelf, isCrit, isCure, "");
			ueDamageUiManager.AddDamageInfo(ref val);
		}
	}

	public int GetDangoId(bool isSelf)
	{
		if (!isSelf)
		{
			return OpponentId;
		}
		return SelfId;
	}

	public void ShowDamageDA(int targetFighterUid, string? targetDA, string? oppositeDA, int internalMs)
	{
		bool isSelfByFighterUid = GetIsSelfByFighterUid(targetFighterUid);
		PlayDamageDAOnSide(targetDA, isSelfByFighterUid, internalMs);
		PlayDamageDAOnSide(oppositeDA, !isSelfByFighterUid, internalMs);
	}

	private void PlayDamageDAOnSide(string? effectPath, bool isSelf, int internalMs)
	{
		if (string.IsNullOrEmpty(effectPath))
		{
			return;
		}
		if (internalMs > 0 && FightingClock != null)
		{
			string key = $"{effectPath}|{(isSelf ? 1 : 0)}";
			float elapsed = FightingClock.Elapsed;
			if (DamageDALastPlayMs.TryGetValue(key, out var value) && elapsed - value < (float)internalMs)
			{
				return;
			}
			DamageDALastPlayMs[key] = elapsed;
		}
		Nullable transform = (GetEntity(isSelf)?.GetComponent<DangoBrawlActorComponent>())?.GetRootBoneTransform();
		if (transform.HasValue)
		{
			EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, in transform, effectPath, "DangoBrawlDamageDA", new EffectContext());
		}
	}

	public void PlayHitFlash(int targetFighterUid)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		bool isSelfByFighterUid = GetIsSelfByFighterUid(targetFighterUid);
		int dangoId = GetDangoId(isSelfByFighterUid);
		object obj;
		if (!isSelfByFighterUid)
		{
			Nullable opponentConfigById = DangoBrawlConfig.Instance.GetOpponentConfigById(dangoId);
			if (!opponentConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlOpponent valueOrDefault = opponentConfigById.GetValueOrDefault();
				obj = valueOrDefault.HitDAPath;
			}
		}
		else
		{
			Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(dangoId);
			if (!roleConfigById.HasValue)
			{
				obj = null;
			}
			else
			{
				DangoBrawlRole valueOrDefault2 = roleConfigById.GetValueOrDefault();
				obj = valueOrDefault2.HitDAPath;
			}
		}
		string daPath = (string)obj;
		if (string.IsNullOrEmpty(daPath))
		{
			return;
		}
		if (FightingClock != null)
		{
			float elapsed = FightingClock.Elapsed;
			int hitDAInterval = DangoBrawlConfig.Instance.GetHitDAInterval();
			if (HitFlashLastPlayMs.TryGetValue(targetFighterUid, out var value) && elapsed - value < (float)hitDAInterval)
			{
				return;
			}
			HitFlashLastPlayMs[targetFighterUid] = elapsed;
		}
		DangoBrawlActorComponent dangoBrawlActorComponent = GetEntity(isSelfByFighterUid)?.GetComponent<DangoBrawlActorComponent>();
		ACharacter actor = dangoBrawlActorComponent?.SpawnedActor;
		USkeletalMeshComponent mesh = dangoBrawlActorComponent?.GetBodyMesh();
		if (actor == null || mesh == null)
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<PD_CharacterControllerData_C>(daPath, (Action<PD_CharacterControllerData_C, string>)((PD_CharacterControllerData_C? asset, string _) =>
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			if (asset == null)
			{
				Log.Instance.Error((ELogModule)348, (ELogAuthor)78, "[PlayHitFlash] 受击闪白 DA 加载失败", new ReadOnlySpan<(string, object)>(("daPath", (object)daPath)));
			}
			else if (((UnrealObject)actor).IsValid() && ((UnrealObject)mesh).IsValid())
			{
				CharRenderingComponent charRenderingComponent = (actor as TsBaseCharacter)?.CharRenderingComponent;
				if (charRenderingComponent == null)
				{
					charRenderingComponent = ((AActor)actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass())) as CharRenderingComponent;
				}
				if (charRenderingComponent == null)
				{
					charRenderingComponent = ((AActor)actor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(CharRenderingComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) as CharRenderingComponent;
					charRenderingComponent?.Init(ECharacterRenderingType.Effect);
					charRenderingComponent?.SetLogicOwner((AActor?)(object)actor);
				}
				charRenderingComponent?.QuickInitAndAddDataWithMeshComponent((UObject)(object)asset, (UMeshComponent?)(object)mesh);
			}
		}), 100, "js_undefined");
	}

	public bool GetIsSelfByFighterUid(int fighterUid)
	{
		bool value;
		return FighterUidToIsSelfMap.TryGetValue(fighterUid, out value) & value;
	}

	public int GetOppositeFighterUid(int fighterUid)
	{
		foreach (KeyValuePair<int, bool> item in FighterUidToIsSelfMap)
		{
			if (item.Key != fighterUid)
			{
				return item.Key;
			}
		}
		return fighterUid;
	}

	public IReadOnlyDictionary<int, bool> GetFighterUidToIsSelfMap()
	{
		return FighterUidToIsSelfMap;
	}

	public void DestroyEntity(bool isSelf)
	{
		ActivityGameplayEntitySystem.DestroyEntity(isSelf ? SelfEntity : OpponentEntity);
		if (isSelf)
		{
			SelfEntity = null;
		}
		else
		{
			OpponentEntity = null;
		}
	}

	public DangoBrawlFsm? GetBattleFsm()
	{
		return BattleFsm;
	}

	public void CacheRoundSwitch(DangoBrawlRoundSwitchNotify resp)
	{
		LastRoundSwitch = resp;
		Round = resp.RoundNum;
		WinCount = resp.WinCount;
		LoseCount = resp.LoseCount;
		int opponentId = OpponentId;
		int num = (OpponentId = resp.OpponentId);
		if (opponentId != num)
		{
			CreateEntity(num, isSelf: false);
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlEntityCreate, p1: false, p2: true);
		}
		NeedTrashTalk = true;
		UpdateFighterInfo((IList<DangoBrawlFighterInfo>?)resp.Fighters);
	}

	public void UpdateFighterInfo(IList<DangoBrawlFighterInfo>? fighters)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (fighters == null)
		{
			return;
		}
		foreach (DangoBrawlFighterInfo fighter in fighters)
		{
			ActivityGameplayEntity activityGameplayEntity = (((int)fighter.Camp == 0) ? SelfEntity : OpponentEntity);
			if (activityGameplayEntity == null)
			{
				continue;
			}
			DangoAttributeComponent component = activityGameplayEntity.GetComponent<DangoAttributeComponent>();
			if (component == null)
			{
				continue;
			}
			component.ClearData();
			foreach (KeyValuePair<int, int> initFinalAttr in fighter.InitFinalAttrs)
			{
				component.SetAttribute(initFinalAttr.Key, initFinalAttr.Value);
			}
		}
	}

	private void RefreshHasEnteredAdditionRound(int winCount)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(ChallengeId);
		int num;
		DangoBrawlChallenge valueOrDefault;
		if (!challengeConfigById.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = challengeConfigById.GetValueOrDefault();
			num = valueOrDefault.AdditionRound;
		}
		int num2 = num;
		int num3;
		if (!challengeConfigById.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = challengeConfigById.GetValueOrDefault();
			num3 = valueOrDefault.WinCount;
		}
		int num4 = num3;
		HasEnteredAdditionRound = num2 > 0 && winCount >= num4;
	}

	public bool IsFinalRound()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable challengeConfigById = DangoBrawlConfig.Instance.GetChallengeConfigById(ChallengeId);
		if (!challengeConfigById.HasValue)
		{
			return false;
		}
		int loseCount = LoseCount;
		DangoBrawlChallenge value = challengeConfigById.Value;
		if (loseCount >= value.HpCount)
		{
			return true;
		}
		int round = Round;
		value = challengeConfigById.Value;
		return round >= value.RoundListLength;
	}

	public UniTask LoadEntityResource()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (LoadEntityTask.HasValue)
		{
			return LoadEntityTask.Value;
		}
		UniTask val = LoadEntityResourceInternal();
		LoadEntityTask = val.Preserve();
		return LoadEntityTask.Value;
	}

	[AsyncStateMachine(typeof(_003CLoadEntityResourceInternal_003Ed__68))]
	private UniTask LoadEntityResourceInternal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadEntityResourceInternal_003Ed__68 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadEntityResourceInternal_003Ed__68>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CollectEntityLoadTasks(ActivityGameplayEntity entity, List<UniTask> tasks)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		DangoBrawlActorComponent dangoBrawlActorComponent = entity.CheckGetComponent<DangoBrawlActorComponent>();
		if (dangoBrawlActorComponent != null)
		{
			tasks.Add(dangoBrawlActorComponent.SpawnAsync());
		}
		DangoBrawlMontageComponent dangoBrawlMontageComponent = entity.CheckGetComponent<DangoBrawlMontageComponent>();
		if (dangoBrawlMontageComponent != null)
		{
			tasks.Add(dangoBrawlMontageComponent.LoadAsync());
		}
	}

	public void BattleReportClear()
	{
		BattleReport.Clear();
		CurrentBattleProgress = 0;
		IsWin = null;
		ReportEnd = null;
		DangoReady = false;
		Damage?.Reset();
	}

	public void InitDango(IList<DangoBrawlFighterInfo> fighters)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		FighterUidToIsSelfMap.Clear();
		foreach (DangoBrawlFighterInfo fighter in fighters)
		{
			bool flag = (int)fighter.Camp == 0;
			FighterUidToIsSelfMap[fighter.FighterUId] = flag;
			ActivityGameplayEntity activityGameplayEntity = (flag ? SelfEntity : OpponentEntity);
			if (activityGameplayEntity == null)
			{
				continue;
			}
			activityGameplayEntity.GetComponent<DangoBrawlDataComponent>()?.SetUid(fighter.FighterUId);
			DangoAttributeComponent component = activityGameplayEntity.GetComponent<DangoAttributeComponent>();
			if (component == null)
			{
				continue;
			}
			component.ClearData();
			foreach (KeyValuePair<int, int> initFinalAttr in fighter.InitFinalAttrs)
			{
				component.SetAttribute(initFinalAttr.Key, initFinalAttr.Value);
			}
		}
		DangoReady = true;
		DangoBrawlFsm? battleFsm = BattleFsm;
		if (battleFsm != null && battleFsm.GetCurrentStateType() == EDangoBrawlFsmState.FightingState)
		{
			(BattleFsm?.GetCurrentState() as DangoBrawlFightingState)?.SetReportReady();
		}
	}

	public bool CheckDangoReady()
	{
		if (DangoReady)
		{
			return ReportEnd == true;
		}
		return false;
	}

	public void OnReceiveBattleReport(DangoBrawlFightActionNotify message)
	{
		RepeatedField<DangoBrawlFightActionInfo> val = message.Actions ?? new RepeatedField<DangoBrawlFightActionInfo>();
		if (message.IsEnd)
		{
			ReportEnd = true;
			IsWin = message.PlayerWin;
		}
		if (val.Count > 0)
		{
			List<IDangoBrawlBattleAction> list = new List<IDangoBrawlBattleAction>();
			foreach (DangoBrawlFightActionInfo item in val)
			{
				list.Add(new DangoBrawlBattleAction
				{
					TimeMs = item.TimeMs,
					ActionGroupUid = item.ActionGroupUId,
					SkillCast = item.SkillCast,
					FatigueDamage = item.FatigueDamage,
					BuffChange = item.BuffChange,
					BuffRemove = item.BuffRemove,
					AttrChange = item.AttrChange,
					Death = item.Death,
					BuffTick = item.BuffTick,
					Heal = item.Heal,
					ReflectDamage = item.ReflectDamage,
					WeaponStop = item.WeaponStop,
					ShieldAdd = item.ShieldAdd,
					Lifesteal = item.Lifesteal,
					EffectShow = item.EffectShow,
					InitWeaponCd = item.InitWeaponCd
				});
			}
			bool flag = true;
			for (int i = 1; i < list.Count; i++)
			{
				if (list[i - 1].TimeMs > list[i].TimeMs)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				list.Sort((IDangoBrawlBattleAction a, IDangoBrawlBattleAction b) => a.TimeMs - b.TimeMs);
			}
			List<IDangoBrawlBattleAction> battleReport = BattleReport;
			int num = battleReport.Count - 1;
			if (num < 0 || battleReport[num].TimeMs <= list[0].TimeMs)
			{
				foreach (IDangoBrawlBattleAction item2 in list)
				{
					battleReport.Add(item2);
				}
			}
			else
			{
				List<IDangoBrawlBattleAction> list2 = new List<IDangoBrawlBattleAction>(battleReport.Count + list.Count);
				int num2 = 0;
				int num3 = 0;
				while (num2 < battleReport.Count && num3 < list.Count)
				{
					if (battleReport[num2].TimeMs <= list[num3].TimeMs)
					{
						list2.Add(battleReport[num2++]);
					}
					else
					{
						list2.Add(list[num3++]);
					}
				}
				while (num2 < battleReport.Count)
				{
					list2.Add(battleReport[num2++]);
				}
				while (num3 < list.Count)
				{
					list2.Add(list[num3++]);
				}
				BattleReport = list2;
			}
		}
		if (message.IsEnd)
		{
			LogBattleReportReceived();
			DestroyBattleReportPlayer();
			BattleReportPlayer = new DangoBrawlBattleReportPlayer();
			BattleReportPlayer.Init();
		}
		DangoBrawlFsm? battleFsm = BattleFsm;
		if (battleFsm != null && battleFsm.GetCurrentStateType() == EDangoBrawlFsmState.FightingState && message.IsEnd)
		{
			(BattleFsm.GetCurrentState() as DangoBrawlFightingState)?.SetReportReady();
		}
	}

	private void LogBattleReportReceived()
	{
		List<IDangoBrawlBattleAction> battleReport = BattleReport;
		IReadOnlyDictionary<int, bool> fighterUidToIsSelfMap = GetFighterUidToIsSelfMap();
		for (int i = 0; i < battleReport.Count; i++)
		{
			IDangoBrawlBattleAction a = battleReport[i];
			DescribeActionType(a);
			int key = ResolveActionTargetForLog(a);
			fighterUidToIsSelfMap.TryGetValue(key, out var _);
		}
	}

	private static string DescribeActionType(IDangoBrawlBattleAction a)
	{
		List<string> list = new List<string>();
		if (a.SkillCast != null)
		{
			list.Add("SkillCast");
		}
		if (a.AttrChange != null)
		{
			list.Add("AttrChange");
		}
		if (a.Death != null)
		{
			list.Add("Death");
		}
		if (a.BuffChange != null)
		{
			list.Add("BuffChange");
		}
		if (a.BuffRemove != null)
		{
			list.Add("BuffRemove");
		}
		if (a.BuffTick != null)
		{
			list.Add("BuffTick");
		}
		if (a.FatigueDamage != null)
		{
			list.Add("Fatigue");
		}
		if (a.Heal != null)
		{
			list.Add("Heal");
		}
		if (a.ShieldAdd != null)
		{
			list.Add("Shield");
		}
		if (a.ReflectDamage != null)
		{
			list.Add("Reflect");
		}
		if (a.Lifesteal != null)
		{
			list.Add("Lifesteal");
		}
		if (a.WeaponStop != null)
		{
			list.Add("WeaponStop");
		}
		if (a.EffectShow != null)
		{
			list.Add("EffectShow");
		}
		if (list.Count <= 0)
		{
			return "Empty";
		}
		return string.Join("+", list);
	}

	private static int ResolveActionTargetForLog(IDangoBrawlBattleAction a)
	{
		if (a.AttrChange != null)
		{
			return a.AttrChange.TargetFighterUId;
		}
		if (a.Death != null)
		{
			return a.Death.TargetFighterUId;
		}
		if (a.Heal != null)
		{
			return a.Heal.TargetFighterUId;
		}
		if (a.ShieldAdd != null)
		{
			return a.ShieldAdd.TargetFighterUId;
		}
		if (a.ReflectDamage != null)
		{
			return a.ReflectDamage.TargetFighterUId;
		}
		if (a.Lifesteal != null)
		{
			return a.Lifesteal.TargetFighterUId;
		}
		if (a.SkillCast != null)
		{
			return a.SkillCast.TargetFighterUId;
		}
		return -1;
	}

	private static string DescribeHpFinal(IDangoBrawlBattleAction a)
	{
		if (a.AttrChange == null)
		{
			return "";
		}
		foreach (KeyValuePair<int, int> finalAttr in a.AttrChange.FinalAttrs)
		{
			if (finalAttr.Key == 1)
			{
				return finalAttr.Value.ToString();
			}
		}
		return "";
	}

	public void SetIsPause(bool value)
	{
		IsPause = value;
		RefreshMontagePauseState();
	}

	public void SetIsPauseByView(bool needPause, string reason)
	{
		_ = PauseViewCount;
		if (needPause)
		{
			PauseViewCount++;
		}
		else
		{
			PauseViewCount--;
			if (PauseViewCount < 0)
			{
				PauseViewCount = 0;
			}
		}
		RefreshMontagePauseState();
	}

	private void RefreshMontagePauseState()
	{
		DangoBrawlMontageComponent dangoBrawlMontageComponent = SelfEntity?.GetComponent<DangoBrawlMontageComponent>();
		DangoBrawlMontageComponent dangoBrawlMontageComponent2 = OpponentEntity?.GetComponent<DangoBrawlMontageComponent>();
		if (IsPause || PauseViewCount > 0)
		{
			dangoBrawlMontageComponent?.PauseMontage();
			dangoBrawlMontageComponent2?.PauseMontage();
		}
		else
		{
			dangoBrawlMontageComponent?.ResumeMontage();
			dangoBrawlMontageComponent2?.ResumeMontage();
		}
	}

	public void InitTimerSystem()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		if (TimerHandle != null)
		{
			ClearTimerHandle();
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
		FightingClock = new DangoBrawlFightingClock();
		EventSystem.Instance.Emit(EEventName.OnDangoBrawlFightingTimerInit);
		EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "DangoBrawlFightStart");
	}

	public TimerHandle? RegisterFightingTickCallback(TTimerAction callback, float delta)
	{
		return DangoBrawlTimerSystem.Forever(callback, delta, 1f, (Stat)null, (string)null, true);
	}

	public void UnregisterFightingTickCallback(TimerHandle? handle)
	{
		if (handle != null && DangoBrawlTimerSystem.Has(handle))
		{
			DangoBrawlTimerSystem.Remove(handle);
		}
	}

	private void OnTick(float deltaTime)
	{
		if (!IsPause && PauseViewCount <= 0)
		{
			TickFsm(deltaTime);
			TickEntity(deltaTime);
			DangoBrawlTimerSystem.Tick((double)deltaTime);
		}
	}

	private void TickFsm(float deltaTime)
	{
		BattleFsm?.Tick(deltaTime);
	}

	private void TickEntity(float deltaTime)
	{
		ActivityGameplayEntity? selfEntity = SelfEntity;
		if (selfEntity != null && selfEntity.NeedTick)
		{
			SelfEntity.Tick(deltaTime);
		}
		ActivityGameplayEntity? opponentEntity = OpponentEntity;
		if (opponentEntity != null && opponentEntity.NeedTick)
		{
			OpponentEntity.Tick(deltaTime);
		}
	}

	private void ClearTimerHandle()
	{
		if (TimerSystem.GameplayTimeInstance.Has(TimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	public void ClearTimerSystem()
	{
		ClearTimerHandle();
		DangoBrawlTimerSystem.Clear();
		FightingClock = null;
		DamageDALastPlayMs.Clear();
		HitFlashLastPlayMs.Clear();
	}

	public DangoBrawlBattleManager()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
	}
}
