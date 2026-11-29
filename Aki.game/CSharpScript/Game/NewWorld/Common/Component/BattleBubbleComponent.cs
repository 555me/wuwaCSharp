using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class BattleBubbleComponent : EntityComponent
{
	private const string DOME_MESH_PATH = "/Game/Aki/Scene/Assets/Temp/Mesh/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01CH.SM_Com4_Spe_01CH";

	private const string PLANE_MESH_PATH = "/Game/Aki/Scene/Assets/Temp/Mesh/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01DH.SM_Com4_Spe_01DH";

	private const string DOME_OUTWARD_MESH_PATH = "/Game/Aki/Scene/Assets/Temp/Mesh/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01AH.SM_Com4_Spe_01AH";

	private const string PLANE_OUTWARD_MESH_PATH = "/Game/Aki/Scene/Assets/Temp/Mesh/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01BH.SM_Com4_Spe_01BH";

	private const float MESH_ORIGIN_RADIUS = 300f;

	private const float OUTWARD_ADD_RADIUS = 200f;

	private const string DISABLE_REASON = "BattleBubbleInactive";

	private float AddLeaveDist;

	private float LeaveBubbleDelay;

	private const long OUT_OF_FIGHT_BUFF_ID = 70067012L;

	private const long BUBBLE_ENABLE_BUFF_ID = 70067010L;

	private const int BIG_SENSE_OBJ_ID = 7;

	public BaseActorComponent? BaseActorComp;

	private readonly List<EntityHandle> CheckInsideList = new List<EntityHandle>();

	private readonly List<int> RemoveList = new List<int>();

	private BaseTagComponent? SummonerTagComp;

	private BaseTagComponent? SelfTagComp;

	private BaseBuffComponent? SelfBuffComp;

	private BaseTagComponent? PlayerTagComp;

	private BaseActorComponent? PlayerActorComp;

	private bool PlayerEnteredBubble;

	private float PlayerLeaveTime;

	private int DisableHandle;

	private int AirVolumeId;

	private UKuroWaterDetectionSubsystem? AirVolumeSubsystem;

	private FVectorDouble AirVolumeLocation = FVectorDouble.ZeroVector;

	public float SphereRadius { get; private set; }

	public float BottomPlaneHeight { get; private set; }

	private static int FightTagId => GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"];

	private static int MonsterBattleBubbleTagId => GameplayTagDefine.EGameplayTagId["怪物.水下.水泡"];

	private static int AllowPlayerLeaveTagId => GameplayTagDefine.EGameplayTagId["角色.机甲.BattleBubble.允许玩家离开"];

	private static int AllowMonsterPassTagId => GameplayTagDefine.EGameplayTagId["角色.机甲.BattleBubble.允许怪物进出"];

	private static int BubbleEnableTagId => GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.开启状态"];

	public AStaticMeshActor? BubbleActor { get; private set; }

	public UStaticMeshComponent? DomeMeshComp
	{
		get
		{
			AStaticMeshActor? bubbleActor = BubbleActor;
			if (bubbleActor == null)
			{
				return null;
			}
			return bubbleActor.StaticMeshComponent;
		}
	}

	public UStaticMeshComponent? PlaneMeshComp { get; private set; }

	public UStaticMeshComponent? DomeOutwardMeshComp { get; private set; }

	public UStaticMeshComponent? PlaneOutwardMeshComp { get; private set; }

	public override bool NeedCreateInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		SphereRadius = 0f;
		BottomPlaneHeight = 0f;
		AddLeaveDist = 0f;
		LeaveBubbleDelay = 0f;
		DisableHandle = 0;
		AirVolumeId = 0;
		PlayerEnteredBubble = false;
		PlayerLeaveTime = 0f;
		SummonerTagComp = null;
		return true;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		MonsterComponent? monsterComponent = CreateEntityData.GetMonsterComponent(args.GetP1<CreateEntityData>());
		int num = ((monsterComponent != null) ? monsterComponent.FightConfigId : 0);
		Nullable val = ((num == 0) ? ((Nullable)null) : ConfigMonsterBattleConfById.GetConfig(num, true));
		int num2;
		MonsterBattleConf val2;
		if (!val.HasValue)
		{
			num2 = 0;
		}
		else
		{
			val2 = val.GetValueOrDefault();
			num2 = val2.BattleBubbleRadius;
		}
		int num3 = num2;
		if (num3 <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("FightConfigId", num);
			buffer[2] = ("BattleBubbleRadius", num3);
			instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 未配置有效的战斗罩子半径，退化到默认配置3000", (ReadOnlySpan<(string, object)>)buffer);
			num3 = 3000;
		}
		SphereRadius = num3;
		BottomPlaneHeight = (float)(-num3) / 3f;
		int num4;
		if (!val.HasValue)
		{
			num4 = 0;
		}
		else
		{
			val2 = val.GetValueOrDefault();
			num4 = val2.BattleBubbleDismissParamsLength;
		}
		int num5 = num4;
		float addLeaveDist;
		if (num5 <= 0)
		{
			addLeaveDist = 0f;
		}
		else
		{
			val2 = val.Value;
			addLeaveDist = val2.BattleBubbleDismissParams(0);
		}
		AddLeaveDist = addLeaveDist;
		float leaveBubbleDelay;
		if (num5 <= 1)
		{
			leaveBubbleDelay = 0f;
		}
		else
		{
			val2 = val.Value;
			leaveBubbleDelay = val2.BattleBubbleDismissParams(1);
		}
		LeaveBubbleDelay = leaveBubbleDelay;
		return true;
	}

	public void SetBubbleActive(bool active)
	{
		if (active != (DisableHandle == 0))
		{
			if (active)
			{
				((EntityComponent)this).Enable((int?)DisableHandle, "BattleBubbleInactive");
				DisableHandle = 0;
			}
			else
			{
				DisableHandle = ((EntityComponent)this).Disable("BattleBubbleInactive");
			}
		}
	}

	public void SetBubbleEnable(bool enable)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		BaseActorComponent? baseActorComp = BaseActorComp;
		if (baseActorComp != null && baseActorComp.IsAutonomousProxy)
		{
			SetBubbleEnableInternal(enable, "SetBubbleEnable");
			SetSelfBuff(70067010L, enable, "[BattleBubble] SetBubbleEnable");
			ActivateLimitResourcePush val = ActivateLimitResourcePush.Create();
			val.Type = (LimitResourceType)0;
			val.Activate = enable;
			Vector actorLocationProxy = BaseActorComp.ActorLocationProxy;
			val.Pos = new Vector
			{
				X = (float)actorLocationProxy.X,
				Y = (float)actorLocationProxy.Y,
				Z = (float)actorLocationProxy.Z
			};
			CombatNet.Instance.Send((EPushMessageId)19365, ((EntityComponent)this).Entity, (IMessage)(object)val);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("Activate", enable);
			instance.Info((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 发送 ActivateLimitResourcePush", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void SetBubbleEnableInternal(bool enable, string reason)
	{
		SetSummonerBubbleTag(enable);
		CreatureController.Instance.SetEntityEnable(((EntityComponent)this).Entity, enable, reason);
		SetBubbleActive(enable);
		if (!enable)
		{
			ReleaseEntitiesFromBattleBubble();
		}
	}

	private void SetSummonerBubbleTag(bool enable)
	{
		if (!enable)
		{
			SummonerTagComp?.RemoveTag(BubbleEnableTagId);
			SummonerTagComp = null;
			return;
		}
		Entity? summonerEntity = GetSummonerEntity(out var summonerId);
		BaseTagComponent baseTagComponent = ((summonerEntity != null) ? summonerEntity.GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("SummonerId", summonerId);
			instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 召唤者缺少 Tag 组件，跳过开启状态 Tag", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			SummonerTagComp = baseTagComponent;
			baseTagComponent.AddTag(BubbleEnableTagId);
		}
	}

	private bool IsLocationInBubble(FVectorDouble worldLocation)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent baseActorComponent = BaseActorComp ?? ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		if (baseActorComponent == null)
		{
			return false;
		}
		FVectorDouble val = baseActorComponent.ActorLocationProxy.ToUeVector(false);
		FVectorDouble val2 = (ref worldLocation) - (ref val);
		double num = (double)SphereRadius * (double)SphereRadius;
		if (val2.SizeSquared() > num)
		{
			return false;
		}
		val = baseActorComponent.ActorUpProxy.ToUeVector(false);
		return (float)FVectorDouble.DotProduct(ref val, ref val2) >= BottomPlaneHeight;
	}

	private void BindEntitiesToBattleBubble()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).Valid || !((EntityComponent)this).Active || DisableHandle != 0)
		{
			return;
		}
		BaseActorComponent baseActorComponent = BaseActorComp ?? ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		if (baseActorComponent == null)
		{
			return;
		}
		FVectorDouble location = baseActorComponent.ActorLocationProxy.ToUeVector(false);
		WorldController.Instance.GetEntitiesInRangeWithLocation(location, SphereRadius, (EEntityTypeQuery)496, CheckInsideList, bResetArray: true);
		foreach (EntityHandle checkInside in CheckInsideList)
		{
			if (!checkInside.Valid)
			{
				continue;
			}
			WorldEntity entity = checkInside.Entity;
			if (entity == null || !((ObjectBase)entity).Valid || !((Entity)entity).Active || checkInside.Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
			{
				continue;
			}
			WorldEntity? entity2 = checkInside.Entity;
			if (entity2 != null && ((Entity)entity2).GetComponent<CreatureDataComponent>()?.GetRemoveState() == true)
			{
				continue;
			}
			WorldEntity? entity3 = checkInside.Entity;
			BaseActorComponent baseActorComponent2 = ((entity3 != null) ? ((Entity)entity3).GetComponent<BaseActorComponent>() : null);
			if (baseActorComponent2 == null || !IsLocationInBubble(baseActorComponent2.ActorLocationProxy.ToUeVector(false)) || !BattleRegionController.Instance.AddEntityToContainerWithType(((ObjectBase)((EntityComponent)this).Entity).Id, checkInside.Id, EBattleRegionType.BattleBubble))
			{
				continue;
			}
			WorldEntity? entity4 = checkInside.Entity;
			CharacterAiComponent characterAiComponent = ((entity4 != null) ? ((Entity)entity4).GetComponent<CharacterAiComponent>() : null);
			if (characterAiComponent != null)
			{
				AiHateList aiHateList = characterAiComponent?.AiController?.AiHateList;
				characterAiComponent?.AddOrRemoveAiScene(7, enable: true);
				if (aiHateList != null)
				{
					aiHateList.ForceNotDisengage = true;
					aiHateList.ResetDisengageTime();
				}
				WorldEntity? entity5 = checkInside.Entity;
				BaseTagComponent baseTagComponent = ((entity5 != null) ? ((Entity)entity5).GetComponent<BaseTagComponent>() : null);
				if (baseTagComponent != null && !baseTagComponent.HasTag(MonsterBattleBubbleTagId))
				{
					baseTagComponent.AddTag(MonsterBattleBubbleTagId);
				}
			}
			_ = checkInside.Entity;
		}
	}

	private void KickOutEntitiesFromBattleBubble()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		RemoveList.Clear();
		IReadOnlySet<int> containerMembers = BattleRegionController.Instance.GetContainerMembers(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (containerMembers == null)
		{
			return;
		}
		foreach (int item in containerMembers)
		{
			Entity val = EntitySystem.Instance.Get(item);
			BaseActorComponent baseActorComponent = ((val != null && ((ObjectBase)val).Valid && val.Active) ? val.GetComponent<BaseActorComponent>() : null);
			if (baseActorComponent == null || !IsLocationInBubble(baseActorComponent.ActorLocationProxy.ToUeVector(false)))
			{
				RemoveList.Add(item);
			}
		}
		foreach (int remove in RemoveList)
		{
			BattleRegionController.Instance.RemoveEntityFromContainer(((ObjectBase)((EntityComponent)this).Entity).Id, remove);
			if (!BattleRegionController.Instance.IsEntityInRegionType(remove, EBattleRegionType.BattleBubble))
			{
				ReleaseEntityFromBattleBubble(remove);
			}
		}
	}

	private void ReleaseEntitiesFromBattleBubble()
	{
		RemoveList.Clear();
		IReadOnlySet<int> containerMembers = BattleRegionController.Instance.GetContainerMembers(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (containerMembers != null)
		{
			RemoveList.AddRange(containerMembers);
		}
		BattleRegionController.Instance.ClearContainer(((ObjectBase)((EntityComponent)this).Entity).Id);
		foreach (int remove in RemoveList)
		{
			if (!BattleRegionController.Instance.IsEntityInRegionType(remove, EBattleRegionType.BattleBubble))
			{
				ReleaseEntityFromBattleBubble(remove);
			}
		}
	}

	private void ReleaseEntityFromBattleBubble(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && ((ObjectBase)val).Valid)
		{
			CharacterAiComponent component = val.GetComponent<CharacterAiComponent>();
			AiHateList aiHateList = component?.AiController?.AiHateList;
			if (aiHateList != null)
			{
				aiHateList.ForceNotDisengage = false;
				aiHateList.ResetDisengageTime();
			}
			component?.AddOrRemoveAiScene(7, enable: false);
			BaseTagComponent component2 = val.GetComponent<BaseTagComponent>();
			if (component2 != null && component2.HasTag(MonsterBattleBubbleTagId))
			{
				component2.RemoveTag(MonsterBattleBubbleTagId);
			}
		}
	}

	private Entity? GetSummonerEntity(out long summonerId)
	{
		summonerId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetSummonerId() ?? 0;
		return (Entity?)(object)CreatureModel.Instance.GetEntity(summonerId)?.Entity;
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void ActivateLimitResourceNotify(Entity? entity, ActivateLimitResourceNotify data, CombatCommon? combatCommon = null)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		BattleBubbleComponent battleBubbleComponent = ((entity != null) ? entity.GetComponent<BattleBubbleComponent>() : null);
		if (battleBubbleComponent != null)
		{
			bool flag = (int)data.Op == 0;
			bool flag2 = !entity.HasDisableKey((EEntityDisableKey)2);
			if (flag != flag2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)entity).Id);
				buffer[1] = ("CurrentEnable", flag2);
				buffer[2] = ("TargetEnable", flag);
				instance.Info((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 收到 ActivateLimitResourceNotify，按服务器状态变更", (ReadOnlySpan<(string, object)>)buffer);
				battleBubbleComponent.SetBubbleEnableInternal(flag, "ActivateLimitResourceNotify");
			}
		}
	}

	protected override bool OnStart()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		AActor val = BaseActorComp?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 实体没有 Owner Actor", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		BubbleActor = SpawnBubbleActor(val);
		if (BubbleActor == null)
		{
			return false;
		}
		CharacterNameDefines instance = CharacterNameDefines.Instance;
		PlaneMeshComp = CreateMeshComp(BubbleActor, instance.BATTLE_BUBBLE_PLANE_COMP_NAME, "/Game/Aki/Scene/Assets/Temp/Mesh/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01DH.SM_Com4_Spe_01DH");
		if (PlaneMeshComp == null)
		{
			return false;
		}
		DomeOutwardMeshComp = CreateMeshComp(BubbleActor, instance.BATTLE_BUBBLE_DOME_OUTWARD_COMP_NAME, "/Game/Aki/Scene/Assets/Temp/Mesh/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01AH.SM_Com4_Spe_01AH");
		if (DomeOutwardMeshComp == null)
		{
			return false;
		}
		PlaneOutwardMeshComp = CreateMeshComp(BubbleActor, instance.BATTLE_BUBBLE_PLANE_OUTWARD_COMP_NAME, "/Game/Aki/Scene/Assets/Temp/Mesh/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01BH.SM_Com4_Spe_01BH");
		if (PlaneOutwardMeshComp == null)
		{
			return false;
		}
		double num = (SphereRadius + 200f) / SphereRadius;
		FVectorDouble val2 = new FVectorDouble(num, num, num);
		((USceneComponent)DomeOutwardMeshComp).D_SetRelativeScale3D(val2);
		((USceneComponent)PlaneOutwardMeshComp).D_SetRelativeScale3D(val2);
		SelfTagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		SelfBuffComp = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
		SelfTagComp?.AddTagAddOrRemoveListener(AllowPlayerLeaveTagId, OnBubblePassTagSwitched);
		SelfTagComp?.AddTagAddOrRemoveListener(AllowMonsterPassTagId, OnBubblePassTagSwitched);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		BindPlayerComponents(SceneTeamModel.Instance.GetCurrentEntity);
		RefreshBubbleCollision();
		SetBubbleEnableInternal(enable: false, "BattleBubbleComponent.OnStart");
		return true;
	}

	protected override void OnActivate()
	{
		RefreshAirVolume(((EntityComponent)this).Active);
	}

	protected override bool OnEnd()
	{
		RefreshAirVolume(register: false);
		SetSummonerBubbleTag(enable: false);
		ReleaseEntitiesFromBattleBubble();
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		BindPlayerComponents(null);
		SelfTagComp?.RemoveTagAddOrRemoveListener(AllowPlayerLeaveTagId, OnBubblePassTagSwitched);
		SelfTagComp?.RemoveTagAddOrRemoveListener(AllowMonsterPassTagId, OnBubblePassTagSwitched);
		SelfTagComp = null;
		SelfBuffComp = null;
		AStaticMeshActor? bubbleActor = BubbleActor;
		if (bubbleActor != null && ((UnrealObject)bubbleActor).IsValid())
		{
			((AActor)BubbleActor).K2_DestroyActor();
		}
		BubbleActor = null;
		PlaneMeshComp = null;
		DomeOutwardMeshComp = null;
		PlaneOutwardMeshComp = null;
		BaseActorComp = null;
		CheckInsideList.Clear();
		RemoveList.Clear();
		return true;
	}

	protected override void OnEnable()
	{
		SetBubbleActorActive(active: true);
		RefreshAirVolume(register: true);
	}

	protected override void OnDisable(string reason)
	{
		SetBubbleActorActive(active: false);
		RefreshAirVolume(register: false);
	}

	private void RefreshAirVolume(bool register)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		UKuroWaterDetectionSubsystem waterDetectionSubsystem = GlobalData.WaterDetectionSubsystem;
		if (AirVolumeId != 0)
		{
			if (AirVolumeSubsystem == waterDetectionSubsystem && waterDetectionSubsystem != null && ((UnrealObject)waterDetectionSubsystem).IsValid())
			{
				waterDetectionSubsystem.UnregisterWaterVolumeById(AirVolumeId);
			}
			AirVolumeId = 0;
			AirVolumeSubsystem = null;
		}
		if (register)
		{
			AStaticMeshActor? bubbleActor = BubbleActor;
			if (bubbleActor != null && ((UnrealObject)bubbleActor).IsValid() && waterDetectionSubsystem != null && ((UnrealObject)waterDetectionSubsystem).IsValid())
			{
				AirVolumeLocation = ((AActor)BubbleActor).D_K2_GetActorLocation();
				ref FVectorDouble airVolumeLocation = ref AirVolumeLocation;
				double num = SphereRadius;
				FVector actorUpVector = ((AActor)BubbleActor).GetActorUpVector();
				FVector val = (ref actorUpVector) * BottomPlaneHeight;
				AirVolumeId = waterDetectionSubsystem.RegisterCutSphereWaterVolume(ref airVolumeLocation, num, ref val, (EKuroWaterVolumePolarity)1);
				AirVolumeSubsystem = waterDetectionSubsystem;
			}
		}
	}

	private void SetBubbleActorActive(bool active)
	{
		AStaticMeshActor? bubbleActor = BubbleActor;
		if (bubbleActor != null && ((UnrealObject)bubbleActor).IsValid())
		{
			((AActor)BubbleActor).SetActorHiddenInGame(!active);
			((AActor)BubbleActor).SetActorEnableCollision(active);
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		BindPlayerComponents(newEntity);
	}

	private void BindPlayerComponents(EntityHandle? playerEntity)
	{
		int fightTagId = FightTagId;
		PlayerTagComp?.RemoveTagAddOrRemoveListener(fightTagId, OnPlayerFightTagSwitched);
		PlayerTagComp = ((playerEntity == null) ? null : EntitySystem.Instance.GetComponent<BaseTagComponent>(playerEntity.Id));
		PlayerTagComp?.AddTagAddOrRemoveListener(fightTagId, OnPlayerFightTagSwitched);
		PlayerActorComp = ((playerEntity == null) ? null : EntitySystem.Instance.GetComponent<BaseActorComponent>(playerEntity.Id));
		int outOfFightBuff;
		if (playerEntity != null)
		{
			BaseTagComponent? playerTagComp = PlayerTagComp;
			outOfFightBuff = ((playerTagComp == null || !playerTagComp.HasTag(fightTagId)) ? 1 : 0);
		}
		else
		{
			outOfFightBuff = 0;
		}
		SetOutOfFightBuff((byte)outOfFightBuff != 0);
	}

	protected override void OnTick(float delta)
	{
		CheckAirVolumeLocation();
		CheckPlayerLeaveBubble(delta);
		BindEntitiesToBattleBubble();
		KickOutEntitiesFromBattleBubble();
	}

	private void CheckAirVolumeLocation()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (AirVolumeId != 0)
		{
			AStaticMeshActor? bubbleActor = BubbleActor;
			if (bubbleActor != null && ((UnrealObject)bubbleActor).IsValid() && !(((AActor)BubbleActor).D_K2_GetActorLocation() == AirVolumeLocation))
			{
				RefreshAirVolume(register: true);
			}
		}
	}

	private void CheckPlayerLeaveBubble(float delta)
	{
		BaseActorComponent? baseActorComp = BaseActorComp;
		if (baseActorComp == null || !baseActorComp.IsAutonomousProxy)
		{
			return;
		}
		Vector actorLocationProxy = BaseActorComp.ActorLocationProxy;
		Vector val = PlayerActorComp?.ActorLocationProxy;
		if (val == null)
		{
			return;
		}
		double num = (double)SphereRadius + (double)AddLeaveDist;
		if (Vector.DistSquared(actorLocationProxy, val) <= num * num)
		{
			PlayerEnteredBubble = true;
			PlayerLeaveTime = 0f;
		}
		else if (PlayerEnteredBubble)
		{
			PlayerLeaveTime += delta / 1000f;
			if (!(PlayerLeaveTime < LeaveBubbleDelay))
			{
				PlayerEnteredBubble = false;
				PlayerLeaveTime = 0f;
				SetBubbleEnable(enable: false);
			}
		}
	}

	private void OnPlayerFightTagSwitched(int tagId, bool tagExist)
	{
		SetOutOfFightBuff(!tagExist);
	}

	private void SetOutOfFightBuff(bool outOfFight)
	{
		SetSelfBuff(70067012L, outOfFight, outOfFight ? "[BattleBubble] 主控玩家脱离战斗" : "[BattleBubble] 主控玩家进入战斗");
	}

	private void SetSelfBuff(long buffId, bool add, string reason)
	{
		if (SelfBuffComp != null && add != SelfBuffComp.HasBuff(buffId))
		{
			if (add)
			{
				SelfBuffComp.AddBuff(buffId, new AddBuffParam
				{
					InstigatorId = (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0),
					Reason = reason
				});
			}
			else
			{
				SelfBuffComp.RemoveBuff(buffId, -1, reason);
			}
		}
	}

	private void OnBubblePassTagSwitched(int tagId, bool tagExist)
	{
		RefreshBubbleCollision();
	}

	private void RefreshBubbleCollision()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent? selfTagComp = SelfTagComp;
		ECollisionResponse response = (ECollisionResponse)((selfTagComp == null || !selfTagComp.HasTag(AllowPlayerLeaveTagId)) ? 2 : 0);
		BaseTagComponent? selfTagComp2 = SelfTagComp;
		ECollisionResponse response2 = (ECollisionResponse)((selfTagComp2 == null || !selfTagComp2.HasTag(AllowMonsterPassTagId)) ? 2 : 0);
		SetPlayerResponse(DomeMeshComp, response);
		SetPlayerResponse(DomeOutwardMeshComp, (ECollisionResponse)0);
		SetPlayerResponse(PlaneOutwardMeshComp, (ECollisionResponse)0);
		SetMonsterResponse(DomeMeshComp, response2);
		SetMonsterResponse(DomeOutwardMeshComp, response2);
		SetMonsterResponse(PlaneOutwardMeshComp, response2);
	}

	private static void SetPlayerResponse(UStaticMeshComponent? meshComp, ECollisionResponse response)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (meshComp != null && ((UnrealObject)meshComp).IsValid())
		{
			((UPrimitiveComponent)meshComp).SetCollisionResponseToChannel((ECollisionChannel)2, response);
			((UPrimitiveComponent)meshComp).SetCollisionResponseToChannel(KuroCollisionChannel.PawnPlayer, response);
		}
	}

	private static void SetMonsterResponse(UStaticMeshComponent? meshComp, ECollisionResponse response)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (meshComp != null && ((UnrealObject)meshComp).IsValid())
		{
			((UPrimitiveComponent)meshComp).SetCollisionResponseToChannel(KuroCollisionChannel.PawnMonster, response);
		}
	}

	private AStaticMeshActor? SpawnBubbleActor(AActor owner)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		AStaticMeshActor val = ActorSystem.Instance.Spawn<AStaticMeshActor>(AStaticMeshActor.StaticClass(), owner.D_GetTransform(), owner);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 罩子 Actor 创建失败", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return null;
		}
		val.SetMobility((EComponentMobility)2);
		((AActor)val).SetActorTickEnabled(false);
		((AActor)val).K2_AttachToActor(owner, FName.NAME_None, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)1, false, true);
		double num = SphereRadius / 300f;
		((AActor)val).D_SetActorScale3D(new FVectorDouble(num, num, num));
		UStaticMeshComponent domeMeshComp = val.StaticMeshComponent;
		UStaticMeshComponent val2 = domeMeshComp;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 罩子 Actor 缺少 StaticMeshComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			((AActor)val).K2_DestroyActor();
			return null;
		}
		((UPrimitiveComponent)domeMeshComp).SetCollisionProfileName(CharacterNameDefines.Instance.BATTLE_BUBBLE_COLLISION_PROFILE, true);
		ResourceSystem.Instance.LoadAsync<UStaticMesh>("/Game/Aki/Scene/Assets/Temp/Mesh/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01CH.SM_Com4_Spe_01CH", (Action<UStaticMesh, string>)((UStaticMesh? mesh, string path) =>
		{
			OnMeshLoaded(domeMeshComp, mesh, path);
		}), 100, "js_undefined");
		return val;
	}

	private UStaticMeshComponent? CreateMeshComp(AStaticMeshActor bubbleActor, FName compName, string meshPath)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent val = ((AActor)bubbleActor).AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, compName);
		UStaticMeshComponent meshComp = (UStaticMeshComponent)(object)((val is UStaticMeshComponent) ? val : null);
		UStaticMeshComponent val2 = meshComp;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("CompName", compName);
			instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 网格组件创建失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		((UPrimitiveComponent)meshComp).SetCollisionProfileName(CharacterNameDefines.Instance.BATTLE_BUBBLE_COLLISION_PROFILE, true);
		ResourceSystem.Instance.LoadAsync<UStaticMesh>(meshPath, (Action<UStaticMesh, string>)((UStaticMesh? mesh, string path) =>
		{
			OnMeshLoaded(meshComp, mesh, path);
		}), 100, "js_undefined");
		return meshComp;
	}

	private void OnMeshLoaded(UStaticMeshComponent meshComp, UStaticMesh? mesh, string meshPath)
	{
		if (((EntityComponent)this).Valid && ((UnrealObject)meshComp).IsValid())
		{
			if (mesh == null || !((UnrealObject)mesh).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("MeshPath", meshPath);
				instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] StaticMesh 加载失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				meshComp.SetStaticMesh(mesh);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BattleBubbleComponent battleBubbleComponent = (BattleBubbleComponent)(object)componentTemplate;
		SphereRadius = battleBubbleComponent.SphereRadius;
		BottomPlaneHeight = battleBubbleComponent.BottomPlaneHeight;
		AddLeaveDist = battleBubbleComponent.AddLeaveDist;
		LeaveBubbleDelay = battleBubbleComponent.LeaveBubbleDelay;
		if (battleBubbleComponent.BaseActorComp == null)
		{
			BaseActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BaseActorComp), "BaseActorComp"))
		{
			return false;
		}
		if (battleBubbleComponent.CheckInsideList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CheckInsideList), "CheckInsideList"))
		{
			return false;
		}
		if (battleBubbleComponent.RemoveList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RemoveList), "RemoveList"))
		{
			return false;
		}
		if (battleBubbleComponent.SummonerTagComp == null)
		{
			SummonerTagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SummonerTagComp), "SummonerTagComp"))
		{
			return false;
		}
		if (battleBubbleComponent.SelfTagComp == null)
		{
			SelfTagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SelfTagComp), "SelfTagComp"))
		{
			return false;
		}
		if (battleBubbleComponent.SelfBuffComp == null)
		{
			SelfBuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SelfBuffComp), "SelfBuffComp"))
		{
			return false;
		}
		if (battleBubbleComponent.PlayerTagComp == null)
		{
			PlayerTagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlayerTagComp), "PlayerTagComp"))
		{
			return false;
		}
		if (battleBubbleComponent.PlayerActorComp == null)
		{
			PlayerActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlayerActorComp), "PlayerActorComp"))
		{
			return false;
		}
		PlayerEnteredBubble = battleBubbleComponent.PlayerEnteredBubble;
		PlayerLeaveTime = battleBubbleComponent.PlayerLeaveTime;
		DisableHandle = battleBubbleComponent.DisableHandle;
		AirVolumeId = battleBubbleComponent.AirVolumeId;
		if (battleBubbleComponent.AirVolumeSubsystem == null)
		{
			AirVolumeSubsystem = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AirVolumeSubsystem), "AirVolumeSubsystem"))
		{
			return false;
		}
		AirVolumeLocation = battleBubbleComponent.AirVolumeLocation;
		if (battleBubbleComponent.BubbleActor == null)
		{
			BubbleActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BubbleActor), "BubbleActor"))
		{
			return false;
		}
		if (battleBubbleComponent.PlaneMeshComp == null)
		{
			PlaneMeshComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlaneMeshComp), "PlaneMeshComp"))
		{
			return false;
		}
		if (battleBubbleComponent.DomeOutwardMeshComp == null)
		{
			DomeOutwardMeshComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DomeOutwardMeshComp), "DomeOutwardMeshComp"))
		{
			return false;
		}
		if (battleBubbleComponent.PlaneOutwardMeshComp == null)
		{
			PlaneOutwardMeshComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlaneOutwardMeshComp), "PlaneOutwardMeshComp"))
		{
			return false;
		}
		return true;
	}

	public BattleBubbleComponent()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
