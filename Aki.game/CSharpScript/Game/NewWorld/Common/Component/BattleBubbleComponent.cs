using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.Monster.Summon.BattleBubble;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class BattleBubbleComponent : EntityComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CStartBottomCatapult_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CharacterActionComponent actionComp;

		public FVectorDouble target;

		public BattleBubbleComponent _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleBubbleComponent battleBubbleComponent = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = actionComp.StartCatapultToTargetByTime(Vector.Create((IVector)(object)target), Vector.ZeroVectorProxy, 0.3f, 0, overrideVelocityDuringCatapult: true).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CStartBottomCatapult_003Ed__121>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					battleBubbleComponent.PlayerCatapultTriggered = false;
				}
				else
				{
					BaseBuffComponent component = ((EntityComponent)actionComp).Entity.GetComponent<BaseBuffComponent>();
					component?.AddBuff(70067018L, new AddBuffParam
					{
						InstigatorId = component.CreatureDataId,
						Reason = "[BattleBubble] 底面弹射开始"
					});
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

	private const string DOME_MESH_PATH = "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01CH.SM_Com4_Spe_01CH";

	private const string PLANE_MESH_PATH = "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01DH.SM_Com4_Spe_01DH";

	private const string DOME_OUTWARD_MESH_PATH = "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01AH.SM_Com4_Spe_01AH";

	private const string PLANE_OUTWARD_MESH_PATH = "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01BH.SM_Com4_Spe_01BH";

	private const float MESH_ORIGIN_RADIUS = 300f;

	private const float OUTWARD_ADD_RADIUS = 200f;

	private const float BOTTOM_CATAPULT_SPHERE_TOLERANCE = 100f;

	private const float BOTTOM_CATAPULT_MAX_DEPTH = 100f;

	private const float BOTTOM_CATAPULT_PLANE_MARGIN = 100f;

	private const float BOTTOM_CATAPULT_EXTRA_HEIGHT = 100f;

	private const float BOTTOM_CATAPULT_TIME = 0.3f;

	private const long BOTTOM_CATAPULT_BUFF_ID = 70067018L;

	private const string DISABLE_REASON = "BattleBubbleInactive";

	private float AddLeaveDist;

	private float LeaveBubbleDelay;

	private const long OUT_OF_FIGHT_BUFF_ID = 70067012L;

	private const long BUBBLE_ENABLE_BUFF_ID = 70067010L;

	private const string DISABLE_BUBBLE_TIPS_ID = "No_CavitationZone";

	private const int BIG_SENSE_OBJ_ID = 7;

	private const long PLAYER_IN_BUBBLE_BUFF_ID = 1001010002L;

	public BaseActorComponent? BaseActorComp;

	private readonly List<EntityHandle> CheckInsideList = new List<EntityHandle>();

	private readonly List<int> RemoveList = new List<int>();

	private BaseTagComponent? SummonerTagComp;

	private BaseTagComponent? SelfTagComp;

	private BaseBuffComponent? SelfBuffComp;

	private BaseTagComponent? PlayerTagComp;

	private BaseActorComponent? PlayerActorComp;

	private BaseTagComponent? MasterTagComp;

	private bool PlayerEnteredBubble;

	private float PlayerLeaveTime;

	private bool PlayerCatapultTriggered;

	private int DisableHandle;

	private int AirVolumeId;

	private UKuroWaterDetectionSubsystem? AirVolumeSubsystem;

	private FVectorDouble AirVolumeLocation = FVectorDouble.ZeroVector;

	private bool IsPlayerInCameraEnterRadiusLastFrame;

	private bool IsPlayerInCameraLeaveRadiusLastFrame;

	private bool IsCameraLeavePending;

	private bool IsBubbleIgnoreCamera;

	private float CameraIgnoreElapsedTime;

	private float CameraIgnoreChangeMaxTime;

	private float CameraLeaveToleranceDistance;

	public float SphereRadius { get; private set; }

	public float BottomPlaneHeight { get; private set; }

	private static int FightTagId => GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"];

	private static int AllowPlayerLeaveTagId => GameplayTagDefine.EGameplayTagId["角色.机甲.BattleBubble.允许玩家离开"];

	private static int AllowMonsterPassTagId => GameplayTagDefine.EGameplayTagId["角色.机甲.BattleBubble.允许怪物进出"];

	private static int BubbleEnableTagId => GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.开启状态"];

	private static int DisableBubbleTagId => GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.禁用空泡"];

	private static int NonForcedCameraCollisionTagId => GameplayTagDefine.EGameplayTagId["功能.通用镜头.非强制挤兑碰撞"];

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

	public UStaticMeshComponent? CameraDomeOutwardMeshComp { get; private set; }

	public UStaticMeshComponent? CameraPlaneOutwardMeshComp { get; private set; }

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
		PlayerCatapultTriggered = false;
		SummonerTagComp = null;
		MasterTagComp = null;
		IsPlayerInCameraEnterRadiusLastFrame = false;
		IsPlayerInCameraLeaveRadiusLastFrame = false;
		IsCameraLeavePending = false;
		IsBubbleIgnoreCamera = false;
		CameraIgnoreElapsedTime = 0f;
		CameraIgnoreChangeMaxTime = 0f;
		CameraLeaveToleranceDistance = 0f;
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

	public bool SetBubbleEnable(bool enable)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		BaseActorComponent? baseActorComp = BaseActorComp;
		if (baseActorComp == null || !baseActorComp.IsAutonomousProxy)
		{
			return false;
		}
		if (enable)
		{
			BaseTagComponent? masterTagComp = MasterTagComp;
			if (masterTagComp != null && masterTagComp.HasTag(DisableBubbleTagId))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("No_CavitationZone");
				return false;
			}
		}
		bool flag = !((EntityComponent)this).Entity.HasDisableKey((EEntityDisableKey)2);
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
		if (enable && !flag)
		{
			EventSystem.Instance.Emit(EEventName.OnLocalBattleBubbleEnabled);
		}
		return true;
	}

	private void SetBubbleEnableInternal(bool enable, string reason)
	{
		if (!enable)
		{
			ReleaseEntitiesFromBattleBubble();
		}
		SetSummonerBubbleTag(enable);
		CreatureController.Instance.SetEntityEnable(((EntityComponent)this).Entity, enable, reason);
		SetBubbleActive(enable);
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

	private static void SetPlayerInBubbleBuff(Entity player, bool inside)
	{
		BaseBuffComponent component = player.GetComponent<BaseBuffComponent>();
		if (component != null && component.HasBuffAuthority() && inside != component.HasBuff(1001010002L))
		{
			if (inside)
			{
				component.AddBuff(1001010002L, new AddBuffParam
				{
					InstigatorId = (player.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0),
					Reason = "[BattleBubble] 进入水下战斗区域"
				});
			}
			else
			{
				component.RemoveBuff(1001010002L, -1, "[BattleBubble] 离开水下战斗区域");
			}
		}
	}

	private bool IsLocationInBubble(FVectorDouble worldLocation, float toleranceDistance = 0f)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent baseActorComponent = BaseActorComp ?? ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		if (baseActorComponent == null)
		{
			return false;
		}
		FVectorDouble val = baseActorComponent.ActorLocationProxy.ToUeVector(false);
		FVectorDouble val2 = (ref worldLocation) - (ref val);
		double num = SphereRadius - toleranceDistance;
		double num2 = num * num;
		if (val2.SizeSquared() > num2)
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
			switch (checkInside.EntityType)
			{
			case 2:
			{
				WorldEntity? entity4 = checkInside.Entity;
				CharacterAiComponent characterAiComponent = ((entity4 != null) ? ((Entity)entity4).GetComponent<CharacterAiComponent>() : null);
				if (characterAiComponent != null)
				{
					AiHateList aiHateList = characterAiComponent.AiController?.AiHateList;
					characterAiComponent.AddOrRemoveAiScene(7, enable: true);
					if (aiHateList != null)
					{
						aiHateList.ForceNotDisengage = true;
						aiHateList.ResetDisengageTime();
					}
				}
				MonsterEnterBubble((Entity?)(object)checkInside.Entity);
				break;
			}
			case 0:
				SetPlayerInBubbleBuff((Entity)(object)entity, inside: true);
				break;
			}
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
			ReleaseEntityFromBattleBubble(remove);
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
			ReleaseEntityFromBattleBubble(remove);
		}
	}

	private void ReleaseEntityFromBattleBubble(int entityId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return;
		}
		Nullable val2 = val.GetComponent<CreatureDataComponent>()?.GetEntityType();
		if (!val2.HasValue)
		{
			return;
		}
		EEntityType valueOrDefault = val2.GetValueOrDefault();
		if ((int)valueOrDefault != 0)
		{
			if ((int)valueOrDefault != 2 || BattleRegionController.Instance.IsEntityInRegionType(entityId, EBattleRegionType.BattleBubble))
			{
				return;
			}
			CharacterAiComponent component = val.GetComponent<CharacterAiComponent>();
			if (component != null)
			{
				AiHateList aiHateList = component.AiController?.AiHateList;
				if (aiHateList != null)
				{
					aiHateList.ForceNotDisengage = false;
					aiHateList.ResetDisengageTime();
				}
				component.AddOrRemoveAiScene(7, enable: false);
			}
			MonsterExitBubble(val);
		}
		else if (!BattleRegionController.Instance.IsEntityInRegionType(entityId, EBattleRegionType.BattleBubble))
		{
			SetPlayerInBubbleBuff(val, inside: false);
		}
	}

	private static void MonsterEnterBubble(Entity? entity)
	{
		if (entity != null && MonsterDefine.WaterBubbleTagId != 0)
		{
			BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
			if (component != null)
			{
				component.AddTag(MonsterDefine.WaterBubbleTagId);
				component.RemoveTag(MonsterDefine.WaterBottomTagId);
				component.RemoveTag(MonsterDefine.WaterMiddleTagId);
			}
		}
	}

	private static void MonsterExitBubble(Entity entity)
	{
		BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
		if (component != null)
		{
			int initialWaterRuntimeTagId = MonsterDefine.GetInitialWaterRuntimeTagId(component);
			component.AddTag(initialWaterRuntimeTagId);
			component.RemoveTag(MonsterDefine.WaterBubbleTagId);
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
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		AActor val = BaseActorComp?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 实体没有 Owner Actor", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		if (val is BP_BattleBubble_C bP_BattleBubble_C)
		{
			CameraIgnoreChangeMaxTime = Math.Max(0f, bP_BattleBubble_C.CameraIgnoreChangeMaxTime);
			CameraLeaveToleranceDistance = Math.Clamp(bP_BattleBubble_C.CameraLeaveToleranceDistance, 0f, SphereRadius);
		}
		CameraIgnoreElapsedTime = CameraIgnoreChangeMaxTime;
		BubbleActor = SpawnBubbleActor(val);
		if (BubbleActor == null)
		{
			return false;
		}
		CharacterNameDefines instance = CharacterNameDefines.Instance;
		PlaneMeshComp = CreateMeshComp(BubbleActor, instance.BATTLE_BUBBLE_PLANE_COMP_NAME, "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01DH.SM_Com4_Spe_01DH", instance.BATTLE_BUBBLE_COLLISION_PROFILE);
		if (PlaneMeshComp == null)
		{
			return false;
		}
		DomeOutwardMeshComp = CreateMeshComp(BubbleActor, instance.BATTLE_BUBBLE_DOME_OUTWARD_COMP_NAME, "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01AH.SM_Com4_Spe_01AH", instance.BATTLE_BUBBLE_OUTWARD_COLLISION_PROFILE);
		if (DomeOutwardMeshComp == null)
		{
			return false;
		}
		PlaneOutwardMeshComp = CreateMeshComp(BubbleActor, instance.BATTLE_BUBBLE_PLANE_OUTWARD_COMP_NAME, "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01BH.SM_Com4_Spe_01BH", instance.BATTLE_BUBBLE_OUTWARD_COLLISION_PROFILE);
		if (PlaneOutwardMeshComp == null)
		{
			return false;
		}
		double num = (SphereRadius + 200f) / SphereRadius;
		FVectorDouble val2 = new FVectorDouble(num, num, num);
		((USceneComponent)DomeOutwardMeshComp).D_SetRelativeScale3D(val2);
		((USceneComponent)PlaneOutwardMeshComp).D_SetRelativeScale3D(val2);
		CameraDomeOutwardMeshComp = CreateMeshComp(BubbleActor, instance.BATTLE_BUBBLE_CAMERA_DOME_OUTWARD_COMP_NAME, "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01AH.SM_Com4_Spe_01AH", instance.BATTLE_BUBBLE_COLLISION_PROFILE);
		if (CameraDomeOutwardMeshComp == null)
		{
			return false;
		}
		((USceneComponent)CameraDomeOutwardMeshComp).SetVisibility(false, true);
		((UPrimitiveComponent)CameraDomeOutwardMeshComp).SetCollisionEnabled((ECollisionEnabled)1);
		((UPrimitiveComponent)CameraDomeOutwardMeshComp).SetCollisionResponseToAllChannels((ECollisionResponse)0);
		((UPrimitiveComponent)CameraDomeOutwardMeshComp).SetCollisionResponseToChannel((ECollisionChannel)4, (ECollisionResponse)2);
		CameraPlaneOutwardMeshComp = CreateMeshComp(BubbleActor, instance.BATTLE_BUBBLE_CAMERA_PLANE_OUTWARD_COMP_NAME, "/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01BH.SM_Com4_Spe_01BH", instance.BATTLE_BUBBLE_COLLISION_PROFILE);
		if (CameraPlaneOutwardMeshComp == null)
		{
			return false;
		}
		((USceneComponent)CameraPlaneOutwardMeshComp).SetVisibility(false, true);
		((UPrimitiveComponent)CameraPlaneOutwardMeshComp).SetCollisionEnabled((ECollisionEnabled)1);
		((UPrimitiveComponent)CameraPlaneOutwardMeshComp).SetCollisionResponseToAllChannels((ECollisionResponse)0);
		((UPrimitiveComponent)CameraPlaneOutwardMeshComp).SetCollisionResponseToChannel((ECollisionChannel)4, (ECollisionResponse)2);
		SelfTagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (SelfTagComp != null && !SelfTagComp.HasExactTag(NonForcedCameraCollisionTagId))
		{
			SelfTagComp.AddTag(NonForcedCameraCollisionTagId);
		}
		SelfBuffComp = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeOtherChangeRole, OnBeforeChangeRole);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		BindTagListeners(SceneTeamModel.Instance.GetCurrentEntity);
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
		ResetBubbleCameraState();
		RefreshAirVolume(register: false);
		SetSummonerBubbleTag(enable: false);
		ReleaseEntitiesFromBattleBubble();
		EventSystem.Instance.Remove(EEventName.OnBeforeChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnBeforeChangeRole));
		EventSystem.Instance.Remove(EEventName.OnBeforeOtherChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnBeforeChangeRole));
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		UnbindTagListeners();
		BaseTagComponent? selfTagComp = SelfTagComp;
		if (selfTagComp != null && selfTagComp.HasExactTag(NonForcedCameraCollisionTagId))
		{
			SelfTagComp.RemoveTag(NonForcedCameraCollisionTagId);
		}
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
		CameraDomeOutwardMeshComp = null;
		CameraPlaneOutwardMeshComp = null;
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
		ResetBubbleCameraState();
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
			((AActor)BubbleActor).SetActorHiddenInGame(true);
			((AActor)BubbleActor).SetActorEnableCollision(active);
		}
	}

	private void OnBeforeChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		if (((EntityComponent)this).Valid && ((EntityComponent)this).Active && DisableHandle == 0 && oldEntity != null && newEntity.Valid)
		{
			WorldEntity entity = newEntity.Entity;
			if (entity != null && ((ObjectBase)entity).Valid && newEntity.Id != ((ObjectBase)((EntityComponent)this).Entity).Id && BattleRegionController.Instance.IsEntityInContainer(((ObjectBase)((EntityComponent)this).Entity).Id, oldEntity.Id) && BattleRegionController.Instance.AddEntityToContainerWithType(((ObjectBase)((EntityComponent)this).Entity).Id, newEntity.Id, EBattleRegionType.BattleBubble))
			{
				SetPlayerInBubbleBuff((Entity)(object)newEntity.Entity, inside: true);
			}
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		UnbindPlayerTagListener();
		BindPlayerTagListener(newEntity);
	}

	private void BindTagListeners(EntityHandle? playerEntity)
	{
		SelfTagComp?.AddTagAddOrRemoveListener(AllowPlayerLeaveTagId, OnBubblePassTagSwitched);
		SelfTagComp?.AddTagAddOrRemoveListener(AllowMonsterPassTagId, OnBubblePassTagSwitched);
		Entity? summonerEntity = GetSummonerEntity(out var _);
		MasterTagComp = ((summonerEntity != null) ? summonerEntity.GetComponent<BaseTagComponent>() : null);
		MasterTagComp?.AddTagAddOrRemoveListener(DisableBubbleTagId, OnDisableBubbleTagSwitched);
		BindPlayerTagListener(playerEntity);
	}

	private void UnbindTagListeners()
	{
		SelfTagComp?.RemoveTagAddOrRemoveListener(AllowPlayerLeaveTagId, OnBubblePassTagSwitched);
		SelfTagComp?.RemoveTagAddOrRemoveListener(AllowMonsterPassTagId, OnBubblePassTagSwitched);
		MasterTagComp?.RemoveTagAddOrRemoveListener(DisableBubbleTagId, OnDisableBubbleTagSwitched);
		MasterTagComp = null;
		UnbindPlayerTagListener();
	}

	private void BindPlayerTagListener(EntityHandle? playerEntity)
	{
		PlayerTagComp = ((playerEntity == null) ? null : EntitySystem.Instance.GetComponent<BaseTagComponent>(playerEntity.Id));
		PlayerTagComp?.AddTagAddOrRemoveListener(FightTagId, OnPlayerFightTagSwitched);
		PlayerActorComp = ((playerEntity == null) ? null : EntitySystem.Instance.GetComponent<BaseActorComponent>(playerEntity.Id));
		PlayerCatapultTriggered = false;
		int outOfFightBuff;
		if (playerEntity != null)
		{
			BaseTagComponent? playerTagComp = PlayerTagComp;
			outOfFightBuff = ((playerTagComp == null || !playerTagComp.HasTag(FightTagId)) ? 1 : 0);
		}
		else
		{
			outOfFightBuff = 0;
		}
		SetOutOfFightBuff((byte)outOfFightBuff != 0);
	}

	private void UnbindPlayerTagListener()
	{
		PlayerTagComp?.RemoveTagAddOrRemoveListener(FightTagId, OnPlayerFightTagSwitched);
		PlayerTagComp = null;
		PlayerActorComp = null;
		PlayerCatapultTriggered = false;
		SetOutOfFightBuff(outOfFight: false);
	}

	private void OnDisableBubbleTagSwitched(int tagId, bool tagExist)
	{
		if (tagExist && !((EntityComponent)this).Entity.HasDisableKey((EEntityDisableKey)2))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("No_CavitationZone");
			SetBubbleEnable(enable: false);
		}
	}

	protected override void OnTick(float delta)
	{
		CheckAirVolumeLocation();
		CheckPlayerBelowBottomPlane();
		RefreshBubbleCameraIgnoreState(delta);
		CheckPlayerLeaveBubble(delta);
		BaseTagComponent? selfTagComp = SelfTagComp;
		if (selfTagComp == null || !selfTagComp.HasTag(AllowMonsterPassTagId))
		{
			BindEntitiesToBattleBubble();
			KickOutEntitiesFromBattleBubble();
		}
	}

	private void CheckPlayerBelowBottomPlane()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent? baseActorComp = BaseActorComp;
		if (baseActorComp == null || !baseActorComp.IsAutonomousProxy || PlayerActorComp == null)
		{
			PlayerCatapultTriggered = false;
			return;
		}
		FVectorDouble val = BaseActorComp.ActorLocationProxy.ToUeVector(false);
		FVectorDouble val2 = PlayerActorComp.ActorLocationProxy.ToUeVector(false);
		FVectorDouble val3 = BaseActorComp.ActorUpProxy.ToUeVector(false);
		FVectorDouble val4 = (ref val2) - (ref val);
		double num = FVectorDouble.DotProduct(ref val3, ref val4);
		double num2 = num - (double)BottomPlaneHeight;
		if (num2 > (double)PlayerActorComp.ScaledHalfHeight || num2 < -100.0)
		{
			PlayerCatapultTriggered = false;
			return;
		}
		double num3 = SphereRadius + 100f;
		if (val4.SizeSquared() > num3 * num3)
		{
			PlayerCatapultTriggered = false;
		}
		else
		{
			if (PlayerCatapultTriggered)
			{
				return;
			}
			FVectorDouble val5 = (ref val3) * num;
			FVectorDouble val6 = (ref val4) - (ref val5);
			double num4 = Math.Sqrt(Math.Max(0.0, (double)SphereRadius * (double)SphereRadius - (double)BottomPlaneHeight * (double)BottomPlaneHeight));
			double num5 = Math.Max(0.0, num4 - 100.0);
			double num6 = val6.Size();
			if (num6 > num5 && num6 > 0.0)
			{
				val6 = (ref val6) * (num5 / num6);
			}
			Entity entity = ((EntityComponent)PlayerActorComp).Entity;
			if (entity.GetComponent<CharacterSkillComponent>()?.CurrentSkill != null)
			{
				PlayerCatapultTriggered = false;
				return;
			}
			CharacterMoveComponent component = entity.GetComponent<CharacterMoveComponent>();
			byte? b;
			if (component == null)
			{
				b = null;
			}
			else
			{
				UCharacterMovementComponent? characterMovement = component.CharacterMovement;
				b = ((characterMovement != null) ? new byte?(characterMovement.CustomMovementMode) : ((byte?)null));
			}
			if (b == 6)
			{
				PlayerCatapultTriggered = false;
				return;
			}
			CharacterActionComponent component2 = entity.GetComponent<CharacterActionComponent>();
			if (component2 == null)
			{
				PlayerCatapultTriggered = false;
				return;
			}
			double num7 = BottomPlaneHeight + PlayerActorComp.ScaledHalfHeight + 100f;
			val5 = (ref val) + (ref val6);
			FVectorDouble val7 = (ref val3) * num7;
			FVectorDouble target = (ref val5) + (ref val7);
			PlayerCatapultTriggered = true;
			UniTaskExtensions.Forget(StartBottomCatapult(component2, target));
		}
	}

	[AsyncStateMachine(typeof(_003CStartBottomCatapult_003Ed__121))]
	private UniTask StartBottomCatapult(CharacterActionComponent actionComp, FVectorDouble target)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CStartBottomCatapult_003Ed__121 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actionComp = actionComp;
		obj.target = target;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartBottomCatapult_003Ed__121>(ref obj);
		return obj._003C_003Et__builder.Task;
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
		ResourceSystem.Instance.LoadAsync<UStaticMesh>("/Game/Aki/Scene/Assets/Levels/XinLianBang/BuFaLuoShanMai/Common/Obj/Mesh/SM_Com4_Spe_01CH.SM_Com4_Spe_01CH", (Action<UStaticMesh, string>)((UStaticMesh? mesh, string path) =>
		{
			OnMeshLoaded(domeMeshComp, mesh, path);
		}), 100, "js_undefined");
		return val;
	}

	private UStaticMeshComponent? CreateMeshComp(AStaticMeshActor bubbleActor, FName compName, string meshPath, FName collisionProfile)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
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
		((UPrimitiveComponent)meshComp).SetCollisionProfileName(collisionProfile, true);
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

	private void RefreshBubbleCameraIgnoreState(float deltaTime)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent? baseActorComp = BaseActorComp;
		if (baseActorComp == null || !((EntityComponent)baseActorComp).Valid)
		{
			return;
		}
		BaseActorComponent? playerActorComp = PlayerActorComp;
		if (playerActorComp == null || !((EntityComponent)playerActorComp).Valid)
		{
			return;
		}
		FVectorDouble worldLocation = PlayerActorComp.ActorLocationProxy.ToUeVector(false);
		bool flag = IsLocationInBubble(worldLocation);
		bool flag2 = IsLocationInBubble(worldLocation, CameraLeaveToleranceDistance);
		bool flag3 = flag && !IsPlayerInCameraEnterRadiusLastFrame;
		bool flag4 = !flag2 && IsPlayerInCameraLeaveRadiusLastFrame;
		bool flag5 = !flag && IsPlayerInCameraEnterRadiusLastFrame;
		bool flag6 = IsCameraLeavePending && (flag4 | flag5);
		IsPlayerInCameraEnterRadiusLastFrame = flag;
		IsPlayerInCameraLeaveRadiusLastFrame = flag2;
		if (flag3 | flag6)
		{
			IsCameraLeavePending = flag3;
			CameraIgnoreElapsedTime = 0f;
			SetIgnoreCameraCollision(CameraIgnoreChangeMaxTime > 0f);
		}
		else if (IsBubbleIgnoreCamera)
		{
			CameraIgnoreElapsedTime += deltaTime / 1000f;
			if (CameraIgnoreElapsedTime >= CameraIgnoreChangeMaxTime)
			{
				SetIgnoreCameraCollision(ignore: false);
			}
		}
	}

	private void ResetBubbleCameraState()
	{
		IsPlayerInCameraEnterRadiusLastFrame = false;
		IsPlayerInCameraLeaveRadiusLastFrame = false;
		IsCameraLeavePending = false;
		CameraIgnoreElapsedTime = CameraIgnoreChangeMaxTime;
		SetIgnoreCameraCollision(ignore: false);
	}

	private void SetIgnoreCameraCollision(bool ignore)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (IsBubbleIgnoreCamera != ignore)
		{
			IsBubbleIgnoreCamera = ignore;
			ECollisionResponse val = (ECollisionResponse)((!IsBubbleIgnoreCamera) ? 2 : 0);
			UStaticMeshComponent? domeMeshComp = DomeMeshComp;
			if (domeMeshComp != null)
			{
				((UPrimitiveComponent)domeMeshComp).SetCollisionResponseToChannel((ECollisionChannel)4, val);
			}
			UStaticMeshComponent? planeMeshComp = PlaneMeshComp;
			if (planeMeshComp != null)
			{
				((UPrimitiveComponent)planeMeshComp).SetCollisionResponseToChannel((ECollisionChannel)4, val);
			}
			UStaticMeshComponent? cameraDomeOutwardMeshComp = CameraDomeOutwardMeshComp;
			if (cameraDomeOutwardMeshComp != null)
			{
				((UPrimitiveComponent)cameraDomeOutwardMeshComp).SetCollisionResponseToChannel((ECollisionChannel)4, val);
			}
			UStaticMeshComponent? cameraPlaneOutwardMeshComp = CameraPlaneOutwardMeshComp;
			if (cameraPlaneOutwardMeshComp != null)
			{
				((UPrimitiveComponent)cameraPlaneOutwardMeshComp).SetCollisionResponseToChannel((ECollisionChannel)4, val);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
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
		if (battleBubbleComponent.MasterTagComp == null)
		{
			MasterTagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MasterTagComp), "MasterTagComp"))
		{
			return false;
		}
		PlayerEnteredBubble = battleBubbleComponent.PlayerEnteredBubble;
		PlayerLeaveTime = battleBubbleComponent.PlayerLeaveTime;
		PlayerCatapultTriggered = battleBubbleComponent.PlayerCatapultTriggered;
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
		if (battleBubbleComponent.CameraDomeOutwardMeshComp == null)
		{
			CameraDomeOutwardMeshComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraDomeOutwardMeshComp), "CameraDomeOutwardMeshComp"))
		{
			return false;
		}
		if (battleBubbleComponent.CameraPlaneOutwardMeshComp == null)
		{
			CameraPlaneOutwardMeshComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraPlaneOutwardMeshComp), "CameraPlaneOutwardMeshComp"))
		{
			return false;
		}
		IsPlayerInCameraEnterRadiusLastFrame = battleBubbleComponent.IsPlayerInCameraEnterRadiusLastFrame;
		IsPlayerInCameraLeaveRadiusLastFrame = battleBubbleComponent.IsPlayerInCameraLeaveRadiusLastFrame;
		IsCameraLeavePending = battleBubbleComponent.IsCameraLeavePending;
		IsBubbleIgnoreCamera = battleBubbleComponent.IsBubbleIgnoreCamera;
		CameraIgnoreElapsedTime = battleBubbleComponent.CameraIgnoreElapsedTime;
		CameraIgnoreChangeMaxTime = battleBubbleComponent.CameraIgnoreChangeMaxTime;
		CameraLeaveToleranceDistance = battleBubbleComponent.CameraLeaveToleranceDistance;
		return true;
	}

	public BattleBubbleComponent()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
