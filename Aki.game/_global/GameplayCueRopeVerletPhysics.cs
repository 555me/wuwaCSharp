using System;
using System.Collections.Generic;
using UnrealEngine;

public class GameplayCueRopeVerletPhysics : GameplayCueBase
{
	private TsBaseCharacter? TargetActor;

	private string TargetSocketName = string.Empty;

	private List<FName>? Sockets;

	private URopeVerletComponent? RopeComponent;

	private AActor? RopeActor;

	private float FallbackForwardOffset;

	private bool FallbackFollowActor;

	private Nullable CachedFallbackPoint;

	private int LoadGeneration;

	private bool RopeReady;

	private const string STATIC_ROPE_DATA_ASSET_PATH = "/Game/Aki/Render/RuntimeBP/RopeEffectComponent/DA/StaticRopeVerletDA.StaticRopeVerletDA";

	private const string DYNAMIC_ROPE_DATA_ASSET_PATH = "/Game/Aki/Render/RuntimeBP/RopeEffectComponent/DA/DynamicRopeVerletDA.DynamicRopeVerletDA";

	protected override void OnInit()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		string[] array = CueConfig.Socket.Split('#');
		Sockets = new List<FName>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			Sockets.Add(FNameUtil.GetDynamicFName(text).Value);
		}
		FallbackFollowActor = ParseParamBool("FallbackFollowActor", defaultValue: false);
	}

	protected override void OnTick(float delta)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (RopeComponent == null || !RopeReady)
		{
			return;
		}
		if (((AActor)ActorInternal).bHidden)
		{
			AActor? ropeActor = RopeActor;
			if (ropeActor != null)
			{
				ropeActor.SetActorHiddenInGame(true);
			}
			return;
		}
		AActor? ropeActor2 = RopeActor;
		if (ropeActor2 != null)
		{
			ropeActor2.SetActorHiddenInGame(false);
		}
		RefreshTarget();
		FVector selfPoint = GetSelfPoint();
		FVector val = ComputeTargetPoint();
		RopeComponent.SetStartPosition(ref selfPoint);
		RopeComponent.SetEndPosition(ref val);
		if (!RopeComponent.bEnablePhysics)
		{
			RopeComponent.SimulatePhysics(delta);
		}
	}

	protected override void OnCreate()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		RefreshTarget();
		RopeActor = CreateRopeActor();
		if (RopeActor == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "创建物理绳索Actor失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UActorComponent componentByClass = RopeActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(URopeVerletComponent.StaticClass()));
		RopeComponent = (URopeVerletComponent?)(object)((componentByClass is URopeVerletComponent) ? componentByClass : null);
		if (RopeComponent == null)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "获取RopeVerletComponent失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		LoadGeneration++;
		LoadDataAssetAndSetup();
	}

	protected override void OnDestroy()
	{
		IsActive = false;
		RopeReady = false;
		LoadGeneration++;
		if (RopeActor != null)
		{
			ActorSystem.Instance.Put("GameplayCueRopeVerletPhysics.Destroy", RopeActor, (TClearFunction)null);
			RopeActor = null;
		}
		RopeComponent = null;
	}

	public new static bool IsSingleInstance()
	{
		return false;
	}

	private bool HasTarget()
	{
		TsBaseCharacter? targetActor = TargetActor;
		if (targetActor != null && ((UnrealObject)targetActor).IsValid())
		{
			return (object)TargetActor != ActorInternal;
		}
		return false;
	}

	private void RefreshTarget()
	{
		(TsBaseCharacter? Target, string Socket) tuple = ResolveLockOnOrSkillTarget();
		TsBaseCharacter item = tuple.Target;
		string item2 = tuple.Socket;
		TargetActor = item;
		TargetSocketName = item2;
	}

	private (TsBaseCharacter? Target, string Socket) ResolveLockOnOrSkillTarget()
	{
		EntityHandle entityHandle = null;
		string item = string.Empty;
		WorldEntity? entity = EntityHandle.Entity;
		CharacterLockOnComponent characterLockOnComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterLockOnComponent>() : null);
		WorldEntity? entity2 = EntityHandle.Entity;
		CharacterActorComponent characterActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
		if (characterLockOnComponent != null && characterActorComponent != null && characterActorComponent.IsAutonomousProxy)
		{
			entityHandle = characterLockOnComponent.GetCurrentTarget();
			item = characterLockOnComponent.GetCurrentTargetSocketName();
		}
		if (entityHandle != null)
		{
			WorldEntity? entity3 = entityHandle.Entity;
			if (((entity3 != null) ? new bool?(((ObjectBase)entity3).Valid) : ((bool?)null)) == true)
			{
				goto IL_00b5;
			}
		}
		WorldEntity? entity4 = EntityHandle.Entity;
		CharacterSkillComponent characterSkillComponent = ((entity4 != null) ? ((Entity)entity4).GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent != null)
		{
			entityHandle = characterSkillComponent.SkillTarget;
			item = characterSkillComponent.SkillTargetSocket;
		}
		goto IL_00b5;
		IL_00b5:
		if (entityHandle != null)
		{
			WorldEntity? entity5 = entityHandle.Entity;
			if (((entity5 != null) ? new bool?(((ObjectBase)entity5).Valid) : ((bool?)null)) == true)
			{
				return (Target: ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>()?.Actor, Socket: item);
			}
		}
		return (Target: null, Socket: string.Empty);
	}

	private FVector GetSelfPoint()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable socket = Sockets?[0];
		return GetMeshSocketLocation(ActorInternal, socket);
	}

	private FVector ComputeTargetPoint()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (!HasTarget())
		{
			if (!FallbackFollowActor && CachedFallbackPoint.HasValue)
			{
				return CachedFallbackPoint.Value;
			}
			return GetFallbackPoint();
		}
		TsBaseCharacter targetActor = TargetActor;
		USkeletalMeshComponent mesh = ((ACharacter)targetActor).Mesh;
		if (mesh == null)
		{
			return ((AActor)targetActor).K2_GetActorLocation();
		}
		Nullable val = ((!string.IsNullOrEmpty(TargetSocketName)) ? FNameUtil.GetDynamicFName(TargetSocketName) : Sockets?[1]);
		if (!val.HasValue || !((USceneComponent)mesh).DoesSocketExist(val.Value))
		{
			val = CharacterNameDefines.Instance.HIT_CASE_NAME;
		}
		return ((USceneComponent)mesh).GetSocketLocation(val.Value);
	}

	private FVector GetFallbackPoint()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		FVector val = ((AActor)ActorInternal).K2_GetActorLocation();
		FVector actorForwardVector = ((AActor)ActorInternal).GetActorForwardVector();
		float fallbackForwardOffset = FallbackForwardOffset;
		return new FVector(val.X + actorForwardVector.X * fallbackForwardOffset, val.Y + actorForwardVector.Y * fallbackForwardOffset, val.Z + actorForwardVector.Z * fallbackForwardOffset);
	}

	private static FVector GetMeshSocketLocation(ABaseCharacter actor, Nullable socket)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent mesh = ((ACharacter)actor).Mesh;
		if (socket.HasValue && mesh != null)
		{
			return ((USceneComponent)mesh).GetSocketLocation(socket.Value);
		}
		return ((AActor)actor).K2_GetActorLocation();
	}

	private void InitializeSpline(FVector point1, FVector point2)
	{
		URopeVerletComponent? ropeComponent = RopeComponent;
		((USplineComponent)ropeComponent).ClearSplinePoints(true);
		((USplineComponent)ropeComponent).AddSplinePoint(ref point1, (ESplineCoordinateSpace)1, false);
		((USplineComponent)ropeComponent).AddSplinePoint(ref point2, (ESplineCoordinateSpace)1, false);
		((USplineComponent)ropeComponent).UpdateSpline();
		ropeComponent.InitializeVerlet();
		ropeComponent.SetStartPosition(ref point1);
		ropeComponent.SetEndPosition(ref point2);
	}

	private AActor? CreateRopeActor()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Get(AActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
		if (val == null)
		{
			return null;
		}
		if (!(val.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(URopeVerletComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName)) is URopeVerletComponent))
		{
			ActorSystem.Instance.Put("GameplayCueRopeVerletPhysics.CreateFailed", val, (TClearFunction)null);
			return null;
		}
		return val;
	}

	private void LoadDataAssetAndSetup()
	{
		URopeVerletComponent comp = RopeComponent;
		if (comp == null)
		{
			return;
		}
		int generation = LoadGeneration;
		string daPath = (HasTarget() ? "/Game/Aki/Render/RuntimeBP/RopeEffectComponent/DA/DynamicRopeVerletDA.DynamicRopeVerletDA" : "/Game/Aki/Render/RuntimeBP/RopeEffectComponent/DA/StaticRopeVerletDA.StaticRopeVerletDA");
		ResourceSystem.Instance.LoadAsync<URopeVerletDataAsset>(daPath, (Action<URopeVerletDataAsset, string>)((URopeVerletDataAsset? dataAsset, string _) =>
		{
			if (generation == LoadGeneration && IsActive)
			{
				if (dataAsset == null || !((UnrealObject)dataAsset).IsValid())
				{
					Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "加载RopeVerletDataAsset失败", new ReadOnlySpan<(string, object)>(("Path", (object)daPath)));
				}
				else if (((UnrealObject)comp).IsValid() && comp == RopeComponent)
				{
					SetupRope(comp, dataAsset);
				}
			}
		}), 100, "js_undefined");
	}

	private void SetupRope(URopeVerletComponent rope, URopeVerletDataAsset dataAsset)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		rope.ApplyDataAsset(dataAsset);
		FallbackForwardOffset = dataAsset.FallbackForwardOffset;
		rope.bEnablePhysics = false;
		if (!HasTarget() && !FallbackFollowActor)
		{
			CachedFallbackPoint = GetFallbackPoint();
		}
		FVector selfPoint = GetSelfPoint();
		FVector point = ComputeTargetPoint();
		InitializeSpline(selfPoint, point);
		if (!string.IsNullOrEmpty(CueConfig.Path))
		{
			LoadNiagaraEffect(LoadGeneration);
		}
		RopeReady = true;
	}

	private void LoadNiagaraEffect(int generation)
	{
		if (RopeComponent == null || RopeActor == null)
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(CueConfig.Path, (Action<UNiagaraSystem, string>)((UNiagaraSystem? effectObject, string _) =>
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			if (generation == LoadGeneration && IsActive && effectObject != null && ((UnrealObject)effectObject).IsValid())
			{
				AActor? ropeActor = RopeActor;
				if (ropeActor != null && ((UnrealObject)ropeActor).IsValid())
				{
					UActorComponent val = RopeActor.AddComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNiagaraComponent.StaticClass()), false, ref MathUtils.Instance.DefaultTransform, false, default(FName));
					UNiagaraComponent val2 = (UNiagaraComponent)(object)((val is UNiagaraComponent) ? val : null);
					if (val2 == null)
					{
						Log.Instance.Error((ELogModule)35, (ELogAuthor)102, "创建NiagaraComponent失败", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						val2.SetAsset(effectObject, true);
						UKuroRenderingRuntimeBPPluginBPLibrary.SetNiagaraSplineComponent(val2, "NewSpline", (USplineComponent)(object)RopeComponent);
					}
				}
			}
		}), 100, "js_undefined");
	}

	private bool ParseParamBool(string key, bool defaultValue)
	{
		int parametersLength = CueConfig.ParametersLength;
		string text = key + "=";
		for (int i = 0; i < parametersLength; i++)
		{
			string text2 = CueConfig.Parameters(i);
			if (text2.StartsWith(text))
			{
				return text2.Substring(text.Length) == "1";
			}
		}
		return defaultValue;
	}
}
