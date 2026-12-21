using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public sealed class BattleBubbleVisualComponent : EntityComponent, IStaticVariableResetter
{
	private sealed class WorldRegions
	{
		public readonly List<BattleBubbleVisualComponent> Slots = new List<BattleBubbleVisualComponent>(3);

		public readonly FLinearColor[] Spheres = new FLinearColor[3];

		public readonly FLinearColor[] Planes = new FLinearColor[3];

		public int WrittenCount;

		public long ViewFrame = -1L;

		public Nullable ViewPosition;

		public Nullable LastSelectionPosition;
	}

	private const string MPC_PATH = "/Game/Aki/Render/RuntimeBP/PCG/EasyWater/System/Materials/ParameterCollections/MPC_EasyWaterscape.MPC_EasyWaterscape";

	private const string MESH_PATH = "/Game/Aki/Effect/Mesh/Scene/Mod_SL_4_0_Bubble_26001.Mod_SL_4_0_Bubble_26001";

	private const string NIAGARA_PATH = "/Game/Aki/Effect/DataAsset/Niagara/BigWorld/4_0BFLSM/DA_FX_SL_4_0_BFLSM_Bubble_Sphere.DA_FX_SL_4_0_BFLSM_Bubble_Sphere";

	private const string EFFECT_PATH = "/Game/Aki/Effect/EffectGroup/BigWorld/4_0BFLSM/DA_FX_Group_SL_4_0_BFLSM_Bubble_Sphere.DA_FX_Group_SL_4_0_BFLSM_Bubble_Sphere";

	private const float SHELL_SCALE = 0.6047889f;

	private const float BOUNDS_SCALE = 1.25f;

	private const float EPSILON = 0.0001f;

	private const int MAX_BUBBLES = 3;

	private const double PRIMARY_SWITCH_DISTANCE = 2.0;

	private static Dictionary<UWorld, WorldRegions>? Publishers;

	private UWorld? World;

	private UMaterialParameterCollection? Collection;

	private BattleBubbleComponent? Bubble;

	private AActor? Owner;

	private FVector BoundsMin;

	private FVector BoundsMax;

	private bool IsTracking;

	private bool HasShapeCache;

	private FTransformDouble ShapeTransform;

	private FIntVector ShapeOrigin;

	private FLinearColor CachedSphere;

	private FLinearColor CachedPlane;

	private bool IsShellTransformPending;

	private int PublishedSlot = -1;

	private FLinearColor PublishedSphere;

	private FLinearColor PublishedPlane;

	private FVectorDouble WorldCenter;

	private FVectorDouble WorldBottom;

	private int EffectHandle;

	private int ClosingEffectHandle;

	private float ShellEndTime;

	private bool Listening;

	private bool ShellRequested;

	private UStaticMeshComponent? HiddenDome;

	private UStaticMeshComponent? HiddenPlane;

	private UStaticMeshComponent? HiddenDomeOutward;

	private UStaticMeshComponent? HiddenPlaneOutward;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(BattleBubbleComponent),
		typeof(BaseActorComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedAfterTickInternal => true;

	static BattleBubbleVisualComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Publishers = new Dictionary<UWorld, WorldRegions>();
	}

	public static void ResetStaticDefaultValue()
	{
		Publishers = null;
	}

	protected override bool OnStart()
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		Bubble = ((EntityComponent)this).Entity.GetComponent<BattleBubbleComponent>();
		Owner = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>()?.Owner;
		AActor? owner = Owner;
		World = ((owner != null && ((UnrealObject)owner).IsValid()) ? UObjectGlobals.GetWorld((UObject)(object)Owner) : null);
		if (Bubble != null)
		{
			AActor? owner2 = Owner;
			if (owner2 != null && ((UnrealObject)owner2).IsValid())
			{
				UWorld? world = World;
				if (world != null && ((UnrealObject)world).IsValid())
				{
					Collection = ResourceSystem.Instance.Load<UMaterialParameterCollection>("/Game/Aki/Render/RuntimeBP/PCG/EasyWater/System/Materials/ParameterCollections/MPC_EasyWaterscape.MPC_EasyWaterscape", "js_undefined");
					UStaticMesh val = ResourceSystem.Instance.Load<UStaticMesh>("/Game/Aki/Effect/Mesh/Scene/Mod_SL_4_0_Bubble_26001.Mod_SL_4_0_Bubble_26001", "js_undefined");
					UEffectModelNiagara val2 = ResourceSystem.Instance.Load<UEffectModelNiagara>("/Game/Aki/Effect/DataAsset/Niagara/BigWorld/4_0BFLSM/DA_FX_SL_4_0_BFLSM_Bubble_Sphere.DA_FX_SL_4_0_BFLSM_Bubble_Sphere", "js_undefined");
					UMaterialParameterCollection? collection = Collection;
					FKuroCurveFloat val3 = default;
					if (collection == null || !((UnrealObject)collection).IsValid() || val == null || !((UnrealObject)val).IsValid() || val2 == null || !((UnrealObject)val2).IsValid() || !val2.FloatParameters.TryGetValue(new FName("Size"), ref val3) || val3.bUseCurve || !float.IsFinite(val3.Constant) || val3.Constant <= 0f)
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)6, "水泡表现资源无效，Niagara Size 必须为正的常量", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
						Collection = null;
						return true;
					}
					FBox boundingBox = val.GetBoundingBox();
					ShellEndTime = ((UEffectModelBase)val2).EndTime;
					BoundsMin = (ref boundingBox.Min) * (val3.Constant * 1.25f);
					BoundsMax = (ref boundingBox.Max) * (val3.Constant * 1.25f);
					EventSystem.Instance.Add<int, bool>(EEventName.OnSetActorHidden, OnOwnerVisibilityChanged);
					Listening = true;
					HideGameplayMesh();
					RefreshRegistration();
					return true;
				}
			}
		}
		return true;
	}

	protected override void OnEnable()
	{
		RefreshRegistration();
	}

	protected override void OnDisable(string reason)
	{
		Unregister();
	}

	protected override bool OnEnd()
	{
		if (Listening)
		{
			EventSystem.Instance.Remove(EEventName.OnSetActorHidden, (Delegate)new Action<int, bool>(OnOwnerVisibilityChanged));
		}
		Listening = false;
		Unregister(immediately: true);
		Collection = null;
		Bubble = null;
		Owner = null;
		HiddenDome = null;
		HiddenPlane = null;
		HiddenDomeOutward = null;
		HiddenPlaneOutward = null;
		World = null;
		return true;
	}

	private void OnOwnerVisibilityChanged(int entityId, bool visible)
	{
		if (entityId == ((ObjectBase)((EntityComponent)this).Entity).Id)
		{
			if (visible)
			{
				RefreshRegistration();
			}
			else
			{
				Unregister();
			}
		}
	}

	private void RefreshRegistration()
	{
		if (((EntityComponent)this).Active && Publishers != null && Collection != null)
		{
			UWorld? world = World;
			if (world != null && ((UnrealObject)world).IsValid())
			{
				AActor? owner = Owner;
				if (owner != null && ((UnrealObject)owner).IsValid() && !Owner.bHidden)
				{
					IsTracking = true;
					HideGameplayMesh();
					UpdateShape();
					return;
				}
			}
		}
		Unregister();
	}

	private void Unregister(bool immediately = false)
	{
		IsTracking = false;
		HasShapeCache = false;
		StopShell(immediately);
		ReleaseRegion();
	}

	protected override void OnAfterTick(float delta)
	{
		if (IsTracking)
		{
			HideGameplayMesh();
			UpdateShape();
		}
	}

	private void HideGameplayMesh()
	{
		Hide(Bubble?.DomeMeshComp, ref HiddenDome);
		Hide(Bubble?.PlaneMeshComp, ref HiddenPlane);
		Hide(Bubble?.DomeOutwardMeshComp, ref HiddenDomeOutward);
		Hide(Bubble?.PlaneOutwardMeshComp, ref HiddenPlaneOutward);
		static void Hide(UStaticMeshComponent? comp, ref UStaticMeshComponent? hidden)
		{
			if (comp != null && ((UnrealObject)comp).IsValid() && comp != hidden)
			{
				((USceneComponent)comp).SetVisibility(false, true);
				hidden = comp;
			}
		}
	}

	private void UpdateShape()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = World;
		if (world != null && ((UnrealObject)world).IsValid())
		{
			AActor? owner = Owner;
			if (owner != null && ((UnrealObject)owner).IsValid() && Bubble != null)
			{
				UStaticMeshComponent domeMeshComp = Bubble.DomeMeshComp;
				FTransformDouble val;
				float num;
				if (domeMeshComp != null && ((UnrealObject)domeMeshComp).IsValid())
				{
					val = ((USceneComponent)domeMeshComp).D_K2_GetComponentToWorld();
					num = 0.060478892f;
				}
				else
				{
					val = Owner.D_GetTransform();
					num = 0.6047889f * Bubble.SphereRadius / 3000f;
				}
				FVector scale3D = val.GetScale3D();
				FVector val2 = (ref scale3D) * num;
				FQuat rotation = val.GetRotation();
				FVectorDouble location = val.GetLocation();
				FTransformDouble right = new FTransformDouble(ref rotation, ref location, ref val2);
				FIntVector worldOriginLocation = UGameplayStatics.GetWorldOriginLocation((UObject)(object)World);
				bool flag = !HasShapeCache || !SameTransform(in ShapeTransform, in right);
				bool flag2 = !HasShapeCache || ShapeOrigin.X != worldOriginLocation.X || ShapeOrigin.Y != worldOriginLocation.Y || ShapeOrigin.Z != worldOriginLocation.Z;
				FLinearColor sphere = CachedSphere;
				FLinearColor plane = CachedPlane;
				if (flag | flag2)
				{
					if (!TryGetRegion(in right, FVectorDouble.op_Implicit(ref val2), out sphere, out plane))
					{
						HasShapeCache = false;
						StopShell(immediately: true);
						ReleaseRegion();
						return;
					}
					ShapeTransform = right;
					ShapeOrigin = worldOriginLocation;
					CachedSphere = sphere;
					CachedPlane = plane;
					HasShapeCache = true;
				}
				if (!TryPublishRegion(in sphere, in plane, flag | flag2))
				{
					return;
				}
				IsShellTransformPending |= flag;
				if (!ShellRequested)
				{
					StopClosingShell();
					ShellRequested = true;
					EffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)World, new Nullable(right), "/Game/Aki/Effect/EffectGroup/BigWorld/4_0BFLSM/DA_FX_Group_SL_4_0_BFLSM_Bubble_Sphere.DA_FX_Group_SL_4_0_BFLSM_Bubble_Sphere", "BattleBubbleVisualComponent", new EffectContext(((ObjectBase)((EntityComponent)this).Entity).Id, (UObject?)(object)Owner));
					IsShellTransformPending = false;
				}
				else if (IsShellTransformPending && EffectSystem.Instance.IsValid(EffectHandle))
				{
					OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(EffectHandle);
					if (effectActor.HasValue)
					{
						FHitResult sweepHitResult = WorldGlobal.SweepHitResult;
						effectActor.D_K2_SetActorTransform(in right, bSweep: false, ref sweepHitResult, bTeleport: true);
						IsShellTransformPending = false;
					}
				}
				return;
			}
		}
		Unregister(immediately: true);
	}

	private bool TryGetRegion(in FTransformDouble transform, in FVectorDouble scale, out FLinearColor sphere, out FLinearColor plane)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		sphere = default;
		plane = default;
		double num = Math.Max(Math.Abs(scale.X), Math.Max(Math.Abs(scale.Y), Math.Abs(scale.Z)));
		double num2 = Math.Min(Math.Abs(scale.X), Math.Min(Math.Abs(scale.Y), Math.Abs(scale.Z)));
		float num3 = Math.Max(BoundsMax.X - BoundsMin.X, BoundsMax.Y - BoundsMin.Y) * 0.5f;
		float num4 = BoundsMax.Z - BoundsMin.Z;
		if (!double.IsFinite(num) || !double.IsFinite(num2) || num2 <= 9.999999747378752E-05 || num - num2 > num * 9.999999747378752E-05 || num3 <= 0.0001f || num4 <= 0.0001f)
		{
			return false;
		}
		float num5 = ((num4 < num3) ? ((num3 * num3 + num4 * num4) / (2f * num4)) : num3);
		FVectorDouble val = new FVectorDouble((double)(BoundsMin.X + BoundsMax.X) * 0.5, (double)(BoundsMin.Y + BoundsMax.Y) * 0.5, (double)(BoundsMax.Z - num5));
		FVectorDouble val2 = new FVectorDouble(val.X, val.Y, (double)BoundsMin.Z);
		WorldCenter = UKismetMathLibrary.D_TransformLocation(ref transform, val);
		WorldBottom = UKismetMathLibrary.D_TransformLocation(ref transform, val2);
		FVector val3 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)World, WorldCenter);
		FVector val4 = UKismetMathLibrary.WD_WorldToLocal((UObject)(object)World, WorldBottom);
		FQuat rotation = transform.GetRotation();
		FVector upVector = rotation.GetUpVector();
		FVector val5 = (ref upVector) * (float)Math.Sign(scale.Z);
		sphere = new FLinearColor(val3.X, val3.Y, val3.Z, (float)((double)num5 * num));
		plane = new FLinearColor(val5.X, val5.Y, val5.Z, val5.X * val4.X + val5.Y * val4.Y + val5.Z * val4.Z);
		if (float.IsFinite(sphere.R) && float.IsFinite(sphere.G) && float.IsFinite(sphere.B) && float.IsFinite(sphere.A) && sphere.A > 0f && float.IsFinite(plane.R) && float.IsFinite(plane.G) && float.IsFinite(plane.B))
		{
			return float.IsFinite(plane.A);
		}
		return false;
	}

	private bool TryPublishRegion(in FLinearColor sphere, in FLinearColor plane, bool geometryChanged)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (World == null || Publishers == null)
		{
			return false;
		}
		if (!Publishers.TryGetValue(World, out WorldRegions value))
		{
			value = new WorldRegions();
			Publishers.Add(World, value);
		}
		List<BattleBubbleVisualComponent> slots = value.Slots;
		bool flag = PublishedSlot < 0 || PublishedSlot >= slots.Count || slots[PublishedSlot] != this;
		if (flag)
		{
			if (slots.Count == 3)
			{
				return false;
			}
			PublishedSlot = slots.Count;
			slots.Add(this);
		}
		bool flag2 = (flag | geometryChanged) || !SameVector(in sphere, in PublishedSphere) || !SameVector(in plane, in PublishedPlane);
		PublishedSphere = sphere;
		PublishedPlane = plane;
		if (flag2 || PublishedSlot == 0)
		{
			UpdateSlots(value, flag2);
		}
		return true;
	}

	private void UpdateSlots(WorldRegions regions, bool shapesChanged)
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		List<BattleBubbleVisualComponent> slots = regions.Slots;
		if (slots.Count > 1)
		{
			UWorld? world = World;
			if (world != null && ((UnrealObject)world).IsValid())
			{
				long frameCount = UKismetSystemLibrary.GetFrameCount();
				if (regions.ViewFrame != frameCount)
				{
					regions.ViewFrame = frameCount;
					regions.ViewPosition = null;
					APlayerController playerController = UGameplayStatics.GetPlayerController((UObject)(object)World, 0);
					if (playerController != null && ((UnrealObject)playerController).IsValid() && ((AController)playerController).IsLocalController())
					{
						APlayerCameraManager playerCameraManager = playerController.PlayerCameraManager;
						if (playerCameraManager != null && ((UnrealObject)playerCameraManager).IsValid())
						{
							regions.ViewPosition = playerCameraManager.D_GetCameraLocation();
						}
					}
				}
				if (regions.ViewPosition.HasValue && (shapesChanged || !regions.LastSelectionPosition.HasValue || !SamePosition(regions.ViewPosition.Value, regions.LastSelectionPosition.Value)))
				{
					FVectorDouble position = regions.ViewPosition.Value;
					int num = FindNearestSlot(slots, in position);
					regions.LastSelectionPosition = position;
					if (num > 0)
					{
						BattleBubbleVisualComponent value = slots[0];
						slots[0] = slots[num];
						slots[num] = value;
						slots[0].PublishedSlot = 0;
						slots[num].PublishedSlot = num;
						shapesChanged = true;
					}
				}
			}
		}
		if (!shapesChanged)
		{
			return;
		}
		for (int i = 0; i < Math.Max(slots.Count, regions.WrittenCount); i++)
		{
			FLinearColor right = ((i < slots.Count) ? slots[i].PublishedSphere : default(FLinearColor));
			FLinearColor right2 = ((i < slots.Count) ? slots[i].PublishedPlane : default(FLinearColor));
			bool flag = !SameVector(in regions.Spheres[i], in right);
			bool flag2 = !SameVector(in regions.Planes[i], in right2);
			if (flag | flag2)
			{
				WriteRegion(i, in right, in right2, flag, flag2);
			}
			regions.Spheres[i] = right;
			regions.Planes[i] = right2;
		}
		if (regions.WrittenCount != slots.Count)
		{
			WriteCount(slots.Count);
			regions.WrittenCount = slots.Count;
		}
	}

	private static int FindNearestSlot(List<BattleBubbleVisualComponent> slots, in FVectorDouble position)
	{
		double regionDistanceSquared = slots[0].GetRegionDistanceSquared(in position);
		if (regionDistanceSquared == 0.0)
		{
			return 0;
		}
		int num = 0;
		double num2 = regionDistanceSquared;
		for (int i = 1; i < slots.Count; i++)
		{
			double regionDistanceSquared2 = slots[i].GetRegionDistanceSquared(in position);
			if (regionDistanceSquared2 < num2)
			{
				num = i;
				num2 = regionDistanceSquared2;
			}
		}
		if (num == 0 || num2 == 0.0)
		{
			return num;
		}
		if (!(Math.Sqrt(num2) + 2.0 < Math.Sqrt(regionDistanceSquared)))
		{
			return 0;
		}
		return num;
	}

	private double GetRegionDistanceSquared(in FVectorDouble position)
	{
		double num = position.X - WorldCenter.X;
		double num2 = position.Y - WorldCenter.Y;
		double num3 = position.Z - WorldCenter.Z;
		double num4 = PublishedSphere.A;
		double num5 = num * num + num2 * num2 + num3 * num3;
		double num6 = Math.Sqrt((double)PublishedPlane.R * (double)PublishedPlane.R + (double)PublishedPlane.G * (double)PublishedPlane.G + (double)PublishedPlane.B * (double)PublishedPlane.B);
		if (num6 <= 9.999999747378752E-05)
		{
			return double.PositiveInfinity;
		}
		double num7 = (num * (double)PublishedPlane.R + num2 * (double)PublishedPlane.G + num3 * (double)PublishedPlane.B) / num6;
		double num8 = ((WorldBottom.X - WorldCenter.X) * (double)PublishedPlane.R + (WorldBottom.Y - WorldCenter.Y) * (double)PublishedPlane.G + (WorldBottom.Z - WorldCenter.Z) * (double)PublishedPlane.B) / num6;
		if (num5 <= num4 * num4 && num7 >= num8)
		{
			return 0.0;
		}
		double num9 = Math.Sqrt(num5);
		if (num9 > num4 && num7 * num4 / num9 >= num8)
		{
			double num10 = num9 - num4;
			return num10 * num10;
		}
		double num11 = Math.Sqrt(Math.Max(num4 * num4 - num8 * num8, 0.0));
		double num12 = Math.Max(Math.Sqrt(Math.Max(num5 - num7 * num7, 0.0)) - num11, 0.0);
		double num13 = num7 - num8;
		return num12 * num12 + num13 * num13;
	}

	private static bool SamePosition(in FVectorDouble left, in FVectorDouble right)
	{
		if (left.X == right.X && left.Y == right.Y)
		{
			return left.Z == right.Z;
		}
		return false;
	}

	private static bool SameTransform(in FTransformDouble left, in FTransformDouble right)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		FQuat rotation = left.GetRotation();
		FQuat rotation2 = right.GetRotation();
		if (SamePosition(left.GetLocation(), right.GetLocation()))
		{
			FVector scale3D = left.GetScale3D();
			FVectorDouble left2 = FVectorDouble.op_Implicit(ref scale3D);
			FVector scale3D2 = right.GetScale3D();
			if (SamePosition(in left2, FVectorDouble.op_Implicit(ref scale3D2)) && rotation.X == rotation2.X && rotation.Y == rotation2.Y && rotation.Z == rotation2.Z)
			{
				return rotation.W == rotation2.W;
			}
		}
		return false;
	}

	private static bool SameVector(in FLinearColor left, in FLinearColor right)
	{
		if (left.R == right.R && left.G == right.G && left.B == right.B)
		{
			return left.A == right.A;
		}
		return false;
	}

	private void ReleaseRegion()
	{
		int publishedSlot = PublishedSlot;
		PublishedSlot = -1;
		if (publishedSlot >= 0 && World != null && Publishers != null && Publishers.TryGetValue(World, out WorldRegions value) && publishedSlot < value.Slots.Count && value.Slots[publishedSlot] == this)
		{
			List<BattleBubbleVisualComponent> slots = value.Slots;
			int num = slots.Count - 1;
			if (publishedSlot != num)
			{
				BattleBubbleVisualComponent battleBubbleVisualComponent = (slots[publishedSlot] = slots[num]);
				battleBubbleVisualComponent.PublishedSlot = publishedSlot;
			}
			slots.RemoveAt(num);
			UpdateSlots(value, shapesChanged: true);
			if (slots.Count == 0)
			{
				Publishers.Remove(World);
			}
		}
	}

	private void WriteCount(int count)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = World;
		if (world != null && ((UnrealObject)world).IsValid())
		{
			UMaterialParameterCollection? collection = Collection;
			if (collection != null && ((UnrealObject)collection).IsValid())
			{
				UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)World, Collection, new FName("CombatBubbleCount"), (float)count);
			}
		}
	}

	private void WriteRegion(int slot, in FLinearColor sphere, in FLinearColor plane, bool writeSphere, bool writePlane)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = World;
		if (world == null || !((UnrealObject)world).IsValid())
		{
			return;
		}
		UMaterialParameterCollection? collection = Collection;
		if (collection != null && ((UnrealObject)collection).IsValid())
		{
			string text;
			string text2;
			switch (slot)
			{
			case 0:
				text = "CombatBubbleSphere";
				text2 = "CombatBubbleCapPlane";
				break;
			case 1:
				text = "CombatBubbleSphere2";
				text2 = "CombatBubbleCapPlane2";
				break;
			default:
				text = "CombatBubbleSphere3";
				text2 = "CombatBubbleCapPlane3";
				break;
			}
			if (writeSphere)
			{
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)World, Collection, new FName(text), ref sphere);
			}
			if (writePlane)
			{
				UKismetMaterialLibrary.SetVectorParameterValue((UObject)(object)World, Collection, new FName(text2), ref plane);
			}
		}
	}

	private void StopShell(bool immediately)
	{
		if (immediately)
		{
			StopClosingShell();
		}
		int effectHandle = EffectHandle;
		EffectHandle = 0;
		ShellRequested = false;
		if (!EffectSystem.Instance.IsValid(effectHandle))
		{
			return;
		}
		if (!immediately)
		{
			UEffectModelBase effectModel = EffectSystem.Instance.GetEffectModel(effectHandle);
			if (effectModel != null && ShellEndTime > effectModel.EndTime)
			{
				UKuroEffectSystemFunctionLibrary.SetThreeStageTime(effectHandle, effectModel.StartTime, effectModel.LoopTime, ShellEndTime, false);
			}
			ClosingEffectHandle = effectHandle;
			EffectSystem.Instance.AddFinishCallback(effectHandle, OnShellFinished);
		}
		EffectSystem.Instance.StopEffectById(effectHandle, "BattleBubbleVisualComponent.Close", immediately);
	}

	private void OnShellFinished(int handle)
	{
		if (ClosingEffectHandle == handle)
		{
			ClosingEffectHandle = 0;
		}
	}

	private void StopClosingShell()
	{
		int closingEffectHandle = ClosingEffectHandle;
		ClosingEffectHandle = 0;
		if (EffectSystem.Instance.IsValid(closingEffectHandle))
		{
			EffectSystem.Instance.RemoveFinishCallback(closingEffectHandle, OnShellFinished);
			EffectSystem.Instance.StopEffectById(closingEffectHandle, "BattleBubbleVisualComponent.CancelClose", immediately: true);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BattleBubbleVisualComponent battleBubbleVisualComponent = (BattleBubbleVisualComponent)(object)componentTemplate;
		if (battleBubbleVisualComponent.World == null)
		{
			World = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)World), "World"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.Collection == null)
		{
			Collection = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Collection), "Collection"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.Bubble == null)
		{
			Bubble = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Bubble), "Bubble"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.Owner == null)
		{
			Owner = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Owner), "Owner"))
		{
			return false;
		}
		BoundsMin = battleBubbleVisualComponent.BoundsMin;
		BoundsMax = battleBubbleVisualComponent.BoundsMax;
		IsTracking = battleBubbleVisualComponent.IsTracking;
		HasShapeCache = battleBubbleVisualComponent.HasShapeCache;
		ShapeTransform = battleBubbleVisualComponent.ShapeTransform;
		ShapeOrigin = battleBubbleVisualComponent.ShapeOrigin;
		CachedSphere = battleBubbleVisualComponent.CachedSphere;
		CachedPlane = battleBubbleVisualComponent.CachedPlane;
		IsShellTransformPending = battleBubbleVisualComponent.IsShellTransformPending;
		PublishedSlot = battleBubbleVisualComponent.PublishedSlot;
		PublishedSphere = battleBubbleVisualComponent.PublishedSphere;
		PublishedPlane = battleBubbleVisualComponent.PublishedPlane;
		WorldCenter = battleBubbleVisualComponent.WorldCenter;
		WorldBottom = battleBubbleVisualComponent.WorldBottom;
		EffectHandle = battleBubbleVisualComponent.EffectHandle;
		ClosingEffectHandle = battleBubbleVisualComponent.ClosingEffectHandle;
		ShellEndTime = battleBubbleVisualComponent.ShellEndTime;
		Listening = battleBubbleVisualComponent.Listening;
		ShellRequested = battleBubbleVisualComponent.ShellRequested;
		if (battleBubbleVisualComponent.HiddenDome == null)
		{
			HiddenDome = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenDome), "HiddenDome"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.HiddenPlane == null)
		{
			HiddenPlane = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenPlane), "HiddenPlane"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.HiddenDomeOutward == null)
		{
			HiddenDomeOutward = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenDomeOutward), "HiddenDomeOutward"))
		{
			return false;
		}
		if (battleBubbleVisualComponent.HiddenPlaneOutward == null)
		{
			HiddenPlaneOutward = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HiddenPlaneOutward), "HiddenPlaneOutward"))
		{
			return false;
		}
		return true;
	}
}
