using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.NPC.GPUNPC;
using AkiClient.Game.Aki.Character.NPC.GPUNPC.BP.CrowdAi;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Extension;

[TickController(0)]
public class CrowdAiController : ControllerBase
{
	private readonly float DEFAULT_ACTOR_SYSTEM_BOUNDS = 100000f;

	private readonly double BOUNDS_UPDATE_INTERVAL = 3.0;

	private readonly double DEFAULT_DELAY_REMOVE_TIME = 10.0;

	private readonly string SUN_SPIRIT_CONFIG_PATH = "/Game/Aki/Character/NPC/GPUNPC/BP/CrowdAi/DA_SunSpiritConfig.DA_SunSpiritConfig";

	public UKuroCrowdAiSubsystem? CrowdAiSubsystem;

	public bool UseParallelUpdate;

	protected AKuroCrowdAiManagerProxyActor? ProxyActor;

	protected List<BP_CrowdAiBoidActorSystemBase_C> BoidActorSystemPool = new List<BP_CrowdAiBoidActorSystemBase_C>();

	protected HashSet<int> CrowdAiBoidIdSet = new HashSet<int>();

	protected bool CrowdAiSwitch;

	public RoleBoidParams? RoleParams;

	protected int CurPlayerEntityId;

	protected double BoundsUpdateCounter;

	protected Vector BoundsOrigin = Vector.Create();

	protected DelayRemoveInfo? DelayRemovedProxyActorInfo;

	protected HashSet<DelayRemoveInfo> DelayRemovedItemSet = new HashSet<DelayRemoveInfo>();

	protected Vector TmpVector1 = Vector.Create();

	private static CrowdAiController? _Instance;

	public bool IsCrowdAiEnable
	{
		get
		{
			UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
			if (crowdAiSubsystem != null && ((UnrealObject)crowdAiSubsystem).IsValid())
			{
				return CrowdAiSwitch;
			}
			return false;
		}
	}

	public static CrowdAiController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnTick(float delta)
	{
		float num = delta * 0.001f;
		HandleDelayRemoveActors(num);
		TryUpdateBoidActorSystemBounds(num);
		foreach (BP_CrowdAiBoidActorSystemBase_C item in BoidActorSystemPool)
		{
			UBakedBoneMeshComponent bakedBoneMeshComp = ((AKuroCrowdAiBoidActorSystem)item).BakedBoneMeshComp;
			if (bakedBoneMeshComp != null)
			{
				((UActorComponent)bakedBoneMeshComp).KuroTickComponentOutside(num);
			}
		}
		AKuroCrowdAiManagerProxyActor? proxyActor = ProxyActor;
		if (proxyActor != null)
		{
			((AActor)proxyActor).KuroTickActorOutside(num);
		}
	}

	protected override bool OnClear()
	{
		DisableCrowdAiSystem(bForce: true);
		return true;
	}

	protected void InitCrowdAiConfigByPath(string path)
	{
		if (path == "" || path == "None")
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<BP_CrowdAiConfig_C>(path, (Action<BP_CrowdAiConfig_C, string>)((BP_CrowdAiConfig_C? asset, string _) =>
		{
			if (asset != null && ((UnrealObject)asset).IsValid())
			{
				InitCrowdAiConfigByAsset(asset);
			}
		}), 100, "js_undefined");
	}

	protected void InitCrowdAiConfigByAsset(BP_CrowdAiConfig_C asset)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (asset == null || !((UnrealObject)asset).IsValid())
		{
			return;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroCrowdAiSubsystem.StaticClass()));
		CrowdAiSubsystem = (UKuroCrowdAiSubsystem?)(object)((subsystem is UKuroCrowdAiSubsystem) ? subsystem : null);
		InitCrowdAiSubsystem(asset);
		InitRoleBoidParams(asset);
		int num = asset.Boid种类配置.Num();
		for (int i = 0; i < num; i++)
		{
			BP_Struct_CrowdAiBoidConfig config = asset.Boid种类配置.Get(i);
			if (!CreateBoidActorSystemFromConfig(config))
			{
				Log.Instance.Error((ELogModule)189, (ELogAuthor)51, "CrowdAiActorSystem初始化错误!", new ReadOnlySpan<(string, object)>(("Index", (object)i)));
			}
		}
	}

	protected bool CreateBoidActorSystemFromConfig(BP_Struct_CrowdAiBoidConfig config)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
		if (crowdAiSubsystem == null || !((UnrealObject)crowdAiSubsystem).IsValid())
		{
			return false;
		}
		GPUNPCData_C? gpuNpcDa = config.GpuNpcDa;
		if (gpuNpcDa == null || !((UnrealObject)gpuNpcDa).IsValid())
		{
			return false;
		}
		TmpVector1.Set((double)DEFAULT_ACTOR_SYSTEM_BOUNDS, (double)DEFAULT_ACTOR_SYSTEM_BOUNDS, (double)DEFAULT_ACTOR_SYSTEM_BOUNDS);
		BP_CrowdAiBoidActorSystemBase_C bP_CrowdAiBoidActorSystemBase_C = ActorSystem.Instance.Get(BP_CrowdAiBoidActorSystemBase_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_CrowdAiBoidActorSystemBase_C;
		((AActor)bP_CrowdAiBoidActorSystemBase_C).SetActorTickEnabled(false);
		UBakedBoneMeshComponent bakedBoneMeshComp = ((AKuroCrowdAiBoidActorSystem)bP_CrowdAiBoidActorSystemBase_C).BakedBoneMeshComp;
		if (bakedBoneMeshComp != null)
		{
			((UActorComponent)bakedBoneMeshComp).SetComponentTickEnabled(false);
		}
		UBakedBoneMeshComponent bakedBoneMeshComp2 = ((AKuroCrowdAiBoidActorSystem)bP_CrowdAiBoidActorSystemBase_C).BakedBoneMeshComp;
		if (bakedBoneMeshComp2 != null)
		{
			FVector val = BoundsOrigin.ToUeVectorOld();
			FVector val2 = TmpVector1.ToUeVectorOld();
			FBoxSphereBounds val3 = new FBoxSphereBounds(ref val, ref val2, DEFAULT_ACTOR_SYSTEM_BOUNDS);
			bakedBoneMeshComp2.SetCustomBounds(ref val3);
		}
		if (!InitBoidActorSystem(bP_CrowdAiBoidActorSystemBase_C, config))
		{
			ActorSystem.Instance.Put("CreateBoidActorSystemFromConfig初始化错误", (AActor)(object)bP_CrowdAiBoidActorSystemBase_C, (TClearFunction)null);
			return false;
		}
		BoidActorSystemPool.Add(bP_CrowdAiBoidActorSystemBase_C);
		return true;
	}

	protected void InitCrowdAiSubsystem(BP_CrowdAiConfig_C asset)
	{
		UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
		if (crowdAiSubsystem != null && ((UnrealObject)crowdAiSubsystem).IsValid())
		{
			CrowdAiSubsystem.GroupNavigationInterval = asset.组寻路间隔;
			CrowdAiSubsystem.GroupSplitRadius = asset.分组最大距离;
			CrowdAiSubsystem.PauseSeekMinDist = asset.停驻最小目标距离;
			CrowdAiSubsystem.PauseSeekMaxTime = asset.停驻计时时间;
			CrowdAiSubsystem.PauseSeekMaxSpeed = asset.停驻最大速度;
			CrowdAiSubsystem.bEnableTeleport = asset.启用传送;
			CrowdAiSubsystem.TeleportMinPlanarDist = asset.触发传送最小水平距离;
			CrowdAiSubsystem.TeleportMinVerticalDist = asset.触发传送最小垂直距离;
			CrowdAiSubsystem.PauseTeleportMaxPlanarSpeed = asset.暂停传送最大水平速度;
			CrowdAiSubsystem.TeleportMinTime = asset.传送最小计数时间;
			CrowdAiSubsystem.TeleportMaxTime = asset.传送最大计数时间;
			CrowdAiSubsystem.TeleportTargetMaxRadius = asset.传送目标最大半径;
			CrowdAiSubsystem.TeleportTargetMinRadius = asset.传送目标最小半径;
			CrowdAiSubsystem.TeleportTryCount = asset.最大尝试寻点次数;
			CrowdAiSubsystem.bEnableFollowLimitation = asset.启用跟随区域限制;
			CrowdAiSubsystem.FanWingEdgesAngle = asset.跟随扇形区域夹角;
			CrowdAiSubsystem.FanWingEdgesLen = asset.跟随扇形区域两边长度;
			CrowdAiSubsystem.FanBottomEdgeHalfLen = asset.跟随扇形区域底边半长;
			CrowdAiSubsystem.FanBottomEdgeDistToWatchingBoid = asset.跟随扇形区域底边距离;
			CrowdAiSubsystem.bStickToGround = asset.启用Navmesh贴地修正;
			CrowdAiSubsystem.BornDelayMaxTime = asset.出生最大随机延迟时间;
			CrowdAiSubsystem.DestroyDelayMaxTime = asset.销毁最大随机延迟时间;
			ProxyActor = GetNewProxyActor();
			((AActor)ProxyActor).SetActorTickEnabled(false);
			ProxyActor.SetEnableParallelUpdate(UseParallelUpdate);
		}
	}

	protected void InitRoleBoidParams(BP_CrowdAiConfig_C asset)
	{
		RoleParams = new RoleBoidParams();
		RoleParams.MinRadius = asset.玩家移动半径;
		RoleParams.MaxRadius = asset.玩家待机半径;
		RoleParams.MaxRadiusChangeTime = asset.玩家半径变化时间;
	}

	protected bool InitBoidActorSystem(BP_CrowdAiBoidActorSystemBase_C actorSystem, BP_Struct_CrowdAiBoidConfig config)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		((AKuroCrowdAiBoidActorSystem)actorSystem).Radius = config.半径;
		((AKuroCrowdAiBoidActorSystem)actorSystem).HalfHeight = config.半高;
		((AKuroCrowdAiBoidActorSystem)actorSystem).RelativeTrans = config.相对变换;
		((AKuroCrowdAiBoidActorSystem)actorSystem).MaxSpeed = config.最大速度;
		((AKuroCrowdAiBoidActorSystem)actorSystem).MaxAccel = config.最大加速度;
		((AKuroCrowdAiBoidActorSystem)actorSystem).GroundFriction = config.地面转向摩擦力;
		((AKuroCrowdAiBoidActorSystem)actorSystem).MovingRadiusFactor = config.移动半径缩放系数;
		((AKuroCrowdAiBoidActorSystem)actorSystem).WalkMinSpeed = config.移动表现阈值速度;
		((AKuroCrowdAiBoidActorSystem)actorSystem).IdleMaxSpeed = config.待机表现阈值速度;
		((AKuroCrowdAiBoidActorSystem)actorSystem).TurnInterpSpeed = config.转向插值速度;
		((AKuroCrowdAiBoidActorSystem)actorSystem).IdlePerformMinCD = config.待机表演最小冷却时间;
		((AKuroCrowdAiBoidActorSystem)actorSystem).IdlePerformMaxCD = config.待机表演最大冷却时间;
		((AKuroCrowdAiBoidActorSystem)actorSystem).IdlePerformMaxPortion = config.待机表演最大比例;
		((AKuroCrowdAiBoidActorSystem)actorSystem).FleeRadius = config.斥力额外半径;
		((AKuroCrowdAiBoidActorSystem)actorSystem).MovingFleeRadiusFactor = config.移动斥力额外半径缩放系数;
		((AKuroCrowdAiBoidActorSystem)actorSystem).ArrivalRadius = config.临近目标减速距离;
		((AKuroCrowdAiBoidActorSystem)actorSystem).MinDistToNavEdge = config.边界空气墙距离;
		((AKuroCrowdAiBoidActorSystem)actorSystem).ExtraQueryOffset = config.额外探测距离;
		((AKuroCrowdAiBoidActorSystem)actorSystem).AnimSequenceConfig = config.动画配置;
		((AKuroCrowdAiBoidActorSystem)actorSystem).AnimStateConfig = config.状态配置;
		((AKuroCrowdAiBoidActorSystem)actorSystem).MaterialEffectWithTextureConfig = config.材质贴图DA配置;
		actorSystem.Data = config.GpuNpcDa;
		return ((AKuroCrowdAiBoidActorSystem)actorSystem).InitGpuNpc();
	}

	public void EnableCrowdAiSystemByConfigPath(string? path = null)
	{
		if (path == null)
		{
			path = SUN_SPIRIT_CONFIG_PATH;
		}
		if (!CrowdAiSwitch)
		{
			CrowdAiSwitch = true;
			BoundsOrigin.Reset();
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
			{
				BoundsOrigin.DeepCopy(Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy);
				ToWorldRelativeLocation(BoundsOrigin);
			}
			InitCrowdAiConfigByPath(path);
			Log.Instance.Info((ELogModule)189, (ELogAuthor)51, "[KuroCrowdAi] 启用CrowdAiSystem", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			EventSystem.Instance.Add(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
			EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
			EventSystem.Instance.Emit(EEventName.OnEnableCrowdAiSystem, p1: true);
		}
	}

	public void EnableCrowdAiSystemByConfigAsset(BP_CrowdAiConfig_C config)
	{
		if (!CrowdAiSwitch)
		{
			CrowdAiSwitch = true;
			BoundsOrigin.Reset();
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
			{
				BoundsOrigin.DeepCopy(Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy);
				ToWorldRelativeLocation(BoundsOrigin);
			}
			InitCrowdAiConfigByAsset(config);
			Log.Instance.Info((ELogModule)189, (ELogAuthor)51, "[KuroCrowdAi] 启用CrowdAiSystem", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Add(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
			EventSystem.Instance.Add(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
			EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
			EventSystem.Instance.Emit(EEventName.OnEnableCrowdAiSystem, p1: true);
		}
	}

	public void DisableCrowdAiSystem(bool bForce = false)
	{
		if (!CrowdAiSwitch)
		{
			return;
		}
		CrowdAiSwitch = false;
		Log.Instance.Info((ELogModule)189, (ELogAuthor)51, "[KuroCrowdAi] 关闭CrowdAiSystem", default(ReadOnlySpan<(string, object)>));
		EventSystem.Instance.Emit(EEventName.OnEnableCrowdAiSystem, p1: false);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		foreach (int item in CrowdAiBoidIdSet)
		{
			DestroyCrowdAiBoid(item, bForce);
		}
		CrowdAiBoidIdSet.Clear();
		if (!bForce)
		{
			DelayRemovedProxyActorInfo = new DelayRemoveInfo((AActor)(object)ProxyActor);
			DelayRemovedItemSet.Add(DelayRemovedProxyActorInfo);
			foreach (BP_CrowdAiBoidActorSystemBase_C item2 in BoidActorSystemPool)
			{
				DelayRemovedItemSet.Add(new DelayRemoveInfo((AActor)(object)item2));
			}
		}
		else
		{
			ActorSystem.Instance.Put("DisableCrowdAiSystem", (AActor)(object)ProxyActor, (TClearFunction)null);
			foreach (BP_CrowdAiBoidActorSystemBase_C item3 in BoidActorSystemPool)
			{
				ActorSystem.Instance.Put("DisableCrowdAiSystem", (AActor)(object)item3, (TClearFunction)null);
			}
			foreach (DelayRemoveInfo item4 in DelayRemovedItemSet)
			{
				ActorSystem.Instance.Put("OnWorldDone", item4.Actor, (TClearFunction)null);
			}
			DelayRemovedItemSet.Clear();
			DelayRemovedProxyActorInfo = null;
		}
		CurPlayerEntityId = 0;
		ProxyActor = null;
		BoidActorSystemPool.Clear();
	}

	public int SpawnCrowdAiBoid(int actorSystemIndex, Transform transform, bool force = true)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCrowdAiEnable)
		{
			return 0;
		}
		if (actorSystemIndex >= BoidActorSystemPool.Count)
		{
			return 0;
		}
		BP_CrowdAiBoidActorSystemBase_C bP_CrowdAiBoidActorSystemBase_C = BoidActorSystemPool[actorSystemIndex];
		FTransform val = transform.ToUeTransformOld();
		int num = ((AKuroCrowdAiBoidActorSystem)bP_CrowdAiBoidActorSystemBase_C).SpawnBoidActor(ref val, force);
		if (num == 0)
		{
			return 0;
		}
		CrowdAiBoidIdSet.Add(num);
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null && ((UnrealObject)baseCharacter).IsValid())
		{
			CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
			UKuroCrowdAiBoidComponent? obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterCrowdAiComponent>() : null)?.BoidComponent;
			int num2 = ((obj != null) ? obj.BoidId : 0);
			if (num2 != 0)
			{
				CurPlayerEntityId = ((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id;
				UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
				if (crowdAiSubsystem != null)
				{
					crowdAiSubsystem.SetWatchingBoidAndJoinGroup(num, num2);
				}
			}
		}
		return num;
	}

	public int GetRandomExistBoidId()
	{
		UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
		if (crowdAiSubsystem == null || !((UnrealObject)crowdAiSubsystem).IsValid())
		{
			return 0;
		}
		List<int> list = new List<int>(CrowdAiBoidIdSet);
		return MathUtils.Instance.GetRandomItem<int>((IReadOnlyList<int>)list);
	}

	public bool DestroyCrowdAiBoid(int boidId, bool bForce = false)
	{
		UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
		if (crowdAiSubsystem == null || !((UnrealObject)crowdAiSubsystem).IsValid())
		{
			return false;
		}
		if (!CrowdAiBoidIdSet.Contains(boidId))
		{
			return false;
		}
		CrowdAiSubsystem.RemoveBoid(boidId, bForce);
		CrowdAiBoidIdSet.Remove(boidId);
		return true;
	}

	public bool HasCrowdAiBoid(int boidId)
	{
		UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
		if (crowdAiSubsystem == null || !((UnrealObject)crowdAiSubsystem).IsValid())
		{
			return false;
		}
		return CrowdAiBoidIdSet.Contains(boidId);
	}

	public void NotifyBoidsAround()
	{
		if (CrowdAiSubsystem != null)
		{
			CrowdAiSubsystem.NotifyBoidsAround();
		}
	}

	public void NotifyBoidsMoveTo(Vector targetLoc)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (CrowdAiSubsystem != null)
		{
			UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
			FVector val = targetLoc.ToUeVectorOld();
			crowdAiSubsystem.NotifyBoidsMoveTo(ref val);
		}
	}

	public void EnableParallelUpdateCrowdAi(bool enable)
	{
		if (UseParallelUpdate != enable)
		{
			UseParallelUpdate = enable;
			AKuroCrowdAiManagerProxyActor? proxyActor = ProxyActor;
			if (proxyActor != null)
			{
				proxyActor.SetEnableParallelUpdate(enable);
			}
		}
	}

	public void EnableCrowdAiDebugMode(bool enable)
	{
		UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
		if (crowdAiSubsystem != null)
		{
			crowdAiSubsystem.EnableDebugMode(enable);
		}
	}

	public void UpdateDebugNavMeshEdges(double rangeDist)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent != null)
		{
			Vector actorLocationProxy = characterActorComponent.ActorLocationProxy;
			Vector val = Vector.Create((IVector)(object)actorLocationProxy);
			Vector val2 = Vector.Create((IVector)(object)actorLocationProxy);
			Vector val3 = Vector.Create(rangeDist, rangeDist, 500.0);
			val.AdditionEqual(val3);
			val2.SubtractionEqual(val3);
			FBox val4 = new FBox();
			val4.Min = val2.ToUeVectorOld();
			val4.Max = val.ToUeVectorOld();
			val4.IsValid = 1;
			UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
			if (crowdAiSubsystem != null)
			{
				crowdAiSubsystem.UpdateDebugNavMeshEdges(ref val4);
			}
		}
	}

	protected void ToWorldRelativeLocation(Vector inOut)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		FIntVector worldOriginLocation = UGameplayStatics.GetWorldOriginLocation((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GlobalData.World));
		inOut.X -= (double)worldOriginLocation.X;
		inOut.Y -= (double)worldOriginLocation.Y;
		inOut.Z -= (double)worldOriginLocation.Z;
	}

	protected void TryUpdateBoidActorSystemBounds(double deltaSeconds)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (BoidActorSystemPool.Count == 0)
		{
			BoundsUpdateCounter = 0.0;
			return;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
		{
			return;
		}
		BoundsUpdateCounter += deltaSeconds;
		if (!(BoundsUpdateCounter > BOUNDS_UPDATE_INTERVAL))
		{
			return;
		}
		BoundsUpdateCounter = 0.0;
		BoundsOrigin.DeepCopy(Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy);
		ToWorldRelativeLocation(BoundsOrigin);
		TmpVector1.Set((double)DEFAULT_ACTOR_SYSTEM_BOUNDS, (double)DEFAULT_ACTOR_SYSTEM_BOUNDS, (double)DEFAULT_ACTOR_SYSTEM_BOUNDS);
		foreach (BP_CrowdAiBoidActorSystemBase_C item in BoidActorSystemPool)
		{
			UBakedBoneMeshComponent bakedBoneMeshComp = ((AKuroCrowdAiBoidActorSystem)item).BakedBoneMeshComp;
			if (bakedBoneMeshComp != null)
			{
				FVector val = BoundsOrigin.ToUeVectorOld();
				FVector val2 = TmpVector1.ToUeVectorOld();
				FBoxSphereBounds val3 = new FBoxSphereBounds(ref val, ref val2, DEFAULT_ACTOR_SYSTEM_BOUNDS);
				bakedBoneMeshComp.SetCustomBounds(ref val3);
			}
		}
	}

	protected AKuroCrowdAiManagerProxyActor GetNewProxyActor()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		DelayRemoveInfo? delayRemovedProxyActorInfo = DelayRemovedProxyActorInfo;
		if (delayRemovedProxyActorInfo != null)
		{
			AActor? actor = delayRemovedProxyActorInfo.Actor;
			if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
			{
				AActor? actor2 = DelayRemovedProxyActorInfo.Actor;
				AActor? result = ((actor2 is AKuroCrowdAiManagerProxyActor) ? actor2 : null);
				DelayRemovedItemSet.Remove(DelayRemovedProxyActorInfo);
				DelayRemovedProxyActorInfo = null;
				return (AKuroCrowdAiManagerProxyActor)(object)result;
			}
		}
		AActor val = ActorSystem.Instance.Get(AKuroCrowdAiManagerProxyActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		return (AKuroCrowdAiManagerProxyActor)(object)((val is AKuroCrowdAiManagerProxyActor) ? val : null);
	}

	protected BP_CrowdAiBoidActorSystemBase_C GetNewActorSystem()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		int num = ((DelayRemovedProxyActorInfo == null) ? 1 : 2);
		if (DelayRemovedItemSet.Count >= num)
		{
			foreach (DelayRemoveInfo item in DelayRemovedItemSet)
			{
				if (item != DelayRemovedProxyActorInfo)
				{
					AActor? actor = item.Actor;
					if (actor != null && ((UnrealObject)actor).IsValid() && item.Actor is BP_CrowdAiBoidActorSystemBase_C result)
					{
						DelayRemovedItemSet.Remove(item);
						return result;
					}
				}
			}
		}
		return ActorSystem.Instance.Get(BP_CrowdAiBoidActorSystemBase_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_CrowdAiBoidActorSystemBase_C;
	}

	protected void HandleDelayRemoveActors(float deltaSeconds)
	{
		if (DelayRemovedItemSet.Count == 0)
		{
			return;
		}
		List<DelayRemoveInfo> list = new List<DelayRemoveInfo>();
		foreach (DelayRemoveInfo item in DelayRemovedItemSet)
		{
			item.Counter += deltaSeconds;
			AActor? actor = item.Actor;
			if (actor == null || !((UnrealObject)actor).IsValid() || item.Counter > DEFAULT_DELAY_REMOVE_TIME)
			{
				ActorSystem.Instance.Put("HandleDelayRemoveActors", item.Actor, (TClearFunction)null);
				list.Add(item);
			}
			else
			{
				if (item == DelayRemovedProxyActorInfo)
				{
					continue;
				}
				BP_CrowdAiBoidActorSystemBase_C obj = item.Actor as BP_CrowdAiBoidActorSystemBase_C;
				if (obj != null)
				{
					UBakedBoneMeshComponent bakedBoneMeshComp = ((AKuroCrowdAiBoidActorSystem)obj).BakedBoneMeshComp;
					if (bakedBoneMeshComp != null)
					{
						((UActorComponent)bakedBoneMeshComp).KuroTickComponentOutside(deltaSeconds);
					}
				}
			}
		}
		foreach (DelayRemoveInfo item2 in list)
		{
			if (item2 == DelayRemovedProxyActorInfo)
			{
				DelayRemovedProxyActorInfo = null;
			}
			DelayRemovedItemSet.Remove(item2);
		}
		DelayRemoveInfo? delayRemovedProxyActorInfo = DelayRemovedProxyActorInfo;
		if (delayRemovedProxyActorInfo != null)
		{
			AActor? actor2 = delayRemovedProxyActorInfo.Actor;
			if (actor2 != null)
			{
				actor2.KuroTickActorOutside(deltaSeconds);
			}
		}
	}

	protected void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (!IsCrowdAiEnable || CrowdAiBoidIdSet.Count == 0)
		{
			return;
		}
		WorldEntity? entity = newEntity.Entity;
		UKuroCrowdAiBoidComponent val = ((entity != null) ? ((Entity)entity).GetComponent<CharacterCrowdAiComponent>() : null)?.BoidComponent;
		if (val == null)
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("oldEntityId", oldEntity?.Id);
		buffer[1] = ("newEntityId", newEntity.Id);
		instance.Info((ELogModule)189, (ELogAuthor)51, "[KuroCrowdAi] 切换玩家实体，更换跟随对象", (ReadOnlySpan<(string, object)>)buffer);
		CurPlayerEntityId = newEntity.Id;
		int boidId = val.BoidId;
		TArray<int> val2 = new TArray<int>();
		UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
		if (crowdAiSubsystem != null)
		{
			crowdAiSubsystem.GetAllGroupIds(ref val2);
		}
		int num = val2.Num();
		for (int i = 0; i < num; i++)
		{
			CrowdAiSubsystem.ChangeGroupWatchingBoid(val2.Get(i), boidId);
		}
		foreach (int item in CrowdAiBoidIdSet)
		{
			if (CrowdAiSubsystem.GetBoidGroupId(item) == 0)
			{
				CrowdAiSubsystem.SetWatchingBoidAndJoinGroup(item, boidId);
			}
		}
	}

	protected void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (IsCrowdAiEnable && CrowdAiBoidIdSet.Count != 0 && CurPlayerEntityId == handle.Id)
		{
			Log.Instance.Info((ELogModule)189, (ELogAuthor)51, "[KuroCrowdAi] 玩家实体销毁，取消所有Boid跟随", new ReadOnlySpan<(string, object)>(("EntityId", (object)handle.Id)));
			TArray<int> val = new TArray<int>();
			UKuroCrowdAiSubsystem? crowdAiSubsystem = CrowdAiSubsystem;
			if (crowdAiSubsystem != null)
			{
				crowdAiSubsystem.GetAllGroupIds(ref val);
			}
			int num = val.Num();
			for (int i = 0; i < num; i++)
			{
				CrowdAiSubsystem.ChangeGroupWatchingBoid(val.Get(i), 0);
			}
		}
	}

	protected void OnClearWorld()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)189, (ELogAuthor)51, "[KuroCrowdAi] 切换地图清空数据", default(ReadOnlySpan<(string, object)>));
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroCrowdAiSubsystem.StaticClass()));
		CrowdAiSubsystem = (UKuroCrowdAiSubsystem?)(object)((subsystem is UKuroCrowdAiSubsystem) ? subsystem : null);
		DisableCrowdAiSystem(bForce: true);
		CurPlayerEntityId = 0;
		ProxyActor = null;
		BoidActorSystemPool.Clear();
		DelayRemovedItemSet.Clear();
		DelayRemovedProxyActorInfo = null;
	}

	public static CrowdAiController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new CrowdAiController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CrowdAiController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
