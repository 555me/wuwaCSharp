using System;
using System.Collections.Generic;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MovementTrailCollisionCapability : WaterDetectedCapability
{
	protected class BoxComponentProxy
	{
		public UBoxComponent? BoxComponent;

		public BoxComponentProxy(UBoxComponent? boxComponent = null)
		{
			BoxComponent = boxComponent;
		}
	}

	protected class TrailSegment
	{
		public BoxComponentProxy? Box;

		public double SpawnTime;

		public Vector Start = Vector.ZeroVectorProxy;

		public Vector End = Vector.ZeroVectorProxy;
	}

	private const int MAX_DISTANCE = 1700;

	private const string DEBUG_KEY = "MovementTrailCollision";

	[StaticVariableRuleIgnore]
	public static FName iceRiderPositionName = FNameUtil.GetDynamicFName("IceRiderPosition").Value;

	public AActor? Invoker;

	public AActor? Owner;

	public UKuroTrailCollisionAsset? KuroTrailCollisionAsset;

	public bool IgnoreInvoker = true;

	private HashSet<TrailSegment>? Segments;

	private PriorityQueue<TrailSegment>? SegmentsSpawnTimeQueue;

	private Pool<BoxComponentProxy>? BoxPool;

	private bool HaveLast;

	private bool DetectingWater;

	private TimerHandle? TimerHandle;

	private readonly Vector CurPos = Vector.Create();

	private readonly Vector LastPos = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly BoxComponentProxy EmptyBoxProxy = new BoxComponentProxy();

	private double LastTime = -1.0;

	public MovementTrailCollisionCapability(AActor? invoker = null, AActor? owner = null, UKuroTrailCollisionAsset? kuroTrailCollisionAsset = null)
	{
		Invoker = invoker;
		Owner = owner;
		KuroTrailCollisionAsset = kuroTrailCollisionAsset;
	}

	public void ResetTrail()
	{
		HaveLast = false;
		LastPos.Reset();
		CurPos.Reset();
		if (Segments != null)
		{
			foreach (TrailSegment segment in Segments)
			{
				Recycle(segment);
			}
		}
		Segments?.Clear();
		SegmentsSpawnTimeQueue?.Clear();
	}

	public override void Activate()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		UKuroTrailCollisionAsset? kuroTrailCollisionAsset = KuroTrailCollisionAsset;
		if (kuroTrailCollisionAsset == null || !((UnrealObject)kuroTrailCollisionAsset).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision 没有配置KuroTrailCollisionAsset", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BoxPool = new Pool<BoxComponentProxy>(KuroTrailCollisionAsset.MaxSegments, (Func<BoxComponentProxy>)(() =>
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			AActor? owner = Owner;
			if (owner != null && ((UnrealObject)owner).IsValid())
			{
				UKuroTrailCollisionAsset? kuroTrailCollisionAsset2 = KuroTrailCollisionAsset;
				if (kuroTrailCollisionAsset2 != null && ((UnrealObject)kuroTrailCollisionAsset2).IsValid())
				{
					UActorComponent val = Owner.D_AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UBoxComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransformDouble, false, default(FName));
					UBoxComponent val2 = (UBoxComponent)(object)((val is UBoxComponent) ? val : null);
					if (val2 == null || !((UnrealObject)val2).IsValid())
					{
						return EmptyBoxProxy;
					}
					((USceneComponent)val2).SetHiddenInGame(true, false);
					ApplyCollisionSetup(val2);
					((USceneComponent)val2).K2_DetachFromComponent((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1, false);
					return new BoxComponentProxy(val2);
				}
			}
			return EmptyBoxProxy;
		}), (Action<BoxComponentProxy>)((BoxComponentProxy boxProxy) =>
		{
			UBoxComponent? boxComponent = boxProxy.BoxComponent;
			if (boxComponent != null && ((UnrealObject)boxComponent).IsValid())
			{
				((UPrimitiveComponent)boxProxy.BoxComponent).SetCollisionEnabled((ECollisionEnabled)0);
			}
		}));
		Segments = new HashSet<TrailSegment>();
		SegmentsSpawnTimeQueue = new PriorityQueue<TrailSegment>((Comparison<TrailSegment>)((TrailSegment a, TrailSegment b) => (int)(a.SpawnTime - b.SpawnTime)));
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)TickActive, KuroTrailCollisionAsset.StepInterval, 1f, (Stat)null, (string)null, true);
	}

	public override void Deactivate()
	{
		ResetTrail();
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
		}
	}

	public override bool? ShouldTickActive()
	{
		return Segments != null && Segments.Count > 0;
	}

	public override void TickActive(float deltaTime)
	{
		TrimByTTL((float)Time.Instance.WorldTime);
	}

	private void SpawnOrExtendSegment(Vector start, Vector end, Vector normal)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		UKuroTrailCollisionAsset? kuroTrailCollisionAsset = KuroTrailCollisionAsset;
		if (kuroTrailCollisionAsset == null || !((UnrealObject)kuroTrailCollisionAsset).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision SpawnOrExtendSegment KuroTrailCollisionAsset 无效", default(ReadOnlySpan<(string, object)>));
		}
		else if (Segments == null || BoxPool == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision SpawnOrExtendSegment Segments 或BoxPool 无效", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (Time.Instance.WorldTime - LastTime < (double)KuroTrailCollisionAsset.StepInterval)
			{
				return;
			}
			LastTime = Time.Instance.WorldTime;
			if (!end.Subtraction(start, Vector.Create()).Normalize(9.99999993922529E-09))
			{
				return;
			}
			if (Segments.Count >= KuroTrailCollisionAsset.MaxSegments)
			{
				TrailSegment trailSegment = SegmentsSpawnTimeQueue?.Top;
				if (trailSegment != null)
				{
					Recycle(trailSegment);
				}
			}
			BoxComponentProxy boxComponentProxy = BoxPool.Get() ?? BoxPool.Create();
			if (boxComponentProxy != null)
			{
				UBoxComponent? boxComponent = boxComponentProxy.BoxComponent;
				if (((boxComponent != null) ? new bool?(((UnrealObject)boxComponent).IsValid()) : ((bool?)null)) == true)
				{
					UpdateBoxSegment(boxComponentProxy.BoxComponent, start, end, normal);
					SpawnSegment(boxComponentProxy, start, end);
					UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)Invoker, RenderDataManager.Instance.GetGlobalShaderParameters(), iceRiderPositionName, ref ColorUtils.LinearBlack);
					LastPos.DeepCopy(CurPos);
				}
			}
		}
	}

	private void UpdateBoxSegment(UBoxComponent box, Vector start, Vector end, Vector normal)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		if (box == null || !((UnrealObject)box).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision UpdateBoxSegment Box无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		end.Subtraction(start, MathUtils.Instance.CommonTempVector);
		double length = MathUtils.Instance.CommonTempVector.Size();
		if (!MathUtils.Instance.CommonTempVector.Normalize(9.99999993922529E-09))
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision UpdateBoxSegment dir 无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!normal.Normalize(9.99999993922529E-09))
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision UpdateBoxSegment normal 无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		start.Addition(end, MathUtils.Instance.CommonTempVector2);
		MathUtils.Instance.CommonTempVector2.MultiplyEqual(0.5);
		Vector val = Vector.Create();
		MathUtils.Instance.CommonTempVector.Subtraction(normal.Multiply(MathUtils.Instance.CommonTempVector.DotProduct(normal), Vector.Create()), val);
		if (!val.Normalize(9.99999993922529E-09))
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision UpdateBoxSegment 水面法线和移动方向平行", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Vector.CrossProduct(normal, val, MathUtils.Instance.CommonTempVector);
		FRotator rot = UKismetMathLibrary.MakeRotationFromAxes(val.ToUeVectorOld(), MathUtils.Instance.CommonTempVector.ToUeVectorOld(), normal.ToUeVectorOld());
		UpdateBoxShapeAndCollision(box, MathUtils.Instance.CommonTempVector2.ToUeVector(false), rot, length);
	}

	private void UpdateBoxShapeAndCollision(UBoxComponent box, FVectorDouble loc, FRotator rot, double length)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (box != null && ((UnrealObject)box).IsValid())
		{
			UKuroTrailCollisionAsset? kuroTrailCollisionAsset = KuroTrailCollisionAsset;
			if (kuroTrailCollisionAsset != null && ((UnrealObject)kuroTrailCollisionAsset).IsValid())
			{
				((USceneComponent)box).K2_DetachFromComponent((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1, true);
				FHitResult val = new FHitResult();
				((USceneComponent)box).D_K2_SetWorldLocation(loc, false, ref val, false);
				((USceneComponent)box).K2_SetWorldRotation(rot, false, ref val, false);
				box.SetBoxExtent(new FVector((float)(0.5 * length + (double)KuroTrailCollisionAsset.PaddingAlong), KuroTrailCollisionAsset.HalfWidth, KuroTrailCollisionAsset.HalfHeight), true);
				((UPrimitiveComponent)box).SetCollisionEnabled((ECollisionEnabled)1);
				return;
			}
		}
		Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision UpdateBoxShapeAndCollision Box或者KuroTrailCollisionAsset无效", default(ReadOnlySpan<(string, object)>));
	}

	private bool Recycle(TrailSegment segment)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (SundryModel.Instance.GetModuleDebugLevel("MovementTrailCollision") > 0)
		{
			Log.Instance.Info((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision Recycle", new ReadOnlySpan<(string, object)>(("segment", (object)segment)));
		}
		BoxComponentProxy? box = segment.Box;
		if (box != null)
		{
			UBoxComponent? boxComponent = box.BoxComponent;
			if (((boxComponent != null) ? new bool?(((UnrealObject)boxComponent).IsValid()) : ((bool?)null)) == true)
			{
				((UPrimitiveComponent)segment.Box.BoxComponent).SetCollisionEnabled((ECollisionEnabled)0);
				BoxPool?.Put(segment.Box);
			}
		}
		segment.Box = null;
		if (Segments == null || SegmentsSpawnTimeQueue == null)
		{
			return false;
		}
		bool result = Segments.Remove(segment) && SegmentsSpawnTimeQueue.Remove(segment);
		if (Segments.Count == 0)
		{
			UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)Invoker, RenderDataManager.Instance.GetGlobalShaderParameters(), iceRiderPositionName, ref ColorUtils.LinearClear);
		}
		return result;
	}

	private void SpawnSegment(BoxComponentProxy box, Vector start, Vector end)
	{
		if (box != null)
		{
			UBoxComponent? boxComponent = box.BoxComponent;
			if (((boxComponent != null) ? new bool?(((UnrealObject)boxComponent).IsValid()) : ((bool?)null)) == true)
			{
				TrailSegment trailSegment = new TrailSegment();
				trailSegment.SpawnTime = Time.Instance.WorldTime;
				trailSegment.Start = Vector.Create((IVector)(object)start);
				trailSegment.End = Vector.Create((IVector)(object)end);
				trailSegment.Box = box;
				Segments?.Add(trailSegment);
				SegmentsSpawnTimeQueue?.Push(trailSegment);
				if (SundryModel.Instance.GetModuleDebugLevel("MovementTrailCollision") > 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("segment", trailSegment);
					buffer[1] = ("segments", Segments);
					instance.Info((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision SpawnSegment", (ReadOnlySpan<(string, object)>)buffer);
				}
				return;
			}
		}
		Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision SpawnSegment BoxComponent无效", default(ReadOnlySpan<(string, object)>));
	}

	private void ApplyCollisionSetup(UBoxComponent box)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (box != null && ((UnrealObject)box).IsValid())
		{
			UKuroTrailCollisionAsset? kuroTrailCollisionAsset = KuroTrailCollisionAsset;
			if (kuroTrailCollisionAsset != null && ((UnrealObject)kuroTrailCollisionAsset).IsValid())
			{
				((USceneComponent)box).SetMobility(TEnumAsByte<EComponentMobility>.op_Implicit(KuroTrailCollisionAsset.Mobility));
				((UPrimitiveComponent)box).SetCollisionProfileName(KuroTrailCollisionAsset.CollisionProfileName.Name, true);
				((UPrimitiveComponent)box).SetGenerateOverlapEvents(KuroTrailCollisionAsset.bGenerateOverlapEvents);
				((UPrimitiveComponent)box).bKuroOverlapNotify = KuroTrailCollisionAsset.bKuroOverlapNotify;
				((UPrimitiveComponent)box).bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap = KuroTrailCollisionAsset.bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap;
				((UPrimitiveComponent)box).bKuroPassiveCollision = KuroTrailCollisionAsset.bKuroPassiveCollision;
				if (KuroTrailCollisionAsset.bIgnoreOwner)
				{
					AActor? owner = Owner;
					if (owner != null && ((UnrealObject)owner).IsValid())
					{
						((UPrimitiveComponent)box).IgnoreActorWhenMoving(Owner, true);
					}
				}
				if (IgnoreInvoker)
				{
					AActor? invoker = Invoker;
					if (invoker != null && ((UnrealObject)invoker).IsValid())
					{
						((UPrimitiveComponent)box).IgnoreActorWhenMoving(Invoker, true);
					}
				}
				return;
			}
		}
		Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision ApplyCollisionSetup Box或者KuroTrailCollisionAsset无效", default(ReadOnlySpan<(string, object)>));
	}

	private void TrimByTTL(float nowMilliseconds)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		UKuroTrailCollisionAsset? kuroTrailCollisionAsset = KuroTrailCollisionAsset;
		if (kuroTrailCollisionAsset == null || !((UnrealObject)kuroTrailCollisionAsset).IsValid() || KuroTrailCollisionAsset.TTLSeconds < 0.0001f || Segments == null || Segments.Count <= 0)
		{
			return;
		}
		AActor? invoker = Invoker;
		if (invoker == null || !((UnrealObject)invoker).IsValid())
		{
			return;
		}
		AActor? owner = Owner;
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return;
		}
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(Invoker);
		if (entityByActor == null || !entityByActor.Valid)
		{
			return;
		}
		WorldEntity? entity = entityByActor.Entity;
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return;
		}
		BaseActorComponent baseActorComponent = ((Entity)entityByActor.Entity).CheckGetComponent<BaseActorComponent>();
		if (baseActorComponent == null)
		{
			return;
		}
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		FVectorDouble val = Owner.D_K2_GetActorLocation();
		commonTempVector.FromUeVector(ref val);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(baseActorComponent, MathUtils.Instance.CommonTempVector);
		double num = 2890000.0;
		double num2 = KuroTrailCollisionAsset.StepDistance * KuroTrailCollisionAsset.StepDistance;
		List<TrailSegment> list = new List<TrailSegment>();
		foreach (TrailSegment segment in Segments)
		{
			BoxComponentProxy? box = segment.Box;
			if (box != null)
			{
				UBoxComponent? boxComponent = box.BoxComponent;
				if (((boxComponent != null) ? new bool?(((UnrealObject)boxComponent).IsValid()) : ((bool?)null)) == true)
				{
					if (SundryModel.Instance.GetModuleDebugLevel("MovementTrailCollision") > 0)
					{
						Log.Instance.Info((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision TrimByTTL", new ReadOnlySpan<(string, object)>(("segment", (object)segment)));
						UKismetSystemLibrary.DrawDebugBox((UObject)(object)Owner, ((USceneComponent)segment.Box.BoxComponent).K2_GetComponentLocation(), segment.Box.BoxComponent.BoxExtent, ColorUtils.LinearGreen, ((USceneComponent)segment.Box.BoxComponent).K2_GetComponentRotation(), 0f, 0f);
					}
					MathUtils.Instance.CommonTempVector2.DeepCopy(segment.End);
					GravityUtils.Instance.ConvertToPlanarVectorForActor(baseActorComponent, MathUtils.Instance.CommonTempVector2);
					double num3 = Vector.DistSquared(MathUtils.Instance.CommonTempVector, MathUtils.Instance.CommonTempVector2);
					if (num3 > num)
					{
						list.Add(segment);
					}
					else if (DetectingWater && !Invoker.bHidden && num3 < num2)
					{
						segment.SpawnTime = nowMilliseconds;
					}
					else if ((double)nowMilliseconds - segment.SpawnTime > (double)(KuroTrailCollisionAsset.TTLSeconds * 1000f))
					{
						list.Add(segment);
					}
					continue;
				}
			}
			list.Add(segment);
		}
		foreach (TrailSegment item in list)
		{
			Recycle(item);
		}
	}

	public override void OnWaterDetectedStart()
	{
		HaveLast = false;
		DetectingWater = true;
		Log.Instance.Info((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision OnWaterDetectedStart", default(ReadOnlySpan<(string, object)>));
	}

	public override void OnWaterDetectedEnd()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!DetectingWater)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)73, "检查BroadcastWaterDetectedTick逻辑，未调用Start就开始End", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DetectingWater = false;
		Log.Instance.Info((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision OnWaterDetectedEnd", default(ReadOnlySpan<(string, object)>));
		AActor? invoker = Invoker;
		UMaterialParameterCollection? globalShaderParameters = RenderDataManager.Instance.GetGlobalShaderParameters();
		FName val = iceRiderPositionName;
		FLinearColor val2 = ((Segments == null || Segments.Count == 0) ? ColorUtils.LinearClear : ColorUtils.LinearBlack);
		UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)invoker, globalShaderParameters, val, ref val2);
	}

	public void OnWaterDetectedTick(double deltaTime, Vector location, Vector normal)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		if (!DetectingWater)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision 检查BroadcastWaterDetectedTick逻辑，未调用Start就开始Tick", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UKuroTrailCollisionAsset? kuroTrailCollisionAsset = KuroTrailCollisionAsset;
		if (kuroTrailCollisionAsset == null || !((UnrealObject)kuroTrailCollisionAsset).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision HandleWaterDetectedTick KuroTrailCollisionAsset无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AActor? invoker = Invoker;
		if (invoker == null || !((UnrealObject)invoker).IsValid())
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)73, "MovementTrailCollision HandleWaterDetectedTick Invoker无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (SundryModel.Instance.GetModuleDebugLevel("MovementTrailCollision") > 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("location", location);
			buffer[1] = ("normal", normal);
			instance.Info((ELogModule)83, (ELogAuthor)73, "OnWaterDetectedTick", (ReadOnlySpan<(string, object)>)buffer);
		}
		CurPos.DeepCopy(location);
		if (!HaveLast)
		{
			HaveLast = true;
			LastPos.DeepCopy(location);
			Vector val = Vector.Create((IVector)(object)Invoker.GetActorForwardVector());
			SpawnOrExtendSegment(CurPos.Subtraction(val, Vector.Create()), CurPos.Addition(val, Vector.Create()), normal);
			return;
		}
		double num = Vector.DistSquared(CurPos, LastPos);
		if (KuroTrailCollisionAsset.TeleportDistance > 0.0001f && num > (double)(KuroTrailCollisionAsset.TeleportDistance * KuroTrailCollisionAsset.TeleportDistance))
		{
			ResetTrail();
		}
		else if (!(KuroTrailCollisionAsset.StepDistance > 0.0001f) || !(num < (double)(KuroTrailCollisionAsset.StepDistance * KuroTrailCollisionAsset.StepDistance)))
		{
			SpawnOrExtendSegment(LastPos, CurPos, normal);
		}
	}

	public override void OnWaterDetectedTick(float deltaTime, Vector impactPoint, Vector impactNormal)
	{
		OnWaterDetectedTick(deltaTime, impactPoint, impactNormal);
	}

	static MovementTrailCollisionCapability()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
	}
}
