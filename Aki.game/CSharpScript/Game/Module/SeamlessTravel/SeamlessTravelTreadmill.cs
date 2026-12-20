using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.SeamlessTravel;

public class SeamlessTravelTreadmill
{
	protected class FloorMaterialParams
	{
		public FLinearColor Offset = new FLinearColor(0f, 0f, 0f, 0f);

		public float Alpha;

		public double AlphaDelta;

		private readonly SeamlessTravelTreadmill Owner;

		private UMaterialInstanceDynamic? Material;

		public Action? OnAppearStartHandle;

		public Action? OnAppearEndHandle;

		public Action? OnDisappearStartHandle;

		public Action? OnDisappearEndHandle;

		public FloorMaterialParams(SeamlessTravelTreadmill owner)
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Owner = owner;
		}

		public void Bind(UMaterialInstanceDynamic mat)
		{
			if (((UnrealObject)mat).IsValid() && Material == null)
			{
				Material = mat;
			}
		}

		public void Reset()
		{
			Offset.R = 0f;
			Offset.G = 0f;
			Alpha = 0f;
			AlphaDelta = 0.0;
			OnAppearStartHandle = null;
			OnAppearEndHandle = null;
			OnDisappearStartHandle = null;
			OnDisappearEndHandle = null;
		}

		public void Update(float deltaTime)
		{
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			if (!Owner.IsInit)
			{
				return;
			}
			if (AlphaDelta != 0.0)
			{
				if (OnAppearStartHandle != null && Alpha == 0f && AlphaDelta > 0.0)
				{
					OnAppearStartHandle();
				}
				else if (OnDisappearStartHandle != null && Alpha == 1f && AlphaDelta < 0.0)
				{
					OnDisappearStartHandle();
				}
				double num = AlphaDelta * (double)deltaTime * 0.0010000000474974513;
				Alpha = (float)MathUtils.Instance.Clamp((double)Alpha + num, 0.0, 1.0);
				UMaterialInstanceDynamic? material = Material;
				if (material != null)
				{
					material.SetScalarParameterValue(floorMeshMaterialAlphaParam, Alpha);
				}
				if (Alpha <= 0f || Alpha >= 1f)
				{
					if (OnAppearEndHandle != null && Alpha == 1f && AlphaDelta > 0.0)
					{
						OnAppearEndHandle();
					}
					else if (OnDisappearEndHandle != null && Alpha == 0f && AlphaDelta < 0.0)
					{
						OnDisappearEndHandle();
					}
					AlphaDelta = 0.0;
				}
			}
			if (IsVisible())
			{
				UMaterialInstanceDynamic? material2 = Material;
				if (material2 != null)
				{
					material2.SetVectorParameterValue(floorMeshMaterialOffsetParam, Offset);
				}
			}
		}

		public bool IsVisible()
		{
			return Alpha > 0f;
		}
	}

	private const string DEFAULT_FLOOR_MESH_PATH = "/Engine/BasicShapes/Plane.Plane";

	private static readonly FName floorMeshMaterialOffsetParam = new FName("Offset");

	private static readonly FName floorMeshMaterialAlphaParam = new FName("Alpha");

	private const float DEFAULT_APPEAR_ALPHA_DELTA = 0.5f;

	private const float DEFAULT_DISAPPEAR_ALPHA_DELTA = 0.5f;

	private const int DEFAULT_FLOOR_SCALE_X = 100;

	private const int DEFAULT_FLOOR_SCALE_Y = 100;

	private const int DEFAULT_FLOOR_SCALE_Z = 1;

	public const int DEFAULT_SEAMLESS_TRANSITION_HEIGHT = 2000000;

	protected CharacterActorComponent? ActorComp;

	protected SeamlessTravelContext? Context;

	protected AStaticMeshActor? Floor;

	protected Vector FloorExtend = Vector.Create();

	protected FloorMaterialParams? FloorMatParams;

	protected bool IsInitInternal;

	protected bool IsLockMove;

	protected bool IsActiveInternal;

	protected Vector LockOnLocation = Vector.Create();

	protected Vector LockOnGravityDirect = Vector.Create();

	protected Vector LocationDelta = Vector.Create();

	protected Vector TmpVector = Vector.Create();

	protected Transform TmpTransform = Transform.Create();

	protected Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected Rotator TmpRotator = Rotator.Create();

	public bool IsInit => IsInitInternal;

	public bool IsActive => IsActiveInternal;

	public void Init(SeamlessTravelContext config, Action<bool> callback)
	{
		ActorComp = Global.BaseCharacter?.CharacterActorComponent;
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)203, (ELogAuthor)51, "[万向跑步机]初始化失败，无效的ActorComp", new ReadOnlySpan<(string, object)>(("ActorName", (object)Global.BaseCharacter)));
			return;
		}
		IsActiveInternal = false;
		Context = config;
		if (IsInit)
		{
			callback(obj: true);
		}
		else
		{
			LoadFloor(callback);
		}
	}

	public void Tick(float delta)
	{
		if (!IsInit)
		{
			return;
		}
		AStaticMeshActor? floor = Floor;
		if (floor != null && ((UnrealObject)floor).IsValid())
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && ((EntityComponent)actorComp).Valid && IsActive)
			{
				ActorComp.ActorLocationProxy.Subtraction(LockOnLocation, LocationDelta);
				UpdateFloorMatUV(LocationDelta);
				LockActorMove();
				FloorMatParams?.Update(delta);
			}
		}
	}

	public void Destroy()
	{
		AStaticMeshActor? floor = Floor;
		if (floor != null && ((UnrealObject)floor).IsValid())
		{
			ActorSystem.Instance.Put("SeamlessTravelTreadmill.Destroy", (AActor)(object)Floor, (TClearFunction)null);
		}
		ActorComp = null;
		Context = null;
		Floor = null;
		FloorExtend.Reset();
		FloorMatParams = null;
		IsLockMove = false;
		IsActiveInternal = false;
		LockOnLocation.Reset();
		LocationDelta.Reset();
		TmpVector.Reset();
		TmpTransform.Reset();
		TmpQuat.Reset();
		TmpRotator.Reset();
	}

	public void Reset()
	{
		ActorComp = null;
		IsLockMove = false;
		IsActiveInternal = false;
		if (FloorMatParams != null)
		{
			FloorMatParams.Reset();
		}
		LockOnLocation.Reset();
		LocationDelta.Reset();
		TmpVector.Reset();
		TmpTransform.Reset();
		TmpQuat.Reset();
		TmpRotator.Reset();
	}

	protected void GetInitFloorTransform(Transform outTransform)
	{
		LockOnGravityDirect.Multiply((double)ActorComp.ScaledHalfHeight + FloorExtend.Z, TmpVector);
		TmpVector.AdditionEqual(LockOnLocation);
		outTransform.SetLocation((IVector)(object)TmpVector);
		TmpVector.Set(100.0, 100.0, 1.0);
		if (Context.FloorParams?.FloorScale != null)
		{
			TmpVector.DeepCopy(Context.FloorParams?.FloorScale);
		}
		outTransform.SetScale3D((IVector)(object)TmpVector);
		Quat val = Quat.Create(0.0, 0.0, 0.0, 1.0);
		Quat.FindBetween(Vector.DownVectorProxy, LockOnGravityDirect, TmpQuat);
		TmpQuat.Multiply(Rotator.ZeroRotatorProxy.Quaternion((Quat)null), val);
		outTransform.SetRotation((IQuat)(object)val);
	}

	protected void HandleFalseInit(Action<bool> callback)
	{
		callback(obj: false);
		IsInitInternal = true;
	}

	protected void LoadFloor(Action<bool> callback)
	{
		string meshPath = Context.FloorParams?.FloorMeshPath ?? "/Engine/BasicShapes/Plane.Plane";
		ResourceSystem.Instance.LoadAsync<UStaticMesh>(meshPath, (Action<UStaticMesh, string>)((UStaticMesh? result, string _) =>
		{
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			if (result == null || !((UnrealObject)result).IsValid())
			{
				HandleFalseInit(callback);
			}
			else
			{
				CharacterActorComponent? actorComp = ActorComp;
				if (actorComp != null)
				{
					TsBaseCharacter actor = actorComp.Actor;
					if (((actor != null) ? new bool?(((UnrealObject)actor).IsValid()) : ((bool?)null)) == true)
					{
						GetInitFloorTransform(TmpTransform);
						SeamlessTravelTreadmill seamlessTravelTreadmill = this;
						AActor val = ActorSystem.Instance.Get(AStaticMeshActor.StaticClass(), TmpTransform.ToUeTransform(), (AActor)(object)ActorComp.Actor, true);
						seamlessTravelTreadmill.Floor = (AStaticMeshActor?)(object)((val is AStaticMeshActor) ? val : null);
						AStaticMeshActor? floor = Floor;
						if (floor == null || !((UnrealObject)floor).IsValid())
						{
							HandleFalseInit(callback);
						}
						else
						{
							Vector scale3D = TmpTransform.GetScale3D();
							FBoxSphereBounds bounds = result.GetBounds();
							FloorExtend.X = (double)bounds.BoxExtent.X * scale3D.X;
							FloorExtend.Y = (double)bounds.BoxExtent.Y * scale3D.Y;
							FloorExtend.Z = bounds.BoxExtent.Z;
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("Bound", FloorExtend);
							buffer[1] = ("Path", meshPath);
							instance.Info((ELogModule)29, (ELogAuthor)51, "[万向跑步机]加载地板Mesh", (ReadOnlySpan<(string, object)>)buffer);
							((USceneComponent)Floor.StaticMeshComponent).SetMobility((EComponentMobility)2);
							Floor.StaticMeshComponent.SetStaticMesh(result);
							((UPrimitiveComponent)Floor.StaticMeshComponent).SetEnableGravity(false);
							LoadFloorMaterial(callback);
							if (Context.FloorParams == null)
							{
								((AActor)Floor).SetActorHiddenInGame(true);
							}
						}
						return;
					}
				}
				HandleFalseInit(callback);
			}
		}), (EResourceLoadPriority)100, "SeamlessTravel");
	}

	protected void LoadFloorMaterial(Action<bool> callback)
	{
		if (string.IsNullOrEmpty(Context.FloorParams?.FloorMaterialPath))
		{
			HandleFalseInit(callback);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)51, "[万向跑步机]没有配置材质，不加载", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FloorMatParams = new FloorMaterialParams(this);
		string matPath = Context.FloorParams.FloorMaterialPath;
		ResourceSystem.Instance.LoadAsync<UMaterialInstance>(matPath, (Action<UMaterialInstance, string>)((UMaterialInstance? result, string _) =>
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			if (result == null || !((UnrealObject)result).IsValid())
			{
				HandleFalseInit(callback);
			}
			else
			{
				AStaticMeshActor? floor = Floor;
				if (floor == null || !((UnrealObject)floor).IsValid())
				{
					HandleFalseInit(callback);
				}
				else
				{
					((UPrimitiveComponent)Floor.StaticMeshComponent).SetMaterial(0, (UMaterialInterface)(object)result);
					UMaterialInstanceDynamic val = ((UPrimitiveComponent)Floor.StaticMeshComponent).CreateDynamicMaterialInstance(0, (UMaterialInterface)(object)result, default(FName));
					if (val == null || !((UnrealObject)val).IsValid())
					{
						HandleFalseInit(callback);
					}
					else
					{
						callback(obj: true);
						IsInitInternal = true;
						FloorMatParams.Bind(val);
						((UPrimitiveComponent)Floor.StaticMeshComponent).SetMaterial(0, (UMaterialInterface)(object)val);
						Log.Instance.Info((ELogModule)29, (ELogAuthor)51, "[万向跑步机]加载地板材质", new ReadOnlySpan<(string, object)>(("Path", (object)matPath)));
					}
				}
			}
		}), (EResourceLoadPriority)100, "SeamlessTravel.Treadmill");
	}

	protected void UpdateFloorMatUV(Vector moveDelta)
	{
		if (IsLockMove && FloorMatParams != null)
		{
			double num = 2.0 * FloorExtend.X;
			double num2 = 2.0 * FloorExtend.Y;
			GetInitFloorTransform(TmpTransform);
			TmpTransform.GetRotation().Inverse(TmpQuat);
			TmpQuat.RotateVector(moveDelta, TmpVector);
			FloorMatParams.Offset.R += (float)(TmpVector.X % num / num);
			FloorMatParams.Offset.G += (float)(TmpVector.Y % num2 / num2);
		}
	}

	protected void LockActorMove()
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null && IsLockMove)
		{
			((EntityComponent)ActorComp).Entity.GetComponent<BaseGravityComponent>()?.SetGravityByPriority(0, (IVector)(object)LockOnGravityDirect, clearGround: true, -1f, withoutRotate: true);
			ActorComp.ActorLocationProxy.Subtraction(LockOnLocation, TmpVector);
			double num = Vector.DotProduct(TmpVector, LockOnGravityDirect);
			LockOnGravityDirect.Multiply(num, TmpVector);
			TmpVector.AdditionEqual(LockOnLocation);
			ActorComp.SetActorLocation(TmpVector.ToUeVector(false), "万向跑步机锁定位置");
		}
	}

	public void AppearEffect(Action callback)
	{
		if (FloorMatParams == null)
		{
			callback();
			return;
		}
		double alphaDelta = 0.5;
		SeamlessTravelFloorParams? floorParams = Context.FloorParams;
		if (floorParams != null && floorParams.FloorAppearTime > 0f)
		{
			alphaDelta = 1.0 / (double)Context.FloorParams.FloorAppearTime;
		}
		FloorMatParams.OnAppearEndHandle = callback;
		FloorMatParams.AlphaDelta = alphaDelta;
		IsActiveInternal = true;
	}

	public void DisappearEffect(Action callback)
	{
		if (FloorMatParams == null)
		{
			callback();
			return;
		}
		Action onDisappearEndHandle = () =>
		{
			callback();
			IsActiveInternal = false;
		};
		double num = 0.5;
		SeamlessTravelFloorParams? floorParams = Context.FloorParams;
		if (floorParams != null && floorParams.FloorDisappearTime > 0f)
		{
			num = 1.0 / (double)Context.FloorParams.FloorDisappearTime;
		}
		FloorMatParams.OnDisappearEndHandle = onDisappearEndHandle;
		FloorMatParams.AlphaDelta = 0.0 - num;
	}

	public void EnableLockMove(bool enable)
	{
		IsLockMove = enable;
	}

	public void ResetLockOnLocation(Vector? targetLocation = null, Vector? gravityDirect = null)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp != null)
		{
			if (targetLocation != null)
			{
				LockOnLocation.DeepCopy(targetLocation);
			}
			else
			{
				LockOnLocation.DeepCopy(ActorComp.ActorLocationProxy);
			}
			if (gravityDirect != null)
			{
				LockOnGravityDirect.DeepCopy(gravityDirect);
			}
			else
			{
				LockOnGravityDirect.DeepCopy(ActorComp.ActorGravityDirectProxy);
			}
			AStaticMeshActor? floor = Floor;
			if (floor != null && ((UnrealObject)floor).IsValid())
			{
				GetInitFloorTransform(TmpTransform);
				AStaticMeshActor? floor2 = Floor;
				FTransformDouble val = TmpTransform.ToUeTransform();
				((AActor)floor2).D_K2_SetActorTransform(ref val, false, ref WorldGlobal.SweepHitResult, true);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("LockLocation", LockOnLocation);
			ref(string, object) reference = ref buffer[1];
			AStaticMeshActor? floor3 = Floor;
			reference = ("FloorMeshLocation", (floor3 != null) ? new Nullable(((AActor)floor3).D_K2_GetActorLocation()) : ((Nullable)null));
			instance.Info((ELogModule)85, (ELogAuthor)51, "[万向跑步机]重置Lock位置", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void GetLockOnLocation(Vector outVec)
	{
		outVec.DeepCopy(LockOnLocation);
	}

	public AActor? GetFloorActor()
	{
		AStaticMeshActor? floor = Floor;
		if (floor == null || !((UnrealObject)floor).IsValid())
		{
			return null;
		}
		return (AActor?)(object)Floor;
	}

	static SeamlessTravelTreadmill()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
