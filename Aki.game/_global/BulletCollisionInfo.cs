using System;
using System.Collections.Generic;
using UnrealEngine;

public class BulletCollisionInfo
{
	private const int PRIORITY_OBSTACLE = 1000;

	private const int PRIORITY_SCENEITEM = 2000;

	private const int PRIORITY_CHARACTER = 3000;

	private const int PRIORITY_NPC = 4000;

	private const int PRIORITY_ANIMAL = 5000;

	private const int PRIORITY_BULLET = 6000;

	[StaticVariableRuleIgnore]
	public static readonly int?[] BulletHitPriorityList = new int?[7] { null, 3000, 6000, 2000, 1000, 4000, 5000 };

	public bool ActorCollisionEnable;

	public UPrimitiveComponent? CollisionComponent;

	public UKuroRegionDetectComponent? RegionDetectComponent;

	public UKuroRegionShapeComponent? RegionComponent;

	public bool HasObstaclesCollision;

	public bool NeedHitObstacles;

	public readonly Dictionary<AActor, BulletConditionResult> MapBulletConditionResult = new Dictionary<AActor, BulletConditionResult>();

	public Dictionary<AActor, BulletHitActorData> MapHitActorData = new Dictionary<AActor, BulletHitActorData>();

	public List<BulletHitActorData> ArrayHitActorData = new List<BulletHitActorData>();

	public Dictionary<AActor, BulletHitActorData> LastMapHitActorData = new Dictionary<AActor, BulletHitActorData>();

	public List<BulletHitActorData> LastArrayHitActorData = new List<BulletHitActorData>();

	public readonly List<AActor> ArrayHitActor = new List<AActor>();

	public bool IsInProcessHit;

	public bool HasSearchedHitActorsCurFrame;

	public readonly Dictionary<int, int> ObjectsHitCurrent = new Dictionary<int, int>();

	public int? SceneItemPartHitEntityId;

	public readonly HashSet<string> SceneItemPartsHitCurrent = new HashSet<string>();

	public bool StopHit;

	public bool HaveCharacterInBullet;

	public readonly Dictionary<Entity, int> CharacterEntityMap = new Dictionary<Entity, int>();

	public readonly Dictionary<Entity, int> BulletEntityMap = new Dictionary<Entity, int>();

	public readonly Dictionary<int, int> HitTimeScaleEntityMap = new Dictionary<int, int>();

	public bool HitObstaclesCurFrame;

	public bool IsPassDelay;

	public bool AllowedEnergy;

	public bool AllowedAddEnergyBuff;

	public float ActiveDelayMs;

	public float ActiveLengthMs;

	public float IntervalMs;

	public bool IsProcessOpen;

	public int LastStageInterval;

	public int StageInterval;

	public bool IsStartup;

	public readonly Vector CenterLocalLocation = Vector.Create();

	public readonly Vector FinalScale = Vector.Create();

	public readonly Vector LastFramePosition = Vector.Create();

	public UTraceBoxElement? UpdateTraceBox;

	public UTraceSphereElement? UpdateTraceSphere;

	public UTraceLineElement? UpdateTraceLine;

	public UTraceSphereElement? ObstaclesTraceElement;

	public readonly HashSet<ECollisionChannel> IgnoreChannels = new HashSet<ECollisionChannel>();

	public readonly HashSet<EObjectTypeQuery> IgnoreQueries = new HashSet<EObjectTypeQuery>();

	public long DamageId;

	private readonly Dictionary<long, long> PreResolvedDamageIdMap = new Dictionary<long, long>();

	private bool IsCurrentDamageIdPreResolvedInternal;

	public FName BeHitEffect = FNameUtil.NONE;

	public FName WeaknessBeHitEffect = FNameUtil.NONE;

	public FTransformDouble CollisionTransform
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if (CollisionComponent == null)
			{
				return MathUtils.Instance.DefaultTransformDouble;
			}
			return ((USceneComponent)CollisionComponent).D_K2_GetComponentToWorld();
		}
	}

	public bool IsCurrentDamageIdPreResolved => IsCurrentDamageIdPreResolvedInternal;

	public void RecordPreResolvedDamageId(long damageId, long preResolvedDamageId)
	{
		PreResolvedDamageIdMap[damageId] = preResolvedDamageId;
	}

	public void SetDamageIdByOriginal(long damageId)
	{
		if (PreResolvedDamageIdMap.TryGetValue(damageId, out var value))
		{
			DamageId = value;
			IsCurrentDamageIdPreResolvedInternal = true;
		}
		else
		{
			DamageId = damageId;
			IsCurrentDamageIdPreResolvedInternal = false;
		}
	}

	public void AddHitActorData(AActor otherActor, BulletHitActorData hitActorData)
	{
		if (IsInProcessHit)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "处理子弹碰撞期间不允许修改碰撞数组", default(ReadOnlySpan<(string, object)>));
		}
		else if (!MapHitActorData.ContainsKey(otherActor))
		{
			MapHitActorData.Add(otherActor, hitActorData);
			ArrayHitActorData.Add(hitActorData);
		}
	}

	public void ClearHitActorData()
	{
		if (IsInProcessHit)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "处理子弹碰撞期间不允许修改碰撞数组", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (BulletHitActorData arrayHitActorDatum in ArrayHitActorData)
		{
			BulletPool.RecycleBulletHitActorData(arrayHitActorDatum);
		}
		MapHitActorData.Clear();
		ArrayHitActorData.Clear();
		HasSearchedHitActorsCurFrame = false;
	}

	public void ClearLastHitActorData()
	{
		if (IsInProcessHit)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "处理子弹碰撞期间不允许修改碰撞数组", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (BulletHitActorData lastArrayHitActorDatum in LastArrayHitActorData)
		{
			BulletPool.RecycleBulletHitActorData(lastArrayHitActorDatum);
		}
		LastMapHitActorData.Clear();
		LastArrayHitActorData.Clear();
	}

	public void UpdateLastHitActorData()
	{
		if (IsInProcessHit)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "处理子弹碰撞期间不允许修改碰撞数组", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<BulletHitActorData> lastArrayHitActorData = LastArrayHitActorData;
		LastArrayHitActorData = ArrayHitActorData;
		ArrayHitActorData = lastArrayHitActorData;
		Dictionary<AActor, BulletHitActorData> lastMapHitActorData = LastMapHitActorData;
		LastMapHitActorData = MapHitActorData;
		MapHitActorData = lastMapHitActorData;
		ClearHitActorData();
	}

	public Entity? GetFirstVictim(EBulletHitActorType[] types)
	{
		foreach (BulletHitActorData item in IsInProcessHit ? ArrayHitActorData : LastArrayHitActorData)
		{
			if (item.IsValidHit && Array.IndexOf(types, item.Type) >= 0 && item != null && item.EntityHandle?.Valid == true)
			{
				return item.Entity;
			}
		}
		return null;
	}

	public void Clear()
	{
		if (IsInProcessHit)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "处理子弹碰撞期间不允许修改碰撞数组", default(ReadOnlySpan<(string, object)>));
		}
		foreach (BulletHitActorData arrayHitActorDatum in ArrayHitActorData)
		{
			BulletPool.RecycleBulletHitActorData(arrayHitActorDatum);
		}
		foreach (BulletHitActorData lastArrayHitActorDatum in LastArrayHitActorData)
		{
			BulletPool.RecycleBulletHitActorData(lastArrayHitActorDatum);
		}
		foreach (BulletConditionResult value in MapBulletConditionResult.Values)
		{
			BulletPool.RecycleBulletConditionResult(value);
		}
		MapBulletConditionResult.Clear();
		MapHitActorData.Clear();
		ArrayHitActorData.Clear();
		LastMapHitActorData.Clear();
		LastArrayHitActorData.Clear();
		ArrayHitActor.Clear();
		ActorCollisionEnable = false;
		CollisionComponent = null;
		RegionDetectComponent = null;
		RegionComponent = null;
		HasObstaclesCollision = false;
		NeedHitObstacles = false;
		IsInProcessHit = false;
		IsProcessOpen = false;
		HasSearchedHitActorsCurFrame = false;
		ObjectsHitCurrent.Clear();
		SceneItemPartsHitCurrent.Clear();
		SceneItemPartHitEntityId = null;
		StopHit = false;
		HaveCharacterInBullet = false;
		CharacterEntityMap.Clear();
		BulletEntityMap.Clear();
		HitTimeScaleEntityMap.Clear();
		HitObstaclesCurFrame = false;
		IsPassDelay = false;
		AllowedEnergy = false;
		AllowedAddEnergyBuff = false;
		ActiveDelayMs = 0f;
		ActiveLengthMs = 0f;
		IntervalMs = 0f;
		LastStageInterval = 0;
		StageInterval = 0;
		IsStartup = false;
		CenterLocalLocation.Reset();
		FinalScale.Reset();
		LastFramePosition.Reset();
		BulletTraceElementPool.RecycleTraceBoxElement(UpdateTraceBox);
		UpdateTraceBox = null;
		BulletTraceElementPool.RecycleTraceSphereElement(UpdateTraceSphere);
		UpdateTraceSphere = null;
		BulletTraceElementPool.RecycleTraceLineElement(UpdateTraceLine);
		UpdateTraceLine = null;
		BulletTraceElementPool.RecycleTraceSphereElement(ObstaclesTraceElement);
		ObstaclesTraceElement = null;
		IgnoreChannels.Clear();
		IgnoreQueries.Clear();
		DamageId = 0L;
		PreResolvedDamageIdMap.Clear();
		IsCurrentDamageIdPreResolvedInternal = false;
	}

	public BulletCollisionInfo()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
	}
}
