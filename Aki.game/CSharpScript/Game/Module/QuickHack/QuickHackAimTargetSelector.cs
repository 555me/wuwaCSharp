using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackAimTargetSelector : QuickHackTargetSelector
{
	private class TraceInfo(AActor actor, float distance)
	{
		public readonly AActor Actor = actor;

		public readonly float Distance = distance;
	}

	private const int TRACE_INTERVAL = 200;

	private const int TRACE_RADIUS = 22;

	private const int TRACE_DISTANCE_MAX = 2000;

	private const string IGNORE_HACK_TRACE = "IgnoreHackTrace";

	private readonly EEntityTypeQuery EntityTypeQuery = (EEntityTypeQuery)207;

	private readonly List<EntityHandle> EntitiesInRange = new List<EntityHandle>();

	private readonly List<EntityHandle> Targets = new List<EntityHandle>();

	private IQuickHackOnScreenTargetInfo? OnScreenTargetInfo;

	private IQuickHackLockTargetInfo? LockTargetInfo;

	private UTraceLineElement? LineElement;

	private float TraceInterval;

	private bool NeedUpdateCurrentTarget;

	private EntityHandle? PendingLockTarget;

	private readonly Vector2D ScreenPos = Vector2D.Create();

	private readonly Vector CameraLocation = Vector.Create();

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector StartOffset = Vector.Create();

	private readonly Vector EndLocation = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	public override void Init(int selectRange, int selectScreenRadius)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		base.Init(selectRange, selectScreenRadius);
		UTraceLineElement val = new UTraceLineElement();
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val).bIsSingle = false;
		TArray<TEnumAsByte<EObjectTypeQuery>> val2 = new TArray<TEnumAsByte<EObjectTypeQuery>>();
		val2.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStatic));
		val2.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStaticIgnoreBullet));
		val2.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.PawnMonster));
		val2.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.Pawn));
		((UTraceBaseElement)val).SetObjectTypesQuery(ref val2);
		LineElement = val;
	}

	public override void Clear()
	{
		LineElement = null;
		EntitiesInRange.Clear();
		Targets.Clear();
		LockTargetInfo = null;
		OnScreenTargetInfo = null;
	}

	public override bool UpdateTargetInfo(float delta)
	{
		if (LockTargetInfo == null)
		{
			LockTargetInfo = new QuickHackLockTargetInfo
			{
				HackType = null,
				Targets = Targets
			};
		}
		if (OnScreenTargetInfo == null)
		{
			OnScreenTargetInfo = new QuickHackOnScreenTargetInfo
			{
				TargetIdToIndexMap = new Dictionary<int, int>(),
				Targets = new List<EntityHandle>(),
				SignedScreenDistSquaredList = new List<double>(),
				DistSquaredList = new List<double>()
			};
		}
		if (NeedUpdateCurrentTarget)
		{
			NeedUpdateCurrentTarget = false;
			return UpdateCurrentTarget();
		}
		if (TraceInterval > 0f)
		{
			TraceInterval -= delta;
			return false;
		}
		UpdatePendingTarget();
		NeedUpdateCurrentTarget = true;
		TraceInterval = 200f;
		return false;
	}

	private void UpdatePendingTarget()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		TraceInfo traceInfo = null;
		EntityHandle pendingLockTarget = null;
		bool flag = true;
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (TraceInfo item in AimTrace())
		{
			AActor val = item?.Actor;
			if (val == null || !((UnrealObject)val).IsValid())
			{
				flag = false;
				continue;
			}
			EntityHandle entityByChildActor = CreatureModel.Instance.GetEntityByChildActor(val);
			if (entityByChildActor == null)
			{
				continue;
			}
			int id = entityByChildActor.Id;
			if (!dictionary.ContainsKey(id))
			{
				bool flag2 = (dictionary[id] = CheckEntityValid(entityByChildActor));
				if (flag2 && (traceInfo == null || !(item.Distance > traceInfo.Distance)))
				{
					traceInfo = item;
					pendingLockTarget = entityByChildActor;
				}
			}
		}
		PendingLockTarget = pendingLockTarget;
		Dictionary<int, int> targetIdToIndexMap = OnScreenTargetInfo.TargetIdToIndexMap;
		List<EntityHandle> targets = OnScreenTargetInfo.Targets;
		List<double> signedScreenDistSquaredList = OnScreenTargetInfo.SignedScreenDistSquaredList;
		List<double> distSquaredList = OnScreenTargetInfo.DistSquaredList;
		targetIdToIndexMap.Clear();
		targets.Clear();
		signedScreenDistSquaredList.Clear();
		distSquaredList.Clear();
		FVectorDouble val2 = Global.CharacterCameraManager.D_GetCameraLocation();
		StartLocation.FromUeVector(ref val2);
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(StartLocation, SelectRange, EntityTypeQuery, EntitiesInRange);
		double num = double.MaxValue;
		foreach (EntityHandle item2 in EntitiesInRange)
		{
			int id2 = item2.Id;
			if (!(dictionary.TryGetValue(id2, out var value) ? value : CheckEntityValid(item2)) || !CheckEntityRendered(item2))
			{
				continue;
			}
			FVectorDouble entityLocation = GetEntityLocation(item2);
			if (ProjectWorldToScreen(entityLocation, ScreenPos))
			{
				bool flag4 = ScreenPos.X <= 0.0;
				double num2 = ScreenPos.SizeSquared();
				TempVector.FromUeVector(ref entityLocation);
				TempVector.SubtractionEqual(StartLocation);
				double num3 = TempVector.SizeSquared();
				int count = targets.Count;
				targetIdToIndexMap[id2] = count;
				targets.Add(item2);
				signedScreenDistSquaredList.Add(flag4 ? (0.0 - num2) : num2);
				distSquaredList.Add(num3);
				if (!flag && PendingLockTarget == null && num2 <= (double)ScreenRadiusSquared && num3 < num)
				{
					num = num3;
					pendingLockTarget = item2;
				}
			}
		}
		PendingLockTarget = pendingLockTarget;
	}

	private List<TraceInfo?> AimTrace()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		List<TraceInfo> list = new List<TraceInfo>();
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		if (characterCameraManager == null)
		{
			return list;
		}
		FVectorDouble val = characterCameraManager.D_GetCameraLocation();
		CameraLocation.FromUeVector(ref val);
		int num = ((SelectRange <= 2000) ? SelectRange : 2000);
		Vector tempVector = TempVector;
		FVectorDouble val2 = ((AActor)characterCameraManager).D_GetActorForwardVector();
		tempVector.FromUeVector(ref val2);
		TempVector.MultiplyEqual((double)num);
		list.Add(LineTrace(CameraLocation, Vector.ZeroVectorProxy, TempVector));
		FVectorDouble val3 = ((AActor)characterCameraManager).D_GetActorUpVector();
		StartOffset.FromUeVector(ref val3);
		list.Add(LineTrace(CameraLocation, StartOffset, TempVector));
		StartOffset.MultiplyEqual(-1.0);
		list.Add(LineTrace(CameraLocation, StartOffset, TempVector));
		FVectorDouble val4 = ((AActor)characterCameraManager).D_GetActorRightVector();
		StartOffset.FromUeVector(ref val4);
		list.Add(LineTrace(CameraLocation, StartOffset, TempVector));
		StartOffset.MultiplyEqual(-1.0);
		list.Add(LineTrace(CameraLocation, StartOffset, TempVector));
		return list;
	}

	private TraceInfo? LineTrace(Vector start, Vector startOffsetDirect, Vector endOffset)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		StartLocation.DeepCopy(startOffsetDirect);
		StartLocation.MultiplyEqual(22.0);
		StartLocation.AdditionEqual(start);
		EndLocation.DeepCopy(StartLocation);
		EndLocation.AdditionEqual(endOffset);
		UTraceLineElement lineElement = LineElement;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineElement, (IVector)(object)StartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineElement, (IVector)(object)EndLocation);
		if (!TraceElementCommon.Instance.LineTrace(lineElement, "QuickHackAimTargetSelector"))
		{
			return null;
		}
		UKuroHitResult hitResult = ((UTraceBaseElement)lineElement).HitResult;
		if (!hitResult.bBlockingHit)
		{
			return null;
		}
		TArray<TWeakObjectPtr<AActor>> actors = hitResult.Actors;
		TArray<float> distanceArray = hitResult.DistanceArray;
		int hitCount = hitResult.GetHitCount();
		for (int i = 0; i < hitCount; i++)
		{
			AActor val = actors.Get(i).Get();
			if (val != null)
			{
				Nullable dynamicFName = FNameUtil.GetDynamicFName("IgnoreHackTrace");
				if (!dynamicFName.HasValue || !val.ActorHasTag(dynamicFName.Value))
				{
					return new TraceInfo(val, distanceArray.Get(i));
				}
			}
		}
		return null;
	}

	private bool UpdateCurrentTarget()
	{
		EntityHandle pendingLockTarget = PendingLockTarget;
		if (pendingLockTarget == null || !pendingLockTarget.Valid)
		{
			return ClearCurrentTarget();
		}
		CreatureDataComponent component = ((Entity)pendingLockTarget.Entity).GetComponent<CreatureDataComponent>();
		if (component.GetRemoveState())
		{
			return ClearCurrentTarget();
		}
		if (Targets.Count > 0 && Targets[0].Id == pendingLockTarget.Id)
		{
			return false;
		}
		EQuickHackTargetType? hackType = null;
		if (component.IsMonster())
		{
			hackType = EQuickHackTargetType.EnemyMonster;
		}
		else if (component.IsSceneItem())
		{
			hackType = EQuickHackTargetType.SceneItem;
		}
		if (!hackType.HasValue)
		{
			return false;
		}
		Targets.Clear();
		Targets.Add(pendingLockTarget);
		LockTargetInfo.HackType = hackType;
		return true;
	}

	private bool ClearCurrentTarget()
	{
		if (Targets.Count <= 0)
		{
			return false;
		}
		Targets.Clear();
		LockTargetInfo.HackType = null;
		return true;
	}

	public override IQuickHackLockTargetInfo GetLockTargetInfo()
	{
		if (LockTargetInfo == null)
		{
			LockTargetInfo = new QuickHackLockTargetInfo
			{
				HackType = null,
				Targets = Targets
			};
		}
		return LockTargetInfo;
	}

	public override IQuickHackOnScreenTargetInfo GetOnScreenTargetInfo()
	{
		if (OnScreenTargetInfo == null)
		{
			OnScreenTargetInfo = new QuickHackOnScreenTargetInfo
			{
				TargetIdToIndexMap = new Dictionary<int, int>(),
				Targets = new List<EntityHandle>(),
				SignedScreenDistSquaredList = new List<double>(),
				DistSquaredList = new List<double>()
			};
		}
		return OnScreenTargetInfo;
	}

	private bool CheckEntityValid(EntityHandle entityHandle)
	{
		if (!entityHandle.IsInit)
		{
			return false;
		}
		WorldEntity entity = entityHandle.Entity;
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component.GetRemoveState())
		{
			return false;
		}
		if (!((Entity)entity).Active)
		{
			return false;
		}
		if (component.IsMonster())
		{
			BaseTagComponent component2 = ((Entity)entity).GetComponent<BaseTagComponent>();
			if (component2 != null && component2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.隐身"]))
			{
				return false;
			}
			if (CampUtils.GetCampRelationship(component.GetEntityCamp(), ECamp.Player) != ERelation.Enemy)
			{
				return false;
			}
			BaseDeathComponent component3 = ((Entity)entity).GetComponent<BaseDeathComponent>();
			if (component3 != null && component3.IsDead())
			{
				return false;
			}
			return true;
		}
		if (component.IsSceneItem())
		{
			if (((Entity)entity).GetComponent<SceneItemQuickHackComponent>() == null)
			{
				return false;
			}
			if (((Entity)entity).GetComponent<SceneItemActorComponent>() == null)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool CheckEntityRendered(EntityHandle entityHandle)
	{
		WorldEntity entity = entityHandle.Entity;
		SceneItemActorComponent component = ((Entity)entity).GetComponent<SceneItemActorComponent>();
		if (component != null)
		{
			component.TryRefreshShowActor();
			AActor curLevelPrefabShowActor = component.CurLevelPrefabShowActor;
			if (curLevelPrefabShowActor != null && ((UnrealObject)curLevelPrefabShowActor).IsValid())
			{
				return curLevelPrefabShowActor.WasRecentlyRenderedOnScreen(0.2f);
			}
			return false;
		}
		BaseActorComponent component2 = ((Entity)entity).GetComponent<BaseActorComponent>();
		bool? flag;
		if (component2 == null)
		{
			flag = null;
		}
		else
		{
			AActor? owner = component2.Owner;
			flag = ((owner != null) ? new bool?(owner.WasRecentlyRenderedOnScreen(0.2f)) : ((bool?)null));
		}
		bool? flag2 = flag;
		return flag2 == true;
	}

	private FVectorDouble GetEntityLocation(EntityHandle entityHandle)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SceneItemActorComponent component = ((Entity)entityHandle.Entity).GetComponent<SceneItemActorComponent>();
		if (component != null)
		{
			AActor referenceActor = component.GetReferenceActor("Center");
			if (referenceActor != null)
			{
				return referenceActor.D_K2_GetActorLocation();
			}
		}
		return ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>().ActorLocation;
	}

	public QuickHackAimTargetSelector()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
