using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Render.RuntimeBP.Interaction;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class SceneItemDollGrabMachineComponent : EntityComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSetDollActorEndlessMaterial_003Ed__141 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DollGrabMachineItem itemInfo;

		private USkeletalMeshComponent _003CskeletalMeshComponent_003E5__2;

		private Awaiter<UMaterialInterface?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<UMaterialInterface> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0105;
				}
				BP_DollActor_C? itemActor = itemInfo.ItemActor;
				UActorComponent obj = ((itemActor != null) ? ((AActor)itemActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass())) : null);
				_003CskeletalMeshComponent_003E5__2 = (USkeletalMeshComponent)(object)((obj is USkeletalMeshComponent) ? obj : null);
				if (_003CskeletalMeshComponent_003E5__2 != null)
				{
					Nullable config = ConfigDollGrabItemsCsvById.GetConfig(itemInfo.CategoryId, true);
					if (config.HasValue)
					{
						CustomPromise<UMaterialInterface?> customPromise = new CustomPromise<UMaterialInterface>();
						ResourceSystem instance = ResourceSystem.Instance;
						DollGrabItemsCsv value = config.Value;
						instance.LoadAsync<UMaterialInterface>(value.InfiniteModeMaterial, (Action<UMaterialInterface, string>)((UMaterialInterface? material, string _) =>
						{
							customPromise.SetResult(material);
						}), 100, "js_undefined");
						val = customPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UMaterialInterface>, _003CSetDollActorEndlessMaterial_003Ed__141>(ref val, ref this);
							return;
						}
						goto IL_0105;
					}
				}
				goto end_IL_0007;
				IL_0105:
				UMaterialInterface result = val.GetResult();
				int numMaterials = ((UPrimitiveComponent)_003CskeletalMeshComponent_003E5__2).GetNumMaterials();
				for (int num2 = 0; num2 < numMaterials; num2++)
				{
					((UPrimitiveComponent)_003CskeletalMeshComponent_003E5__2).SetMaterial(num2, result);
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CskeletalMeshComponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CskeletalMeshComponent_003E5__2 = null;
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

	private CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorComp;

	private SceneItemStateComponent? StateComp;

	private BaseTagComponent? TagComp;

	private DollGrabMachineComponent? Config;

	private AActor? ClawActor;

	private AActor? ClawRootCtrlActor;

	private AActor? ClawChainActor;

	private AActor? DropTriggerActor;

	private AActor? DollItemPoolActor;

	private readonly List<AActor> TeleportTriggerActorList = new List<AActor>();

	private readonly List<FVectorDouble> TeleportTargetLocationList = new List<FVectorDouble>();

	private readonly List<BP_DollGrabMahcineConveyorBelt_C> ConveyorBeltActorList = new List<BP_DollGrabMahcineConveyorBelt_C>();

	private BP_ConveyorBelt_C? ConveyorBeltMeshBpActor;

	private BP_CenterDissolvePosition_C? DissolveActor;

	private readonly List<AActor> BoundaryTriggerActorList = new List<AActor>();

	private AActor? RoofActor;

	private List<AActor> LightActorGroup = new List<AActor>();

	private DgmClawStateController? ClawStateController;

	private readonly DollGrabMachineClawDirection ClawMoveDirectionInternal = new DollGrabMachineClawDirection();

	private bool NeedInitClawStateController;

	private Dictionary<int, DollGrabMachineItem> DollItemMap = new Dictionary<int, DollGrabMachineItem>();

	private List<int> GrabbedItemList = new List<int>();

	private List<AActor> GrabbingActorList = new List<AActor>();

	private int LeaveDollCountInternal;

	private readonly Dictionary<int, int> CurrentDropItemListInternal = new Dictionary<int, int>();

	private bool IsActiveInternal;

	private bool IsPauseInternal;

	private bool IsCacheCheckTouchAction;

	private string? AkEvent;

	private int AkEventHandle = -1;

	private Nullable GrabEffectTransform;

	private float ItemRotationDamping;

	private float ItemMoveDamping;

	private AKuroLevelSequenceActor? LightGroupSequenceActor;

	private DollGrabMachineItem? MainDollActorItem;

	private TimerHandle? DissolveStartTimer;

	private TimerHandle? DissolveCloseTimer;

	private float DissolvePerSecond;

	private float DissolveProgress;

	private float DissolveRadius;

	private bool IsEndlessModeInternal;

	private readonly Dictionary<AActor, FVectorDouble> EndlessSpawnPoints = new Dictionary<AActor, FVectorDouble>();

	private readonly List<AActor> EndlessAvailableSpawnPoints = new List<AActor>();

	private readonly Dictionary<AActor, HashSet<AActor>> EndlessAvailableSpawnPointsMap = new Dictionary<AActor, HashSet<AActor>>();

	private readonly Dictionary<int, DollGrabMachineItem> EndlessIdleItemPool = new Dictionary<int, DollGrabMachineItem>();

	private readonly List<int> EndlessIdleItemIdList = new List<int>();

	private bool IsDropRefreshTime;

	private List<DollGrabMachineItem> PendingDropItemInfoList = new List<DollGrabMachineItem>();

	private UCurveFloat? RefreshIntervalCurve;

	private float EndlessElapsedTime;

	private TimerHandle? EndlessDropTimer;

	private IDollGrabInfiniteRewardData? EndlessRewardDataInternal;

	private readonly Dictionary<float, EndlessAudioStateInfo> EndlessAudioDataInternal = new Dictionary<float, EndlessAudioStateInfo>();

	private int ConveyorBeltEventHandle = -1;

	private int RoofDissolveEventHandle = -1;

	public float TimeLimit
	{
		get
		{
			DollGrabMachineComponent? config = Config;
			if (config == null)
			{
				return 0f;
			}
			return config.TimeLimit;
		}
	}

	public FTransformDouble ActorTransform
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ActorComp.ActorTransform;
		}
	}

	public bool IsEndlessMode => IsEndlessModeInternal;

	public int LeaveDollCount => LeaveDollCountInternal;

	public List<IGrabItemData> CurrentDropItemList
	{
		get
		{
			List<IGrabItemData> list = new List<IGrabItemData>();
			foreach (var (itemId, count) in CurrentDropItemListInternal)
			{
				list.Add(new GrabItemData
				{
					ItemId = itemId,
					Count = count
				});
			}
			return list;
		}
	}

	public float PlayCost
	{
		get
		{
			DollGrabMachineComponent? config = Config;
			return ((config != null) ? config.PlayCost : ((float?)null)).GetValueOrDefault();
		}
	}

	public bool IsMachineActive => IsActiveInternal;

	public bool IsMachinePause => IsPauseInternal;

	public IDollGrabInfiniteRewardData? EndlessRewardData => EndlessRewardDataInternal;

	public BP_DollActor_C? MainDollActor => MainDollActorItem?.ItemActor;

	public int ConditionId
	{
		get
		{
			DollGrabMachineComponent? config = Config;
			int? num;
			if (config == null)
			{
				num = null;
			}
			else
			{
				IDollGrabInfiniteModeData infiniteModeData = config.InfiniteModeData;
				num = ((infiniteModeData != null) ? infiniteModeData.UnlockConditionGroupId : ((int?)null));
			}
			int? num2 = num;
			return num2.GetValueOrDefault();
		}
	}

	public IDollGrabInfiniteShowCaseRewardData? CurrentScoreRewardData
	{
		get
		{
			DollGrabMachineComponent? config = Config;
			object obj;
			if (config == null)
			{
				obj = null;
			}
			else
			{
				IDollGrabInfiniteModeData infiniteModeData = config.InfiniteModeData;
				obj = ((infiniteModeData != null) ? infiniteModeData.ScoreReward : null);
			}
			IDollGrabInfiniteScoreReward val = (IDollGrabInfiniteScoreReward)obj;
			if (val == null)
			{
				return null;
			}
			int num = EndlessRewardData?.CurrentAccumulatedScore ?? 0;
			return new DollGrabInfiniteShowCaseRewardData
			{
				DropId = val.RewardId,
				GetRewardIndex = ((val.TargetScore <= num) ? 1 : 0),
				NextRewardIndex = 1
			};
		}
	}

	public bool HasGrabbingActor => GrabbingActorList.Count > 0;

	public DgmClawBaseMoveState ClawState => ClawStateController?.CurrentState;

	public DollGrabMachineClawDirection ClawMoveDirection
	{
		get
		{
			return ClawMoveDirectionInternal;
		}
		set
		{
			ClawMoveDirectionInternal.X = value.X;
			ClawMoveDirectionInternal.Y = value.Y;
		}
	}

	public AKuroLevelSequenceActor? ClawAnimSeqActor => ClawStateController?.ClawAnimSeqActor;

	public EDollGrabMachineClawState? LastClawState => ClawStateController?.LastState;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemDollGrabMachineComponent>();
		DollGrabMachineComponent val = (DollGrabMachineComponent)((param is DollGrabMachineComponent) ? param : null);
		if (val == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 组件配置缺失", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		Config = val;
		IsEndlessModeInternal = val.InfiniteModeData != null;
		if (!string.IsNullOrEmpty(val.AkEvent))
		{
			AkEvent = val.AkEvent.Split(".")[^1];
		}
		OnInitEndlessModeData();
		DissolveRadius = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.溶解半径 ?? 0f;
		if (DissolveRadius > 0f)
		{
			DissolvePerSecond = DissolveRadius / (DollGrabModel.Instance.DollGrabMachineGlobalConfig?.溶解时长 ?? 0f) / 1000f;
		}
		ItemRotationDamping = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.旋转阻尼 ?? 0f;
		ItemMoveDamping = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.平移阻尼 ?? 0f;
		return true;
	}

	private void OnInitEndlessModeData()
	{
		if (!IsEndlessModeInternal)
		{
			return;
		}
		if (Config.InfiniteModeData.RefreshIntervalCurve != "")
		{
			ResourceSystem.Instance.LoadAsync<UCurveFloat>(Config.InfiniteModeData.RefreshIntervalCurve, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
			{
				if (curve == null)
				{
					Log instance = Log.Instance;
					IDollGrabInfiniteModeData infiniteModeData = Config.InfiniteModeData;
					(string, object) reference = ("CurvePath", ((infiniteModeData != null) ? infiniteModeData.RefreshIntervalCurve : null) ?? "NoPath");
					instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp][无尽模式] 无尽关曲线加载失败", new ReadOnlySpan<(string, object)>(in reference));
				}
				else
				{
					RefreshIntervalCurve = curve;
				}
			}), 100, "js_undefined");
		}
		if (Config.InfiniteModeData.StandbyItemPool.Count > 0)
		{
			foreach (IDollGrabStandbyPoolItem item in Config.InfiniteModeData.StandbyItemPool)
			{
				EndlessIdleItemIdList.Add(item.UniqueId);
				DollGrabMachineItem value = new DollGrabMachineItem(item.UniqueId, item.ItemId, null, null, null);
				EndlessIdleItemPool[item.UniqueId] = value;
			}
		}
		IDollGrabInfiniteScoreReward scoreReward = Config.InfiniteModeData.ScoreReward;
		if (scoreReward != null)
		{
			DollGrabInfiniteRewardData dollGrabInfiniteRewardData = new DollGrabInfiniteRewardData
			{
				DropId = scoreReward.RewardId,
				CurrentScore = 0,
				TargetAccumulatedScore = scoreReward.TargetScore
			};
			DollGrabMachineComponentPb? dollGrabMachineInfo = CreatureDataComp.DollGrabMachineInfo;
			dollGrabInfiniteRewardData.CurrentAccumulatedScore = ((dollGrabMachineInfo != null) ? dollGrabMachineInfo.AccumulatedScore : 0);
			dollGrabInfiniteRewardData.IsFinalReward = false;
			DollGrabMachineComponentPb? dollGrabMachineInfo2 = CreatureDataComp.DollGrabMachineInfo;
			dollGrabInfiniteRewardData.HighestScore = ((dollGrabMachineInfo2 != null) ? dollGrabMachineInfo2.HighScore : 0);
			dollGrabInfiniteRewardData.IsFirstGetReward = false;
			EndlessRewardDataInternal = dollGrabInfiniteRewardData;
			EndlessRewardDataInternal.IsFinalReward = EndlessRewardDataInternal.CurrentAccumulatedScore >= EndlessRewardDataInternal.TargetAccumulatedScore;
		}
		List<IDollGrabInfiniteStageConfig> stageConfigs = Config.InfiniteModeData.StageConfigs;
		if (stageConfigs == null)
		{
			return;
		}
		foreach (IDollGrabInfiniteStageConfig item2 in stageConfigs)
		{
			if (item2.AudioState != null)
			{
				EndlessAudioStateInfo value2 = new EndlessAudioStateInfo(item2.Duration, item2.AudioState);
				EndlessAudioDataInternal[item2.Duration] = value2;
			}
		}
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] Actor组件缺失", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		StateComp = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		if (StateComp == null)
		{
			Log instance2 = Log.Instance;
			(string, object) reference2 = ("PbDataId", CreatureDataComp?.GetPbDataId());
			instance2.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] State组件缺失", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		DollGrabMachineController.Instance.RegisterDollGrabMachine(this);
		if (!EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange))
		{
			EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange);
		}
		return true;
	}

	protected override void OnActivate()
	{
		if (!ActorComp.GetIsSceneInteractionLoadCompleted())
		{
			EventSystem.Instance.OnceWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneInteractionShowCompleted, new Action(OnSceneInteractionLoadCompleted));
		}
		else
		{
			OnSceneInteractionLoadCompleted();
		}
	}

	protected override bool OnEnd()
	{
		ClawStateController?.Dispose();
		ClawStateController = null;
		DollItemMap.Clear();
		GrabbedItemList.Clear();
		GrabbingActorList.Clear();
		IsActiveInternal = false;
		DollGrabMachineController.Instance.UnregisterDollGrabMachine(this);
		LightActorGroup = new List<AActor>();
		GrabEffectTransform = null;
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange))
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange);
		}
		if (EndlessDropTimer != null)
		{
			TimerSystem.Instance.Remove(EndlessDropTimer);
			EndlessDropTimer = null;
		}
		if (DissolveStartTimer != null)
		{
			TimerSystem.Instance.Remove(DissolveStartTimer);
			DissolveStartTimer = null;
		}
		if (DissolveCloseTimer != null)
		{
			TimerSystem.Instance.Remove(DissolveCloseTimer);
			DissolveCloseTimer = null;
		}
		return true;
	}

	private void OnStateChange(int stateId, bool isReady)
	{
		CheckSceneItemState();
	}

	public void ExecuteTick(float deltaTime)
	{
		if (!IsActiveInternal)
		{
			DgmClawStateController? clawStateController = ClawStateController;
			if (clawStateController != null && clawStateController.CurrentState?.ClawState == EDollGrabMachineClawState.Idle)
			{
				DisableTick();
				goto IL_0072;
			}
		}
		ClawStateController?.CurrentState?.Update(deltaTime);
		goto IL_0072;
		IL_0072:
		if (IsEndlessModeInternal && IsActiveInternal)
		{
			EndlessElapsedTime += deltaTime;
		}
	}

	private bool IsTickEnabled()
	{
		return DollGrabMachineController.Instance.CheckRegisterTick(this);
	}

	private void EnableTick()
	{
		if (!IsTickEnabled())
		{
			DollGrabMachineController.Instance.RegisterTick(this);
		}
	}

	private void DisableTick()
	{
		if (IsTickEnabled())
		{
			DollGrabMachineController.Instance.UnregisterTick(this);
		}
	}

	private void OnSceneInteractionLoadCompleted()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		InitDropTriggerActor();
		AActor referenceActor = ActorComp.GetReferenceActor("ItemsPool");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有娃娃物品池Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DollItemPoolActor = referenceActor;
		}
		AActor referenceActor2 = ActorComp.GetReferenceActor("ConveyBelt");
		if (referenceActor2 == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有履带Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			TArray<AActor> val = new TArray<AActor>();
			referenceActor2.GetAttachedActors(ref val, true);
			Enumerator<AActor> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					AActor current = enumerator.Current;
					if (current is BP_DollGrabMahcineConveyorBelt_C bP_DollGrabMahcineConveyorBelt_C)
					{
						ConveyorBeltActorList.Add(bP_DollGrabMahcineConveyorBelt_C);
						((AKuroSplineConveyorBelt)bP_DollGrabMahcineConveyorBelt_C).ConveyorSpeed = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.履带移动速度 ?? 0f;
						((AKuroSplineConveyorBelt)bP_DollGrabMahcineConveyorBelt_C).ConveyorAdsorbDistance = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.履带吸附距离 ?? 0f;
						((AKuroSplineConveyorBelt)bP_DollGrabMahcineConveyorBelt_C).ConveyorAdsorbSpeed = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.履带吸附速度 ?? 0f;
						((AKuroSplineConveyorBelt)bP_DollGrabMahcineConveyorBelt_C).SetConveyorTriggerZScale(DollGrabModel.Instance.DollGrabMachineGlobalConfig?.履带TriggerZ轴缩放值 ?? 0f);
						UActorComponent componentByClass = current.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
						UStaticMeshComponent val2 = (UStaticMeshComponent)(object)((componentByClass is UStaticMeshComponent) ? componentByClass : null);
						if (val2 != null)
						{
							((UPrimitiveComponent)val2).SetCollisionResponseToAllChannels((ECollisionResponse)0);
							((UPrimitiveComponent)val2).SetCollisionResponseToChannel((ECollisionChannel)5, (ECollisionResponse)1);
						}
					}
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		AActor referenceActor3 = ActorComp.GetReferenceActor("ConveyBeltCtrl");
		if (referenceActor3 == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有履带MeshBp", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ConveyorBeltMeshBpActor = referenceActor3 as BP_ConveyorBelt_C;
			ConveyorBeltMeshBpActor.RunningSpeed = 0f;
		}
		AActor referenceActor4 = ActorComp.GetReferenceActor("CenterDissolve");
		if (referenceActor4 == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有溶解Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			DissolveActor = referenceActor4 as BP_CenterDissolvePosition_C;
		}
		AActor referenceActor5 = ActorComp.GetReferenceActor("BoundaryTriggerGroup");
		if (referenceActor5 == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有包围盒Actor组", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			TArray<AActor> val3 = new TArray<AActor>();
			referenceActor5.GetAttachedActors(ref val3, true);
			int num = val3.Num();
			for (int i = 0; i < num; i++)
			{
				AActor val4 = val3.Get(i);
				val4.SetActorEnableCollision(false);
				BoundaryTriggerActorList.Add(val4);
			}
		}
		InitClawActor();
		InitDollItem();
		InitTeleportTriggerActor();
		if (IsEndlessModeInternal)
		{
			InitEndlessSpawnPoints();
		}
		InitLightGroup();
		CheckSceneItemState();
	}

	private void InitDropTriggerActor()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		AActor referenceActor = ActorComp.GetReferenceActor("DropTriggerBox");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有投入口Actor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DropTriggerActor = referenceActor;
		FVectorDouble val = referenceActor.D_K2_GetActorLocation();
		FTransformDouble value = new FTransformDouble();
		FVectorDouble val2 = new FVectorDouble(val.X, val.Y, val.Z);
		Nullable val3 = DollGrabModel.Instance.DollGrabMachineGlobalConfig?.投出口特效偏移位置;
		FTransformDouble actorTransform;
		FQuat rotation;
		if (val3.HasValue)
		{
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			actorTransform = ActorTransform;
			rotation = actorTransform.GetRotation();
			FVector value2 = val3.Value;
			FVector val4 = rotation.RotateVector(ref value2);
			commonTempVector.FromUeVector(ref val4);
			val2.X += MathUtils.Instance.CommonTempVector.X;
			val2.Y += MathUtils.Instance.CommonTempVector.Y;
			val2.Z += MathUtils.Instance.CommonTempVector.Z;
		}
		value.SetLocation(ref val2);
		actorTransform = ActorTransform;
		rotation = actorTransform.GetRotation();
		value.SetRotation(ref rotation);
		GrabEffectTransform = value;
	}

	private void InitLightGroup()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		AActor referenceActor = ActorComp.GetReferenceActor("Lights");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有灯光组Actor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		referenceActor.GetAttachedActors(ref val, true);
		for (int i = 0; i < val.Num(); i++)
		{
			AActor item = val.Get(i);
			LightActorGroup.Add(item);
		}
		AKuroLevelSequenceActor val2 = ActorSystem.Instance.Get<AKuroLevelSequenceActor>(AKuroLevelSequenceActor.StaticClass(), ActorComp.ActorTransform, (AActor)null, false);
		if (val2 != null)
		{
			LightGroupSequenceActor = val2;
			SwitchLightGroup(EDollGrabMachineLightGroupState.Normal);
		}
	}

	private void InitTeleportTriggerActor()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		AActor referenceActor = ActorComp.GetReferenceActor("RecycleGroup");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有传送门Actor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		referenceActor.GetAttachedActors(ref val, true);
		Enumerator<AActor> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AActor current = enumerator.Current;
				TArray<AActor> val2 = new TArray<AActor>();
				current.GetAttachedActors(ref val2, true);
				if (val2.Count != 2)
				{
					Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体传送门Actor组包含的Actor数量不正确", default(ReadOnlySpan<(string, object)>));
					continue;
				}
				Enumerator<AActor> enumerator2 = val2.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						AActor current2 = enumerator2.Current;
						if (current2 is ATriggerBox)
						{
							TeleportTriggerActorList.Add(current2);
						}
						else
						{
							TeleportTargetLocationList.Add(current2.D_K2_GetActorLocation());
						}
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void InitClawActor()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		AActor referenceActor = ActorComp.GetReferenceActor("Claw");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体抓钩Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ClawActor = referenceActor;
		}
		AActor referenceActor2 = ActorComp.GetReferenceActor("ClawCtrl");
		if (referenceActor2 == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有钩爪根节点Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ClawRootCtrlActor = referenceActor2;
		}
		AActor referenceActor3 = ActorComp.GetReferenceActor("Chain");
		if (referenceActor3 == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有钩爪锁链Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ClawChainActor = referenceActor3;
		}
		ClawStateController = new DgmClawStateController(this, ClawActor, ClawRootCtrlActor, ClawChainActor, ActorComp.ActorTransform);
		if (DollGrabModel.Instance.DollGrabClawSequence != null)
		{
			ClawStateController.Init();
		}
		else
		{
			NeedInitClawStateController = true;
		}
		AActor referenceActor4 = ActorComp.GetReferenceActor("Roof");
		if (referenceActor4 == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃机实体没有屋顶Actor", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			RoofActor = referenceActor4;
		}
	}

	public void OnClawSequenceLoaded()
	{
		if (NeedInitClawStateController && ClawStateController != null)
		{
			ClawStateController.Init();
		}
		NeedInitClawStateController = false;
	}

	private void CheckSceneItemState()
	{
		if (StateComp != null && StateComp.State == SceneItemStateComponent.ESceneItemState.Completed)
		{
			SwitchLightGroup(EDollGrabMachineLightGroupState.Complete);
			foreach (DollGrabMachineItem value in DollItemMap.Values)
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			}
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]))
			{
				TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]);
			}
		}
		else if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]))
		{
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]);
		}
	}

	public void OnStartDollGrabMachine()
	{
		if (DropTriggerActor != null)
		{
			DropTriggerActor.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnDropTriggerActorBeginOverlap);
		}
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (!GrabbedItemList.Contains(value.ItemId))
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: true, togglePhysics: true, toggleIdleAnim: true);
			}
		}
		DgmClawStateController? clawStateController = ClawStateController;
		if (clawStateController != null)
		{
			DgmClawBaseMoveState? currentState = clawStateController.CurrentState;
			if (currentState != null)
			{
				_ = currentState.ClawState;
				if (0 == 0)
				{
					goto IL_00ae;
				}
			}
		}
		ClawStateController?.SetTargetState(EDollGrabMachineClawState.Idle);
		goto IL_00ae;
		IL_00ae:
		IsActiveInternal = true;
		EnableTick();
		foreach (AActor teleportTriggerActor in TeleportTriggerActorList)
		{
			teleportTriggerActor.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnTeleportTriggerActorBeginOverlap);
		}
		foreach (AActor boundaryTriggerActor in BoundaryTriggerActorList)
		{
			boundaryTriggerActor.SetActorEnableCollision(true);
			boundaryTriggerActor.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnBoundaryTriggerActorBeginOverlap);
		}
		EnableConveyorBelt(enable: true);
		StartGameplayAudio();
		AudioSystem.Instance.SetState("ui_music_3_5_wawaji", "stage1", true);
		if (IsEndlessModeInternal)
		{
			StartEndlessDropTimer();
			EndlessRewardDataInternal.CurrentScore = 0;
			foreach (AActor endlessAvailableSpawnPoint in EndlessAvailableSpawnPoints)
			{
				endlessAvailableSpawnPoint.SetActorEnableCollision(true);
				endlessAvailableSpawnPoint.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnEndlessSpawnPointActorBeginOverlap);
				endlessAvailableSpawnPoint.OnActorEndOverlap.Add((Action<AActor, AActor>)OnEndlessSpawnPointActorEndOverlap);
			}
			StartEndlessAudioState();
		}
		if (RoofActor != null)
		{
			RoofActor.SetActorEnableCollision(false);
		}
		SwitchLightGroup(EDollGrabMachineLightGroupState.Playing);
		CurrentDropItemListInternal.Clear();
	}

	public void OnStopDollGrabMachine(DollGrabStopResponse response)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMachineActive)
		{
			return;
		}
		if (DropTriggerActor != null)
		{
			DropTriggerActor.OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnDropTriggerActorBeginOverlap);
		}
		bool flag = LeaveDollCount == 0;
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (GrabbedItemList.Contains(value.ItemId))
			{
				if (value.AddTime.HasValue && value.AddTime > 0f)
				{
					GrabbedItemList.Remove(value.ItemId);
				}
			}
			else if (value.ItemActor != null)
			{
				ToggleEnableDollItemActor(value.ItemActor, !flag, togglePhysics: false, toggleIdleAnim: false);
				FHitResult val = null;
				if (value.OriginLocation != null)
				{
					BP_DollActor_C? itemActor = value.ItemActor;
					FTransformDouble actorTransform = ActorComp.ActorTransform;
					FVectorDouble val2 = value.OriginLocation.ToUeVector(false);
					((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val2), false, ref val, true);
				}
				if (value.OriginRotation != null)
				{
					((AActor)value.ItemActor).K2_SetActorRotation(value.OriginRotation.ToUeRotator(), false);
				}
			}
		}
		StopClawTriggerOverlap();
		IsActiveInternal = false;
		IsPauseInternal = false;
		IsCacheCheckTouchAction = false;
		if (LeaveDollCount == 0)
		{
			SwitchLightGroup(EDollGrabMachineLightGroupState.Complete);
		}
		else
		{
			SwitchLightGroup(EDollGrabMachineLightGroupState.BeforePlay);
		}
		foreach (AActor teleportTriggerActor in TeleportTriggerActorList)
		{
			teleportTriggerActor.OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnTeleportTriggerActorBeginOverlap);
		}
		foreach (AActor boundaryTriggerActor in BoundaryTriggerActorList)
		{
			boundaryTriggerActor.SetActorEnableCollision(false);
			boundaryTriggerActor.OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnBoundaryTriggerActorBeginOverlap);
		}
		EnableConveyorBelt(enable: false);
		if (AkEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(AkEventHandle, (EAudioActionType)0, (Nullable)null);
			AkEventHandle = -1;
		}
		ClawMoveDirectionInternal.X = 0f;
		ClawMoveDirectionInternal.Y = 0f;
		if (IsEndlessModeInternal)
		{
			if (EndlessDropTimer != null)
			{
				EndlessDropTimer.Remove();
			}
			EndlessDropTimer = null;
			EndlessElapsedTime = 0f;
			PendingDropItemInfoList.Clear();
			IsDropRefreshTime = false;
			ResetEndlessRewardData(response);
			foreach (AActor endlessAvailableSpawnPoint in EndlessAvailableSpawnPoints)
			{
				endlessAvailableSpawnPoint.SetActorEnableCollision(false);
				endlessAvailableSpawnPoint.OnActorBeginOverlap.Remove((Action<AActor, AActor>)OnEndlessSpawnPointActorBeginOverlap);
				endlessAvailableSpawnPoint.OnActorEndOverlap.Remove((Action<AActor, AActor>)OnEndlessSpawnPointActorEndOverlap);
				EndlessAvailableSpawnPointsMap[endlessAvailableSpawnPoint].Clear();
			}
			RevertEndlessStartItem();
			StopEndlessAudioState();
		}
		if (RoofActor != null)
		{
			RoofActor.SetActorEnableCollision(true);
		}
		GrabbingActorList.Clear();
		ClawStateController?.SetTargetState(EDollGrabMachineClawState.Reset);
	}

	public void ChangeClawState(EDollGrabMachineClawState newState)
	{
		ClawStateController?.SetTargetState(newState);
	}

	public void StartClawTriggerOverlap()
	{
		if (ClawActor != null)
		{
			if (!((FSparseDelegate)ClawActor.OnActorBeginOverlap).IsBound())
			{
				ClawActor.OnActorBeginOverlap.Add((Action<AActor, AActor>)OnClawTriggerActorBeginOverlap);
			}
			if (!((FSparseDelegate)ClawActor.OnActorEndOverlap).IsBound())
			{
				ClawActor.OnActorEndOverlap.Add((Action<AActor, AActor>)OnClawTriggerActorEndOverlap);
			}
		}
	}

	public void StopClawTriggerOverlap()
	{
		if (ClawActor != null)
		{
			((FSparseDelegate)ClawActor.OnActorBeginOverlap).Clear();
			((FSparseDelegate)ClawActor.OnActorEndOverlap).Clear();
		}
	}

	private void OnClawTriggerActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null && IsMachineActive && otherActor is BP_DollActor_C bP_DollActor_C)
		{
			DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
			if (value != null)
			{
				GrabbingActorList.Add((AActor)(object)bP_DollActor_C);
				EventSystem.Instance.Emit(EEventName.OnDollGrabMachineGrabbingActorChanged, HasGrabbingActor);
			}
		}
	}

	private void OnClawTriggerActorEndOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null)
		{
			GrabbingActorList.Remove(otherActor);
			(otherActor as BP_DollActor_C)?.TogglePlayIdleAnim(toggle: true);
			EventSystem.Instance.Emit(EEventName.OnDollGrabMachineGrabbingActorChanged, HasGrabbingActor);
		}
	}

	public void CheckTouchGetItemInClawTrigger()
	{
		if (!IsMachineActive)
		{
			if (IsPauseInternal)
			{
				IsCacheCheckTouchAction = true;
			}
			return;
		}
		List<DollGrabMachineItem> list = new List<DollGrabMachineItem>();
		foreach (AActor grabbingActor in GrabbingActorList)
		{
			if (!(grabbingActor is BP_DollActor_C bP_DollActor_C))
			{
				continue;
			}
			DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
			if (value != null)
			{
				if (value.IsTouchGet)
				{
					list.Add(value);
				}
				bP_DollActor_C.TogglePlayGrabAnim(Enable: true, 1f);
			}
		}
		foreach (DollGrabMachineItem item in list)
		{
			ToggleEnableDollItemActor(item.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			NotifyDollGrabRequest(item, isTimeBall: true);
		}
	}

	private void InitDollItem()
	{
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		if (DollItemPoolActor == null || Config == null || Config.Items.Count == 0)
		{
			return;
		}
		LeaveDollCountInternal = 0;
		bool flag = StateComp != null && StateComp.State == SceneItemStateComponent.ESceneItemState.Completed;
		TArray<AActor> val = new TArray<AActor>();
		DollItemPoolActor.GetAttachedActors(ref val, true);
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			if (!(val.Get(i) is BP_DollActor_C bP_DollActor_C))
			{
				continue;
			}
			int? num2 = null;
			foreach (IDollGrabItem item in Config.Items)
			{
				if (item.Id == bP_DollActor_C.Id)
				{
					num2 = item.ItemId;
					break;
				}
			}
			if (!num2.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				buffer[1] = ("ItemId", bP_DollActor_C.Id);
				buffer[2] = ("CategoryId", num2);
				instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 娃娃实体物品配置缺失", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			Vector commonTempVector = MathUtils.Instance.CommonTempVector;
			FTransformDouble actorTransform = ActorComp.ActorTransform;
			FVectorDouble val2 = ((AActor)bP_DollActor_C).D_K2_GetActorLocation();
			FVectorDouble val3 = actorTransform.InverseTransformPosition(ref val2);
			commonTempVector.FromUeVector(ref val3);
			Rotator commonTempRotator = MathUtils.Instance.CommonTempRotator;
			FRotator val4 = ((AActor)bP_DollActor_C).K2_GetActorRotation();
			commonTempRotator.FromUeRotator(ref val4);
			DollGrabMachineItem dollGrabMachineItem = new DollGrabMachineItem(bP_DollActor_C.Id, num2.Value, bP_DollActor_C, MathUtils.Instance.CommonTempVector, MathUtils.Instance.CommonTempRotator);
			DollItemMap[bP_DollActor_C.Id] = dollGrabMachineItem;
			if (CreatureDataComp.DollGrabMachineInfo != null && !CreatureDataComp.DollGrabMachineInfo.CanCapturedItems.Contains(bP_DollActor_C.Id) && !IsEndlessModeInternal)
			{
				ToggleEnableDollItemActor(bP_DollActor_C, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
				GrabbedItemList.Add(bP_DollActor_C.Id);
			}
			else if (!dollGrabMachineItem.AddTime.HasValue)
			{
				LeaveDollCountInternal++;
				ToggleEnableDollItemActor(bP_DollActor_C, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
			}
			else if (flag)
			{
				ToggleEnableDollItemActor(bP_DollActor_C, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			}
			bP_DollActor_C.SetPhysicsParameters(ItemRotationDamping, ItemMoveDamping);
			if (IsEndlessModeInternal)
			{
				dollGrabMachineItem.IsEndlessStartItem = true;
				UniTaskExtensions.Forget(SetDollActorEndlessMaterial(dollGrabMachineItem));
			}
			else if (!dollGrabMachineItem.AddTime.HasValue)
			{
				bP_DollActor_C.OnBeginPlay.Add(OnDollActorBeginPlay);
			}
		}
	}

	private void OnDropTriggerActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null && IsMachineActive && otherActor is BP_DollActor_C bP_DollActor_C)
		{
			DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
			if (value != null && !GrabbedItemList.Contains(bP_DollActor_C.Id) && !EndlessIdleItemIdList.Contains(bP_DollActor_C.Id))
			{
				ToggleEnableDollItemActor(bP_DollActor_C, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
				NotifyDollGrabRequest(value, value.IsTouchGet);
			}
		}
	}

	private void NotifyDollGrabRequest(DollGrabMachineItem itemInfo, bool isTimeBall = false)
	{
		if (isTimeBall)
		{
			DollGrabTimeBallRequest val = DollGrabTimeBallRequest.Create();
			val.EntityIncId = CreatureDataComp.GetCreatureDataId();
			val.ItemUniId = itemInfo.ItemId;
			if (!itemInfo.AddTime.HasValue || itemInfo.AddTime <= 0f)
			{
				return;
			}
			Net.Instance.Call((ERequestMessageId)15812, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Invalid comparison between Unknown and I4
				//IL_0059: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Invalid comparison between Unknown and I4
				//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_013f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0144: Unknown result type (might be due to invalid IL or missing references)
				//IL_0154: Unknown result type (might be due to invalid IL or missing references)
				//IL_0159: Unknown result type (might be due to invalid IL or missing references)
				//IL_015d: Unknown result type (might be due to invalid IL or missing references)
				//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
				DollGrabTimeBallResponse val3 = (DollGrabTimeBallResponse)msg;
				if (val3 != null)
				{
					if (GrabbingActorList.Contains((AActor)(object)itemInfo.ItemActor))
					{
						GrabbingActorList.Remove((AActor)(object)itemInfo.ItemActor);
					}
					ErrorCode errorCode = val3.ErrorCode;
					if ((int)errorCode != 0)
					{
						if ((int)errorCode != 3400006)
						{
							if ((int)errorCode == 3400017)
							{
								if (itemInfo.OriginLocation != null)
								{
									FHitResult val4 = null;
									BP_DollActor_C? itemActor = itemInfo.ItemActor;
									FTransformDouble actorTransform = ActorComp.ActorTransform;
									FVectorDouble val5 = itemInfo.OriginLocation.ToUeVector(false);
									((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val5), false, ref val4, true);
								}
								ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
								GrabbingActorList.Add((AActor)(object)itemInfo.ItemActor);
							}
							else
							{
								Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 抓取时间球请求失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val3.ErrorCode)));
							}
						}
						else
						{
							DollGrabMachineController.Instance.PreExitDollGrabMachine(EDollGrabMachineEndReason.TimeUp);
						}
					}
					else
					{
						EventSystem.Instance.Emit(EEventName.OnDollGrabMachineRemainingTimeAdd, itemInfo.AddTime.Value * 1000f);
						if (IsEndlessModeInternal)
						{
							OnEndlessDollGrabResponse(itemInfo, isTimeBall);
						}
						else
						{
							GrabbedItemList.Add(itemInfo.ItemId);
						}
						itemInfo.ItemActor.PlayGrabEffect(IsEndlessModeInternal, ((AActor)itemInfo.ItemActor).D_K2_GetActorLocation());
						itemInfo.ItemActor.PlayTimeEffect();
					}
				}
			}), 0);
			return;
		}
		DollGrabRequest val2 = DollGrabRequest.Create();
		val2.EntityIncId = CreatureDataComp.GetCreatureDataId();
		val2.ItemUniId = itemInfo.ItemId;
		Net.Instance.Call((ERequestMessageId)17827, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Invalid comparison between Unknown and I4
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			DollGrabResponse val3 = (DollGrabResponse)msg;
			if (val3 != null)
			{
				ErrorCode errorCode = val3.ErrorCode;
				if ((int)errorCode != 0)
				{
					if ((int)errorCode != 3400006)
					{
						if ((int)errorCode == 3400017)
						{
							if (itemInfo.OriginLocation != null)
							{
								FHitResult val4 = null;
								BP_DollActor_C? itemActor = itemInfo.ItemActor;
								FTransformDouble actorTransform = ActorComp.ActorTransform;
								FVectorDouble val5 = itemInfo.OriginLocation.ToUeVector(false);
								((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val5), false, ref val4, true);
							}
							ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
						}
						else
						{
							Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] 投入物品请求失败", new ReadOnlySpan<(string, object)>(("errorCode", (object)val3.ErrorCode)));
						}
					}
					else
					{
						DollGrabMachineController.Instance.PreExitDollGrabMachine(EDollGrabMachineEndReason.TimeUp);
					}
				}
				else
				{
					itemInfo.ItemActor.PlayGrabEffectByTransform(IsEndlessModeInternal, GrabEffectTransform.Value);
					if (IsEndlessModeInternal)
					{
						OnEndlessDollGrabResponse(itemInfo, isTimeBall);
					}
					else
					{
						GrabbedItemList.Add(itemInfo.ItemId);
						LeaveDollCountInternal--;
						List<IGrabItemData> list = new List<IGrabItemData>();
						foreach (DollGrabItemInfo grabItemInfo in val3.GrabItemInfos)
						{
							list.Add(new GrabItemData
							{
								ItemId = grabItemInfo.ItemId,
								Count = grabItemInfo.ItemCount
							});
							if (CurrentDropItemListInternal.ContainsKey(grabItemInfo.ItemId))
							{
								CurrentDropItemListInternal[grabItemInfo.ItemId] = CurrentDropItemListInternal[grabItemInfo.ItemId] + grabItemInfo.ItemCount;
							}
							else
							{
								CurrentDropItemListInternal[grabItemInfo.ItemId] = grabItemInfo.ItemCount;
							}
						}
						EventSystem.Instance.Emit(EEventName.OnDollGrabMachineGrabDoll, LeaveDollCountInternal, list);
						BP_DollActor_C? itemActor2 = itemInfo.ItemActor;
						if (itemActor2 != null && itemActor2.MainDoll)
						{
							MainDollActorItem = itemInfo;
						}
						if (LeaveDollCountInternal <= 0)
						{
							DollGrabMachineController.Instance.PreExitDollGrabMachine(EDollGrabMachineEndReason.GetAll);
						}
					}
				}
			}
		}), 0);
	}

	private void ToggleEnableDollItemActor(BP_DollActor_C dollActor, bool toggleVisibility, bool togglePhysics, bool toggleIdleAnim)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		dollActor.SetVisible(toggleVisibility, togglePhysics);
		if (!togglePhysics)
		{
			((AActor)dollActor).K2_AttachToActor(DollItemPoolActor, FName.op_Implicit((string)null), (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
		}
		if (toggleIdleAnim)
		{
			dollActor.TogglePlayIdleAnim(toggleIdleAnim);
		}
	}

	private void OnTeleportTriggerActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (overlappedActor == null || otherActor == null || !(otherActor is BP_DollActor_C bP_DollActor_C))
		{
			return;
		}
		DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
		if (value != null)
		{
			int num = TeleportTriggerActorList.IndexOf(overlappedActor);
			if (num != -1 && TeleportTargetLocationList.Count > num)
			{
				FHitResult val = null;
				((AActor)bP_DollActor_C).D_K2_SetActorLocation(TeleportTargetLocationList[num], false, ref val, true);
			}
		}
	}

	private void EnableConveyorBelt(bool enable)
	{
		if (ConveyorBeltActorList.Count == 0)
		{
			return;
		}
		foreach (BP_DollGrabMahcineConveyorBelt_C conveyorBeltActor in ConveyorBeltActorList)
		{
			((AKuroSplineConveyorBelt)conveyorBeltActor).ToggleEnableConveyorBelt(enable);
		}
		if (ConveyorBeltMeshBpActor != null)
		{
			ConveyorBeltMeshBpActor.RunningSpeed = (enable ? 1 : 0);
		}
		if (enable)
		{
			ConveyorBeltEventHandle = AudioSystem.Instance.PostEvent("play_nteract_crane_game_conveyor_belt_loop");
		}
		else if (ConveyorBeltEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(ConveyorBeltEventHandle, (EAudioActionType)0, (Nullable)null);
			ConveyorBeltEventHandle = -1;
		}
		DollGrabModel.Instance.ToggleCancelShadowCache(enable);
	}

	private void InitEndlessSpawnPoints()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		AActor referenceActor = ActorComp.GetReferenceActor("EndlessSpawnPoints");
		if (referenceActor == null)
		{
			Log.Instance.Error((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp][无尽模式] 娃娃机无尽关实体没有掉落生成点Actor", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TArray<AActor> val = new TArray<AActor>();
		referenceActor.GetAttachedActors(ref val, true);
		Enumerator<AActor> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AActor current = enumerator.Current;
				EndlessSpawnPoints[current] = current.D_K2_GetActorLocation();
				EndlessAvailableSpawnPoints.Add(current);
				EndlessAvailableSpawnPointsMap[current] = new HashSet<AActor>();
				current.SetActorEnableCollision(false);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void OnEndlessSpawnPointActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null && (ClawStateController.CheckActorInClawPart(otherActor) || otherActor is BP_DollActor_C) && EndlessAvailableSpawnPoints.Contains(overlappedActor))
		{
			EndlessAvailableSpawnPointsMap[overlappedActor].Add(otherActor);
			EndlessAvailableSpawnPoints.Remove(overlappedActor);
		}
	}

	private void OnEndlessSpawnPointActorEndOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		if (overlappedActor != null && otherActor != null)
		{
			if (ClawStateController.CheckActorInClawPart(otherActor) || otherActor is BP_DollActor_C)
			{
				EndlessAvailableSpawnPointsMap[overlappedActor].Remove(otherActor);
			}
			if (!EndlessAvailableSpawnPoints.Contains(overlappedActor) && EndlessAvailableSpawnPointsMap[overlappedActor].Count == 0)
			{
				EndlessAvailableSpawnPoints.Add(overlappedActor);
			}
		}
	}

	private void OnEndlessDollGrabResponse(DollGrabMachineItem itemInfo, bool isTimeBall)
	{
		if (itemInfo.EndlessScore > 0)
		{
			EndlessRewardData.CurrentScore += itemInfo.EndlessScore;
			EventSystem.Instance.Emit(EEventName.OnDollGrabMachineEndlessScoreChanged, EndlessRewardData.CurrentScore, itemInfo.EndlessScore);
		}
		int randomItem = MathUtils.Instance.GetRandomItem<int>((IReadOnlyList<int>)EndlessIdleItemIdList);
		EndlessIdleItemPool.TryGetValue(randomItem, out DollGrabMachineItem value);
		if (value != null)
		{
			if (IsDropRefreshTime)
			{
				SpawnEndlessDollItemActor(value);
				IsDropRefreshTime = false;
				StartEndlessDropTimer();
			}
			else
			{
				PendingDropItemInfoList.Add(value);
			}
			EndlessIdleItemPool.Remove(randomItem);
			EndlessIdleItemIdList.Remove(randomItem);
			EndlessIdleItemPool[itemInfo.ItemId] = itemInfo;
			EndlessIdleItemIdList.Add(itemInfo.ItemId);
			DollItemMap.Remove(itemInfo.ItemId);
			DollItemMap[randomItem] = value;
		}
	}

	private void SpawnEndlessDollItemActor(DollGrabMachineItem itemInfo)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		AActor randomItem = MathUtils.Instance.GetRandomItem<AActor>((IReadOnlyList<AActor>)EndlessAvailableSpawnPoints);
		if (randomItem == null || !EndlessSpawnPoints.TryGetValue(randomItem, out var value))
		{
			return;
		}
		FTransformDouble val = new FTransformDouble();
		val.SetLocation(ref value);
		if (itemInfo.ItemActor == null)
		{
			UClass val2 = ResourceSystem.Instance.Load<UClass>(itemInfo.ItemBpPath, "js_undefined");
			if (val2 == null || !(ActorSystem.Instance.Spawn(val2.ClassStackOnlyPtr, val, ActorComp.Owner) is BP_DollActor_C bP_DollActor_C) || !((UnrealObject)bP_DollActor_C).IsValid())
			{
				return;
			}
			itemInfo.ItemActor = bP_DollActor_C;
			bP_DollActor_C.Id = itemInfo.ItemId;
			((AActor)bP_DollActor_C).K2_AttachToActor(DollItemPoolActor, FName.op_Implicit((string)null), (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, false, true);
		}
		else
		{
			FHitResult val3 = null;
			((AActor)itemInfo.ItemActor).D_K2_SetActorLocation(value, false, ref val3, true);
		}
		itemInfo.ItemActor.PlaySpawnEffect();
		ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: true, toggleIdleAnim: true);
	}

	private void StartEndlessDropTimer()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if (EndlessDropTimer != null || RefreshIntervalCurve == null)
		{
			return;
		}
		float floatValue = RefreshIntervalCurve.GetFloatValue(EndlessElapsedTime * 0.001f);
		TTimerAction val = (float delta) =>
		{
			IsDropRefreshTime = true;
			EndlessDropTimer = null;
			if (PendingDropItemInfoList.Count > 0)
			{
				DollGrabMachineItem itemInfo = ListExtensions.Shift<DollGrabMachineItem>((IList<DollGrabMachineItem>)PendingDropItemInfoList);
				SpawnEndlessDollItemActor(itemInfo);
				IsDropRefreshTime = false;
				StartEndlessDropTimer();
			}
		};
		if (floatValue <= 0f)
		{
			val.Invoke(0f);
		}
		else
		{
			EndlessDropTimer = TimerSystem.Instance.Delay(val, floatValue * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void RevertEndlessStartItem()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEndlessModeInternal)
		{
			return;
		}
		FHitResult val = null;
		List<int> list = new List<int>();
		FTransformDouble actorTransform;
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (value.IsEndlessStartItem)
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
				if (value.OriginLocation != null)
				{
					BP_DollActor_C? itemActor = value.ItemActor;
					actorTransform = ActorComp.ActorTransform;
					FVectorDouble val2 = value.OriginLocation.ToUeVector(false);
					((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val2), false, ref val, true);
				}
				if (value.OriginRotation != null)
				{
					((AActor)value.ItemActor).K2_SetActorRotation(value.OriginRotation.ToUeRotator(), false);
				}
			}
			else
			{
				if (value.ItemActor != null)
				{
					ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
				}
				EndlessIdleItemPool[value.ItemId] = value;
				EndlessIdleItemIdList.Add(value.ItemId);
				list.Add(value.ItemId);
			}
		}
		foreach (int item in list)
		{
			DollItemMap.Remove(item);
		}
		list.Clear();
		foreach (DollGrabMachineItem value2 in EndlessIdleItemPool.Values)
		{
			if (value2.IsEndlessStartItem)
			{
				ToggleEnableDollItemActor(value2.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
				BP_DollActor_C? itemActor2 = value2.ItemActor;
				actorTransform = ActorComp.ActorTransform;
				FVectorDouble val2 = value2.OriginLocation.ToUeVector(false);
				((AActor)itemActor2).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val2), false, ref val, true);
				if (value2.OriginRotation != null)
				{
					((AActor)value2.ItemActor).K2_SetActorRotation(value2.OriginRotation.ToUeRotator(), false);
				}
				DollItemMap[value2.ItemId] = value2;
				EndlessIdleItemIdList.Remove(value2.ItemId);
				list.Add(value2.ItemId);
			}
		}
		foreach (int item2 in list)
		{
			EndlessIdleItemPool.Remove(item2);
		}
	}

	private void StartEndlessAudioState()
	{
		foreach (EndlessAudioStateInfo value in EndlessAudioDataInternal.Values)
		{
			value.StartAudio();
		}
	}

	private void StopEndlessAudioState()
	{
		foreach (EndlessAudioStateInfo value in EndlessAudioDataInternal.Values)
		{
			value.StopAudio();
		}
	}

	private void PauseEndlessAudioState()
	{
		foreach (EndlessAudioStateInfo value in EndlessAudioDataInternal.Values)
		{
			value.PauseAudio();
		}
		if (AkEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AkEventHandle, (EAudioActionType)1, (Nullable)null);
		}
	}

	private void ResumeEndlessAudioState()
	{
		foreach (EndlessAudioStateInfo value in EndlessAudioDataInternal.Values)
		{
			value.ResumeAudio();
		}
		if (AkEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(AkEventHandle, (EAudioActionType)2, (Nullable)null);
		}
	}

	private void StartGameplayAudio()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMachineActive || string.IsNullOrEmpty(AkEvent))
		{
			return;
		}
		if (AkEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(AkEventHandle, (EAudioActionType)0, (Nullable)null);
		}
		AkEventHandle = AudioSystem.Instance.PostEvent(AkEvent, ActorComp.Owner, (Nullable)new PostEventArgs
		{
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				if ((int)callbackType == 0 && IsMachineActive)
				{
					StartGameplayAudio();
				}
			}
		});
	}

	public void StartDissolve()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		if (DissolveActor == null || DissolveRadius <= 0f || DissolvePerSecond <= 0f || DissolveActor.DissolveRadius >= DissolveRadius || DissolveStartTimer != null)
		{
			return;
		}
		if (DissolveCloseTimer != null)
		{
			TimerSystem.Instance.Remove(DissolveCloseTimer);
			DissolveCloseTimer = null;
		}
		DissolveStartTimer = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			if (DissolveProgress >= DissolveRadius)
			{
				TimerSystem.Instance.Remove(DissolveStartTimer);
				DissolveStartTimer = null;
			}
			else
			{
				DissolveProgress += delta * DissolvePerSecond;
				DissolveProgress = Math.Min(DissolveProgress, DissolveRadius);
				DissolveActor.DissolveRadius = DissolveProgress;
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
		RoofDissolveEventHandle = AudioSystem.Instance.PostEvent("play_interact_crane_game_roof_melting");
		if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]))
		{
			TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]);
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]))
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]);
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		FormationDataController.Instance.AddPlayerTag(playerId, GameplayTagDefine.EGameplayTagId["系统.功能.休闲待机.禁用休闲待机"]);
		SwitchLightGroup(EDollGrabMachineLightGroupState.BeforePlay);
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (value.AddTime.HasValue && value.AddTime > 0f)
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
			}
		}
	}

	public void StopDissolve()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		if (DissolveActor == null || DissolveRadius <= 0f || DissolvePerSecond <= 0f || DissolveActor.DissolveRadius <= 0f || DissolveCloseTimer != null)
		{
			return;
		}
		if (DissolveStartTimer != null)
		{
			DissolveStartTimer.Remove();
			DissolveStartTimer = null;
		}
		DissolveCloseTimer = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
		{
			if (DissolveProgress <= 0f)
			{
				TimerSystem.Instance.Remove(DissolveCloseTimer);
				DissolveCloseTimer = null;
			}
			else
			{
				DissolveProgress -= delta * DissolvePerSecond;
				DissolveProgress = Math.Max(DissolveProgress, 0f);
				DissolveActor.DissolveRadius = DissolveProgress;
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
		if (RoofDissolveEventHandle > 0)
		{
			AudioSystem.Instance.ExecuteAction(RoofDissolveEventHandle, (EAudioActionType)0, (Nullable)null);
			RoofDissolveEventHandle = -1;
		}
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]))
		{
			TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.进行中"]);
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		FormationDataController.Instance.RemovePlayerTag(playerId, GameplayTagDefine.EGameplayTagId["系统.功能.休闲待机.禁用休闲待机"]);
		if (StateComp != null && StateComp.State != SceneItemStateComponent.ESceneItemState.Completed)
		{
			SwitchLightGroup(EDollGrabMachineLightGroupState.Normal);
			if (!TagComp.HasTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]))
			{
				TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.娃娃机.常态"]);
			}
		}
		foreach (DollGrabMachineItem value in DollItemMap.Values)
		{
			if (value.AddTime.HasValue && value.AddTime > 0f)
			{
				ToggleEnableDollItemActor(value.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			}
		}
	}

	public void PauseDollGrabMachine()
	{
		if (!IsActiveInternal)
		{
			return;
		}
		IsActiveInternal = false;
		IsPauseInternal = true;
		foreach (BP_DollGrabMahcineConveyorBelt_C conveyorBeltActor in ConveyorBeltActorList)
		{
			((AKuroSplineConveyorBelt)conveyorBeltActor).ToggleEnableConveyorBelt(false);
		}
		if (ConveyorBeltEventHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(ConveyorBeltEventHandle, (EAudioActionType)0, (Nullable)null);
			ConveyorBeltEventHandle = -1;
		}
		if (ClawStateController?.CurrentState != null)
		{
			ClawStateController.CurrentState.Pause();
		}
		foreach (DollGrabMachineItem itemInfo in DollItemMap.Values)
		{
			if (itemInfo.ItemActor != null && !GrabbedItemList.Contains(itemInfo.ItemId) && PendingDropItemInfoList.Find((DollGrabMachineItem item) => item.ItemId == itemInfo.ItemId) == null)
			{
				ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
			}
		}
		if (EndlessDropTimer != null && EndlessDropTimer.Valid())
		{
			EndlessDropTimer.Pause();
		}
		PauseEndlessAudioState();
	}

	public void ResumeDollGrabMachine()
	{
		IsActiveInternal = true;
		IsPauseInternal = false;
		foreach (BP_DollGrabMahcineConveyorBelt_C conveyorBeltActor in ConveyorBeltActorList)
		{
			((AKuroSplineConveyorBelt)conveyorBeltActor).ToggleEnableConveyorBelt(true);
		}
		if (ConveyorBeltEventHandle <= 0)
		{
			ConveyorBeltEventHandle = AudioSystem.Instance.PostEvent("play_nteract_crane_game_conveyor_belt_loop");
		}
		if (ClawStateController?.CurrentState != null)
		{
			ClawStateController.CurrentState.Resume();
		}
		foreach (DollGrabMachineItem itemInfo in DollItemMap.Values)
		{
			if (itemInfo.ItemActor != null && !GrabbedItemList.Contains(itemInfo.ItemId) && PendingDropItemInfoList.Find((DollGrabMachineItem item) => item.ItemId == itemInfo.ItemId) == null)
			{
				ToggleEnableDollItemActor(itemInfo.ItemActor, toggleVisibility: true, togglePhysics: true, toggleIdleAnim: true);
			}
		}
		if (IsCacheCheckTouchAction)
		{
			CheckTouchGetItemInClawTrigger();
			IsCacheCheckTouchAction = false;
		}
		if (EndlessDropTimer != null && EndlessDropTimer.Valid())
		{
			EndlessDropTimer.Resume();
		}
		ResumeEndlessAudioState();
	}

	private void OnBoundaryTriggerActorBeginOverlap(AActor? overlappedActor, AActor? otherActor)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (overlappedActor != null && otherActor != null && otherActor is BP_DollActor_C bP_DollActor_C)
		{
			DollItemMap.TryGetValue(bP_DollActor_C.Id, out DollGrabMachineItem value);
			if (value != null)
			{
				FTransformDouble actorTransform = ActorComp.ActorTransform;
				FVectorDouble val = value.OriginLocation.ToUeVector(false);
				FVectorDouble val2 = actorTransform.TransformPosition(ref val);
				val2.Z += 200.0;
				value.ItemActor.ResetPhysics();
				FHitResult val3 = null;
				((AActor)value.ItemActor).D_K2_SetActorLocation(val2, false, ref val3, true);
			}
		}
	}

	public void SwitchLightGroup(EDollGrabMachineLightGroupState state)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (!DollGrabModel.Instance.LightGroupSequenceMap.TryGetValue(state, out ULevelSequence value))
		{
			return;
		}
		ULevelSequencePlayer sequencePlayer = ((ALevelSequenceActor)LightGroupSequenceActor).SequencePlayer;
		if (sequencePlayer != null && ((UMovieSceneSequencePlayer)sequencePlayer).IsPlaying())
		{
			ULevelSequencePlayer sequencePlayer2 = ((ALevelSequenceActor)LightGroupSequenceActor).SequencePlayer;
			if (sequencePlayer2 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer2).Stop();
			}
		}
		TArray<AActor> val = new TArray<AActor>();
		((ALevelSequenceActor)LightGroupSequenceActor).SetSequence(value);
		foreach (AActor item in LightActorGroup)
		{
			val.Add(item);
			((ALevelSequenceActor)LightGroupSequenceActor).SetBindingByTag(item.Tags.Get(0), ref val, false, false);
			val.Empty(true);
		}
		ULevelSequencePlayer sequencePlayer3 = ((ALevelSequenceActor)LightGroupSequenceActor).SequencePlayer;
		if (sequencePlayer3 != null)
		{
			((UMovieSceneSequencePlayer)sequencePlayer3).Play();
		}
	}

	private void ResetEndlessRewardData(DollGrabStopResponse response)
	{
		EndlessRewardData.CurrentScore = response.SessionScore;
		EndlessRewardData.CurrentAccumulatedScore = response.AccumulatedScore;
		EndlessRewardData.HighestScore = response.HighScore;
		EndlessRewardData.IsFirstGetReward = false;
		if (EndlessRewardData.CurrentAccumulatedScore >= EndlessRewardData.TargetAccumulatedScore && !EndlessRewardData.IsFinalReward)
		{
			EndlessRewardData.IsFinalReward = true;
			EndlessRewardData.IsFirstGetReward = true;
		}
	}

	[AsyncStateMachine(typeof(_003CSetDollActorEndlessMaterial_003Ed__141))]
	private UniTask SetDollActorEndlessMaterial(DollGrabMachineItem itemInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSetDollActorEndlessMaterial_003Ed__141 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.itemInfo = itemInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSetDollActorEndlessMaterial_003Ed__141>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ToggleShowMainDollActor(bool toggle, bool canClear)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (MainDollActorItem != null)
		{
			if (toggle)
			{
				ToggleEnableDollItemActor(MainDollActorItem.ItemActor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
				MainDollActorItem.ItemActor.TogglePlayShow(Toggle: true, DollGrabModel.Instance.DollGrabMachineGlobalConfig?.展示动画播放速率 ?? 1f);
			}
			else
			{
				FHitResult val = null;
				BP_DollActor_C? itemActor = MainDollActorItem.ItemActor;
				FTransformDouble actorTransform = ActorComp.ActorTransform;
				FVectorDouble val2 = MainDollActorItem.OriginLocation.ToUeVector(false);
				((AActor)itemActor).D_K2_SetActorLocation(actorTransform.TransformPosition(ref val2), false, ref val, true);
				MainDollActorItem.ItemActor.TogglePlayShow(Toggle: false, 1f);
				ToggleEnableDollItemActor(MainDollActorItem.ItemActor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			}
			if (canClear)
			{
				MainDollActorItem = null;
			}
		}
	}

	private void OnDollActorBeginPlay(BP_DollActor_C? actor)
	{
		Log.Instance.Info((ELogModule)338, (ELogAuthor)94, "[DollGrabMachineComp] OnDollActorBeginPlay", default(ReadOnlySpan<(string, object)>));
		if (actor != null && !IsActiveInternal)
		{
			if (GrabbedItemList.Contains(actor.Id))
			{
				ToggleEnableDollItemActor(actor, toggleVisibility: false, togglePhysics: false, toggleIdleAnim: false);
			}
			else
			{
				ToggleEnableDollItemActor(actor, toggleVisibility: true, togglePhysics: false, toggleIdleAnim: false);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemDollGrabMachineComponent sceneItemDollGrabMachineComponent = (SceneItemDollGrabMachineComponent)(object)componentTemplate;
		if (sceneItemDollGrabMachineComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawActor == null)
		{
			ClawActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawActor), "ClawActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawRootCtrlActor == null)
		{
			ClawRootCtrlActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawRootCtrlActor), "ClawRootCtrlActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawChainActor == null)
		{
			ClawChainActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawChainActor), "ClawChainActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DropTriggerActor == null)
		{
			DropTriggerActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DropTriggerActor), "DropTriggerActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DollItemPoolActor == null)
		{
			DollItemPoolActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DollItemPoolActor), "DollItemPoolActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.TeleportTriggerActorList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TeleportTriggerActorList), "TeleportTriggerActorList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.TeleportTargetLocationList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TeleportTargetLocationList), "TeleportTargetLocationList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ConveyorBeltActorList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ConveyorBeltActorList), "ConveyorBeltActorList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ConveyorBeltMeshBpActor == null)
		{
			ConveyorBeltMeshBpActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ConveyorBeltMeshBpActor), "ConveyorBeltMeshBpActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DissolveActor == null)
		{
			DissolveActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DissolveActor), "DissolveActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.BoundaryTriggerActorList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BoundaryTriggerActorList), "BoundaryTriggerActorList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.RoofActor == null)
		{
			RoofActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoofActor), "RoofActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.LightActorGroup == null)
		{
			LightActorGroup = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LightActorGroup), "LightActorGroup"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawStateController == null)
		{
			ClawStateController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawStateController), "ClawStateController"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.ClawMoveDirectionInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ClawMoveDirectionInternal), "ClawMoveDirectionInternal"))
		{
			return false;
		}
		NeedInitClawStateController = sceneItemDollGrabMachineComponent.NeedInitClawStateController;
		if (sceneItemDollGrabMachineComponent.DollItemMap == null)
		{
			DollItemMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DollItemMap), "DollItemMap"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.GrabbedItemList == null)
		{
			GrabbedItemList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GrabbedItemList), "GrabbedItemList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.GrabbingActorList == null)
		{
			GrabbingActorList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GrabbingActorList), "GrabbingActorList"))
		{
			return false;
		}
		LeaveDollCountInternal = sceneItemDollGrabMachineComponent.LeaveDollCountInternal;
		if (sceneItemDollGrabMachineComponent.CurrentDropItemListInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentDropItemListInternal), "CurrentDropItemListInternal"))
		{
			return false;
		}
		IsActiveInternal = sceneItemDollGrabMachineComponent.IsActiveInternal;
		IsPauseInternal = sceneItemDollGrabMachineComponent.IsPauseInternal;
		IsCacheCheckTouchAction = sceneItemDollGrabMachineComponent.IsCacheCheckTouchAction;
		AkEvent = sceneItemDollGrabMachineComponent.AkEvent;
		AkEventHandle = sceneItemDollGrabMachineComponent.AkEventHandle;
		GrabEffectTransform = sceneItemDollGrabMachineComponent.GrabEffectTransform;
		ItemRotationDamping = sceneItemDollGrabMachineComponent.ItemRotationDamping;
		ItemMoveDamping = sceneItemDollGrabMachineComponent.ItemMoveDamping;
		if (sceneItemDollGrabMachineComponent.LightGroupSequenceActor == null)
		{
			LightGroupSequenceActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LightGroupSequenceActor), "LightGroupSequenceActor"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.MainDollActorItem == null)
		{
			MainDollActorItem = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainDollActorItem), "MainDollActorItem"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DissolveStartTimer == null)
		{
			DissolveStartTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DissolveStartTimer), "DissolveStartTimer"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.DissolveCloseTimer == null)
		{
			DissolveCloseTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DissolveCloseTimer), "DissolveCloseTimer"))
		{
			return false;
		}
		DissolvePerSecond = sceneItemDollGrabMachineComponent.DissolvePerSecond;
		DissolveProgress = sceneItemDollGrabMachineComponent.DissolveProgress;
		DissolveRadius = sceneItemDollGrabMachineComponent.DissolveRadius;
		IsEndlessModeInternal = sceneItemDollGrabMachineComponent.IsEndlessModeInternal;
		if (sceneItemDollGrabMachineComponent.EndlessSpawnPoints != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessSpawnPoints), "EndlessSpawnPoints"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessAvailableSpawnPoints != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessAvailableSpawnPoints), "EndlessAvailableSpawnPoints"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessAvailableSpawnPointsMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessAvailableSpawnPointsMap), "EndlessAvailableSpawnPointsMap"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessIdleItemPool != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessIdleItemPool), "EndlessIdleItemPool"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessIdleItemIdList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessIdleItemIdList), "EndlessIdleItemIdList"))
		{
			return false;
		}
		IsDropRefreshTime = sceneItemDollGrabMachineComponent.IsDropRefreshTime;
		if (sceneItemDollGrabMachineComponent.PendingDropItemInfoList == null)
		{
			PendingDropItemInfoList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PendingDropItemInfoList), "PendingDropItemInfoList"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.RefreshIntervalCurve == null)
		{
			RefreshIntervalCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RefreshIntervalCurve), "RefreshIntervalCurve"))
		{
			return false;
		}
		EndlessElapsedTime = sceneItemDollGrabMachineComponent.EndlessElapsedTime;
		if (sceneItemDollGrabMachineComponent.EndlessDropTimer == null)
		{
			EndlessDropTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessDropTimer), "EndlessDropTimer"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessRewardDataInternal == null)
		{
			EndlessRewardDataInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessRewardDataInternal), "EndlessRewardDataInternal"))
		{
			return false;
		}
		if (sceneItemDollGrabMachineComponent.EndlessAudioDataInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EndlessAudioDataInternal), "EndlessAudioDataInternal"))
		{
			return false;
		}
		ConveyorBeltEventHandle = sceneItemDollGrabMachineComponent.ConveyorBeltEventHandle;
		RoofDissolveEventHandle = sceneItemDollGrabMachineComponent.RoofDissolveEventHandle;
		return true;
	}
}
