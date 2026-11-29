using System;
using System.Collections.Generic;
using CSharpScript.Game;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class ChairMonitor
{
	private const int DISTANCE_CHECK_INTERVAL_MS = 500;

	private const int MAX_OVERLAP_OCCUPANT_COUNT = 10;

	private readonly Entity ChairEntity;

	private readonly IPlayerFollowerChairHandler ChairHandler;

	private readonly ChairSummonEvaluator GroundEvaluator = new ChairSummonEvaluator();

	private readonly float OverlapDuration;

	private readonly Dictionary<AActor, TimerHandle?> OverlapOccupants = new Dictionary<AActor, TimerHandle>();

	private readonly int TransactionVersion;

	private TimerHandle? DistanceTimer;

	private TimerHandle? HideDelayTimer;

	private UBoxComponent? OverlapBox;

	private TimerHandle? PlayerMoveCheckTimer;

	private Vector? SitBaselineLocation;

	private bool TickGroundCheckFailed;

	private TimerHandle? TickGroundCheckTimer;

	public ChairMonitor(Entity chairEntity, ChairFollowerConfig chairConfig, IPlayerFollowerChairHandler chairHandler, int transactionVersion)
	{
		ChairEntity = chairEntity;
		ChairHandler = chairHandler;
		TransactionVersion = transactionVersion;
		OverlapDuration = chairConfig.OverlapDuration;
		if (chairConfig.EnableOverlapCheck)
		{
			CreateOverlapBox(chairConfig);
		}
		if (chairConfig.EnableTickGroundCheck)
		{
			StartTickGroundCheck(chairConfig);
		}
		StartDistanceCheck(chairConfig);
		StartPlayerMoveCheck(chairConfig);
	}

	public void Dispose()
	{
		StopTickGroundCheck();
		StopDistanceCheck();
		StopPlayerMoveCheck();
		ClearOverlapOccupants();
		UBoxComponent? overlapBox = OverlapBox;
		if (overlapBox != null && ((UnrealObject)overlapBox).IsValid())
		{
			((UPrimitiveComponent)OverlapBox).OnComponentBeginOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnComponentBeginOverlap);
			((UPrimitiveComponent)OverlapBox).OnComponentEndOverlap.Remove((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnComponentEndOverlap);
			((UActorComponent)OverlapBox).K2_DestroyComponent((UObject)(object)OverlapBox);
		}
		OverlapBox = null;
		GroundEvaluator.Dispose();
	}

	private void CreateOverlapBox(ChairFollowerConfig chairConfig)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected Obj, but got Unknown
		AActor val = ChairEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		UActorComponent val2 = val.D_AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransformDouble, false, default(FName));
		UBoxComponent box = (UBoxComponent)(object)((val2 is UBoxComponent) ? val2 : null);
		UBoxComponent val3 = box;
		if (val3 == null || !((UnrealObject)val3).IsValid())
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] 创建 overlap 检测 Box 失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		((USceneComponent)box).SetHiddenInGame(true, false);
		((USceneComponent)box).SetMobility((EComponentMobility)2);
		((UPrimitiveComponent)box).SetCollisionProfileName(chairConfig.OverlapProfileName, false);
		((UPrimitiveComponent)box).SetGenerateOverlapEvents(true);
		((UPrimitiveComponent)box).IgnoreActorWhenMoving(val, true);
		box.D_SetBoxExtent(new FVectorDouble((double)chairConfig.BoxHalfSizeX, (double)chairConfig.BoxHalfSizeY, (double)chairConfig.BoxHalfSizeZ), true);
		((USceneComponent)box).D_K2_SetRelativeLocation(new FVectorDouble(0.0, 0.0, (double)chairConfig.BoxCenterOffsetZ), false, ref WorldGlobal.SweepHitResult, false);
		((UPrimitiveComponent)box).OnComponentBeginOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int, bool, FHitResult>)OnComponentBeginOverlap);
		((UPrimitiveComponent)box).OnComponentEndOverlap.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, int>)OnComponentEndOverlap);
		OverlapBox = box;
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (((ObjectBase)ChairEntity).Valid && OverlapBox == box && ((UnrealObject)box).IsValid())
			{
				TArray<UPrimitiveComponent> val4 = new TArray<UPrimitiveComponent>();
				TArray<int> val5 = new TArray<int>();
				UKuroCollisionLibrary.GetOverlappingComponents((UPrimitiveComponent)(object)box, ref val4, ref val5);
				if (val4 != null)
				{
					for (int i = 0; i < val4.Num(); i++)
					{
						UPrimitiveComponent val6 = val4.Get(i);
						AActor val7 = ((val6 != null) ? ((UActorComponent)val6).GetOwner() : null);
						bool flag = IsOccupantOverlap(val7);
						LogOccupantOverlapInfo("InitialOverlap", val7, val6, flag);
						if (flag && val7 != null)
						{
							OnOccupantBegin(val7);
						}
					}
				}
			}
		}), (Stat)null, (string)null);
	}

	private void OnComponentBeginOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex, bool bFromSweep, FHitResult sweepResult)
	{
		bool flag = IsOccupantOverlap(otherActor);
		LogOccupantOverlapInfo("BeginOverlap", otherActor, otherComp, flag);
		if (flag && otherActor != null)
		{
			OnOccupantBegin(otherActor);
		}
	}

	private void OnComponentEndOverlap(UPrimitiveComponent? overlappedComponent, AActor? otherActor, UPrimitiveComponent? otherComp, int otherBodyIndex)
	{
		if (((ObjectBase)ChairEntity).Valid && otherActor != null)
		{
			LogOccupantOverlapInfo("EndOverlap", otherActor, otherComp, IsOccupantOverlap(otherActor));
			OnOccupantEnd(otherActor);
		}
	}

	private void OnOccupantBegin(AActor actor)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected Obj, but got Unknown
		if (OverlapOccupants.ContainsKey(actor))
		{
			return;
		}
		if (OverlapOccupants.Count >= 10)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Max", 10);
			buffer[1] = ("Actor", actor);
			buffer[2] = ("ActorName", ((UnrealUObject)actor).GetName());
			instance.Error((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] 占用空间非玩家 Actor 数量超过上限, 不再创建驻留计时器", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (OverlapDuration <= 0f)
		{
			OverlapOccupants[actor] = null;
			ChairHandler.SetChairSpaceOccupied(ChairEntity, occupied: true, actor, actor);
			ChairHandler.ExitSitDownDueToOverlap();
			return;
		}
		TimerHandle val = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (OverlapOccupants.ContainsKey(actor))
			{
				if (!IsActorStillOverlapping(actor))
				{
					RemoveOccupant(actor);
					ChairHandler.SetChairSpaceOccupied(ChairEntity, HasConfirmedOccupant(), actor, GetConfirmedOccupant());
				}
				else
				{
					OverlapOccupants[actor] = null;
					ChairHandler.SetChairSpaceOccupied(ChairEntity, occupied: true, actor, actor);
					ChairHandler.ExitSitDownDueToOverlap();
				}
			}
		}), OverlapDuration, (Stat)null, (string)null, true, 1f);
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] 驻留过滤定时器创建失败, 该 Actor 退化为立即判定占用", new ReadOnlySpan<(string, object)>(("OverlapDuration", (object)OverlapDuration)));
			OverlapOccupants[actor] = null;
			ChairHandler.SetChairSpaceOccupied(ChairEntity, occupied: true, actor, actor);
			ChairHandler.ExitSitDownDueToOverlap();
		}
		else
		{
			OverlapOccupants[actor] = val;
		}
	}

	private void OnOccupantEnd(AActor actor)
	{
		if (OverlapOccupants.ContainsKey(actor) && !IsActorStillOverlapping(actor))
		{
			RemoveOccupant(actor);
			ChairHandler.SetChairSpaceOccupied(ChairEntity, HasConfirmedOccupant(), actor, GetConfirmedOccupant());
		}
	}

	private void RemoveOccupant(AActor actor)
	{
		if (OverlapOccupants.TryGetValue(actor, out TimerHandle value))
		{
			if (value != null)
			{
				TimerSystem.Instance.Remove(value);
			}
			OverlapOccupants.Remove(actor);
		}
	}

	private bool HasConfirmedOccupant()
	{
		foreach (KeyValuePair<AActor, TimerHandle> overlapOccupant in OverlapOccupants)
		{
			if (overlapOccupant.Value == null)
			{
				return true;
			}
		}
		return false;
	}

	private AActor? GetConfirmedOccupant()
	{
		foreach (KeyValuePair<AActor, TimerHandle> overlapOccupant in OverlapOccupants)
		{
			if (overlapOccupant.Value == null)
			{
				return overlapOccupant.Key;
			}
		}
		return null;
	}

	private void ClearOverlapOccupants()
	{
		foreach (KeyValuePair<AActor, TimerHandle> overlapOccupant in OverlapOccupants)
		{
			if (overlapOccupant.Value != null)
			{
				TimerSystem.Instance.Remove(overlapOccupant.Value);
			}
		}
		OverlapOccupants.Clear();
	}

	private bool IsOccupantOverlap(AActor? otherActor)
	{
		if (otherActor == null || !((ObjectBase)ChairEntity).Valid)
		{
			return false;
		}
		if (IsChairOwnActor(otherActor))
		{
			return false;
		}
		Entity val = ExtractEntity(otherActor);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return true;
		}
		if (val == ChairEntity)
		{
			return false;
		}
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			if (!component.IsRole())
			{
				return !component.IsPlayer();
			}
			return false;
		}
		return true;
	}

	private void LogOccupantOverlapInfo(string phase, AActor? otherActor, UPrimitiveComponent? otherComp, bool isOccupant)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		if (otherActor != null)
		{
			(List<string>, List<string>, List<string>) tuple = CollectCollisionChannels(otherComp);
			string item = DescribeCollisionShape(otherComp);
			FBoxSphereBounds val = ((otherComp != null) ? ((USceneComponent)otherComp).D_GetComponentBounds() : default(FBoxSphereBounds));
			UBoxComponent? overlapBox = OverlapBox;
			UBoxComponent val2 = ((overlapBox != null && ((UnrealObject)overlapBox).IsValid()) ? OverlapBox : null);
			(List<string>, List<string>, List<string>) tuple2 = CollectCollisionChannels((UPrimitiveComponent?)(object)val2);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray24<(string, object)> buffer = default;
			buffer[0] = ("Phase", phase);
			buffer[1] = ("IsOccupant", isOccupant);
			buffer[2] = ("ChairId", ((ObjectBase)ChairEntity).Id);
			buffer[3] = ("Actor", otherActor);
			buffer[4] = ("ActorName", ((UnrealUObject)otherActor).GetName());
			ref(string, object) reference = ref buffer[5];
			UClassStackOnlyPtr val3 = ((UnrealUObject)otherActor).GetClass();
			reference = ("ActorClass", val3.GetName());
			buffer[6] = ("Component", otherComp);
			buffer[7] = ("ComponentName", (otherComp != null) ? ((UnrealUObject)otherComp).GetName() : null);
			buffer[8] = ("Shape", item);
			buffer[9] = ("Bounds", val);
			buffer[10] = ("BoundsBoxExtent", val.BoxExtent);
			buffer[11] = ("BoundsSphereRadius", val.SphereRadius);
			buffer[12] = ("CollisionEnabled", (object)(ECollisionEnabled)((otherComp != null) ? ((int)TEnumAsByte<ECollisionEnabled>.op_Implicit(otherComp.GetCollisionEnabled())) : 0));
			buffer[13] = ("CollisionObjectType", (object)(ECollisionChannel)((otherComp == null) ? 33 : ((int)TEnumAsByte<ECollisionChannel>.op_Implicit(otherComp.GetCollisionObjectType()))));
			buffer[14] = ("BlockChannels", string.Join(",", tuple.Item1));
			buffer[15] = ("OverlapChannels", string.Join(",", tuple.Item2));
			buffer[16] = ("IgnoreChannels", string.Join(",", tuple.Item3));
			buffer[17] = ("Box", val2);
			buffer[18] = ("BoxName", (val2 != null) ? ((UnrealUObject)val2).GetName() : null);
			buffer[19] = ("BoxCollisionEnabled", (object)(ECollisionEnabled)((val2 != null) ? ((int)TEnumAsByte<ECollisionEnabled>.op_Implicit(((UPrimitiveComponent)val2).GetCollisionEnabled())) : 0));
			buffer[20] = ("BoxCollisionObjectType", (object)(ECollisionChannel)((val2 == null) ? 33 : ((int)TEnumAsByte<ECollisionChannel>.op_Implicit(((UPrimitiveComponent)val2).GetCollisionObjectType()))));
			buffer[21] = ("BoxBlockChannels", string.Join(",", tuple2.Item1));
			buffer[22] = ("BoxOverlapChannels", string.Join(",", tuple2.Item2));
			buffer[23] = ("BoxIgnoreChannels", string.Join(",", tuple2.Item3));
			instance.Info((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] 椅子占用空间 overlap", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private static (List<string> Block, List<string> Overlap, List<string> Ignore) CollectCollisionChannels(UPrimitiveComponent? comp)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected I4, but got Unknown
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		if (comp == null)
		{
			return (Block: list, Overlap: list2, Ignore: list3);
		}
		for (int i = 0; i < 33; i++)
		{
			ECollisionChannel val = (ECollisionChannel)i;
			string item = Enum.GetName<ECollisionChannel>(val) ?? i.ToString();
			ECollisionResponse val2 = TEnumAsByte<ECollisionResponse>.op_Implicit(comp.GetCollisionResponseToChannel(val));
			switch ((int)val2)
			{
			case 2:
				list.Add(item);
				break;
			case 1:
				list2.Add(item);
				break;
			case 0:
				list3.Add(item);
				break;
			}
		}
		return (Block: list, Overlap: list2, Ignore: list3);
	}

	private static string DescribeCollisionShape(UPrimitiveComponent? comp)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		UCapsuleComponent val = (UCapsuleComponent)(object)((comp is UCapsuleComponent) ? comp : null);
		if (val == null)
		{
			UBoxComponent val2 = (UBoxComponent)(object)((comp is UBoxComponent) ? comp : null);
			if (val2 == null)
			{
				USphereComponent val3 = (USphereComponent)(object)((comp is USphereComponent) ? comp : null);
				if (val3 != null)
				{
					return $"Sphere(Radius={val3.GetScaledSphereRadius()})";
				}
				return "None";
			}
			return $"Box(Extent={val2.GetScaledBoxExtent()})";
		}
		return $"Capsule(HalfHeight={val.GetScaledCapsuleHalfHeight()},Radius={val.GetScaledCapsuleRadius()})";
	}

	private bool IsActorStillOverlapping(AActor actor)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UBoxComponent overlapBox = OverlapBox;
		if (overlapBox == null || !((UnrealObject)overlapBox).IsValid())
		{
			return false;
		}
		TArray<AActor> val = new TArray<AActor>();
		((UPrimitiveComponent)overlapBox).GetOverlappingActors(ref val, default(TSubclassOf<AActor>));
		if (val == null)
		{
			return false;
		}
		for (int i = 0; i < val.Num(); i++)
		{
			if (val.Get(i) == actor)
			{
				return true;
			}
		}
		return false;
	}

	private static Entity? ExtractEntity(AActor actor)
	{
		AActor myRoleTriggerOrUndefined = RoleTriggerController.Instance.GetMyRoleTriggerOrUndefined();
		if (myRoleTriggerOrUndefined != null && actor == myRoleTriggerOrUndefined)
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				return null;
			}
			return (Entity?)(object)CreatureModel.Instance.GetEntityById(Global.BaseCharacter.EntityId)?.Entity;
		}
		return (Entity?)(object)CreatureModel.Instance.GetEntityByChildActor(actor)?.Entity;
	}

	private bool IsChairOwnActor(AActor actor)
	{
		AActor val = ChairEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		if (actor == val)
		{
			return true;
		}
		for (AActor attachParentActor = actor.GetAttachParentActor(); attachParentActor != null; attachParentActor = attachParentActor.GetAttachParentActor())
		{
			if (attachParentActor == val)
			{
				return true;
			}
		}
		TArray<AActor> val2 = ChairEntity.GetComponent<SceneItemActorComponent>()?.GetAllActorsInSceneInteractionLevel();
		if (val2 == null)
		{
			return false;
		}
		for (int i = 0; i < val2.Num(); i++)
		{
			if (val2.Get(i) == actor)
			{
				return true;
			}
		}
		return false;
	}

	private void StartTickGroundCheck(ChairFollowerConfig chairConfig)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		if (chairConfig.TickGroundCheckIntervalMs <= 0f)
		{
			return;
		}
		TickGroundCheckTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			if (((ObjectBase)ChairEntity).Valid && !TickGroundCheckFailed)
			{
				string text = GroundEvaluator.EvaluateTickGroundCheck(ChairEntity, chairConfig);
				if (text != null)
				{
					TickGroundCheckFailed = true;
					Log.Instance.Warn((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] Tick 地检失败, 召回椅子", new ReadOnlySpan<(string, object)>(("FailReason", (object)text)));
					ChairHandler.RecallChairDueToTickGroundCheck();
				}
			}
		}), chairConfig.TickGroundCheckIntervalMs, 1f, (Stat)null, (string)null, true);
		if (TickGroundCheckTimer == null)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] Tick 地检定时器创建失败, 检测未启用", new ReadOnlySpan<(string, object)>(("IntervalMs", (object)chairConfig.TickGroundCheckIntervalMs)));
		}
	}

	private void StopTickGroundCheck()
	{
		if (TickGroundCheckTimer != null)
		{
			TimerSystem.Instance.Remove(TickGroundCheckTimer);
			TickGroundCheckTimer = null;
		}
		TickGroundCheckFailed = false;
	}

	private void StartDistanceCheck(ChairFollowerConfig chairConfig)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		DistanceTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			if (((ObjectBase)ChairEntity).Valid)
			{
				CheckDistance(chairConfig);
			}
		}), 500f, 1f, (Stat)null, (string)null, true);
	}

	private void StopDistanceCheck()
	{
		ClearHideDelayTimer();
		if (DistanceTimer != null)
		{
			TimerSystem.Instance.Remove(DistanceTimer);
			DistanceTimer = null;
		}
	}

	private void CheckDistance(ChairFollowerConfig chairConfig)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		BaseActorComponent component = ChairEntity.GetComponent<BaseActorComponent>();
		WorldEntity worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		BaseActorComponent baseActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseActorComponent>() : null);
		if (component == null || baseActorComponent == null)
		{
			return;
		}
		double distSquared = Vector.DistSquared(component.ActorLocationProxy, baseActorComponent.ActorLocationProxy);
		bool flag = distSquared <= (double)chairConfig.HideDistanceSquared;
		CharacterActionComponent characterActionComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterActionComponent>() : null);
		bool flag2 = characterActionComponent != null && characterActionComponent.IsSitDown && characterActionComponent.Chair == ChairEntity;
		if (flag | flag2)
		{
			ClearHideDelayTimer();
		}
		else
		{
			if (HideDelayTimer != null)
			{
				return;
			}
			Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] 离开范围, 启动隐藏计时", new ReadOnlySpan<(string, object)>(("Distance", (object)(float)Math.Sqrt(distSquared))));
			HideDelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				HideDelayTimer = null;
				if (((ObjectBase)ChairEntity).Valid)
				{
					Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] 离开范围计时结束, 隐藏椅子", new ReadOnlySpan<(string, object)>(("Distance", (object)(float)Math.Sqrt(distSquared))));
					ChairHandler.HideChairDueToLeaveRange(ChairEntity, TransactionVersion);
				}
			}), chairConfig.HideDelayMs, (Stat)null, (string)null, true, 1f);
		}
	}

	private void ClearHideDelayTimer()
	{
		if (HideDelayTimer != null)
		{
			TimerSystem.Instance.Remove(HideDelayTimer);
			HideDelayTimer = null;
		}
	}

	private void StartPlayerMoveCheck(ChairFollowerConfig chairConfig)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		if (!chairConfig.EnableTickCheckPlayerMovement || chairConfig.TickPlayerMoveCheckIntervalMs <= 0f)
		{
			return;
		}
		PlayerMoveCheckTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			if (((ObjectBase)ChairEntity).Valid)
			{
				CheckPlayerMovement(chairConfig);
			}
		}), chairConfig.TickPlayerMoveCheckIntervalMs, 1f, (Stat)null, (string)null, true);
		if (PlayerMoveCheckTimer == null)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] 玩家位移检测定时器创建失败, 检测未启用", new ReadOnlySpan<(string, object)>(("IntervalMs", (object)chairConfig.TickPlayerMoveCheckIntervalMs)));
		}
	}

	private void StopPlayerMoveCheck()
	{
		SitBaselineLocation = null;
		if (PlayerMoveCheckTimer != null)
		{
			TimerSystem.Instance.Remove(PlayerMoveCheckTimer);
			PlayerMoveCheckTimer = null;
		}
	}

	private void CheckPlayerMovement(ChairFollowerConfig chairConfig)
	{
		WorldEntity worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		BaseActorComponent baseActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null)
		{
			return;
		}
		CharacterActionComponent characterActionComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterActionComponent>() : null);
		if (characterActionComponent == null || !characterActionComponent.IsSitDown || characterActionComponent.Chair != ChairEntity)
		{
			SitBaselineLocation = null;
			return;
		}
		Vector sitBaselineLocation = SitBaselineLocation;
		if (sitBaselineLocation == null)
		{
			SitBaselineLocation = Vector.Create((IVector)(object)baseActorComponent.ActorLocationProxy);
			return;
		}
		double num = Vector.DistSquared(sitBaselineLocation, baseActorComponent.ActorLocationProxy);
		if (!(num <= (double)chairConfig.PlayerMoveCheckLengthSquared))
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)80, "[ChairMonitor] 玩家坐下位移超过阈值, 退出坐下", new ReadOnlySpan<(string, object)>(("Distance", (object)(float)Math.Sqrt(num))));
			SitBaselineLocation = null;
			ChairHandler.ExitSitDownDueToPlayerMove();
		}
	}
}
