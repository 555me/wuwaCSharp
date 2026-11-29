using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class SceneObjectWaterEffect
{
	private const string PROFILE_KEY = "SceneObjectWaterEffect_Update";

	public SWaterEffectObject? Config;

	public USceneComponent? ActorToAttach;

	public bool IsReady;

	protected float Radius;

	protected Nullable Transform;

	protected string Effect = "";

	protected bool TriggerOnce;

	protected bool EnableSurfaceEffect;

	protected string WaterSurfaceEffect = "";

	protected float TimeAfterSurfaceEffectStop;

	private UTraceSphereElement? SphereTrace;

	protected int Handle;

	protected int SurfaceHandle;

	protected bool WasHitWater;

	protected Vector? LastPosition;

	protected double WaterHeight;

	protected Nullable TempUeVector;

	protected Vector? TempVector;

	protected Vector? TempVector1;

	protected Vector? TempPosition;

	public bool IsEnabled;

	private void InitTraceInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement val = new UTraceSphereElement();
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val).bIsSingle = false;
		((UTraceBaseElement)val).bIgnoreSelf = true;
		val.Radius = Radius;
		((UTraceBaseElement)val).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		if (EffectGlobal.Instance.SceneObjectWaterEffectShowDebugTrace)
		{
			((UTraceBaseElement)val).DrawTime = 5f;
			TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)val, ColorUtils.LinearGreen);
			TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)val, ColorUtils.LinearRed);
			((UTraceBaseElement)val).SetDrawDebugTrace((EDrawDebugTrace)2);
		}
		else
		{
			((UTraceBaseElement)val).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
		SphereTrace = val;
	}

	public void Start(SWaterEffectObject? config, USceneComponent? actorToAttach)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealScriptStructProxy)(object)config == (UnrealScriptStructProxy)null) && actorToAttach != null)
		{
			Config = config;
			ActorToAttach = actorToAttach;
			Radius = Config.Radius;
			FTransformDouble value = UKismetMathLibrary.Conv_TransformToTransformDouble(Config.Transform);
			Transform = value;
			Effect = ((FSoftObjectPtr)Config.Effect).ToAssetPathName();
			TriggerOnce = Config.TriggerOnce;
			EnableSurfaceEffect = Config.EnableSurfaceEffect;
			TimeAfterSurfaceEffectStop = Config.TimeAfterSurfaceEffectStop;
			if (!TriggerOnce && EnableSurfaceEffect)
			{
				WaterSurfaceEffect = ((FSoftObjectPtr)Config.WaterSurfaceEffect).ToAssetPathName();
			}
			TempUeVector = new FVector();
			TempVector = Vector.Create();
			TempVector1 = Vector.Create();
			TempPosition = Vector.Create();
			LastPosition = Vector.Create();
			IsReady = true;
			InitTraceInfo();
			Log.Instance.Info((ELogModule)79, (ELogAuthor)26, "SceneObjectWaterEffect Start", default(ReadOnlySpan<(string, object)>));
		}
	}

	protected void GetActorLocation()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Vector? tempVector = TempVector;
		FVectorDouble val = ActorToAttach.D_K2_GetComponentLocation();
		tempVector.FromUeVector(ref val);
	}

	public void AfterRegistered()
	{
		if (IsReady)
		{
			WasHitWater = false;
			GetActorLocation();
			LastPosition.DeepCopy(TempVector);
			IsEnabled = true;
		}
	}

	public void BeforeUnregistered()
	{
		if (IsEnabled)
		{
			StopEffect();
			IsEnabled = false;
		}
	}

	public void Update(float deltaSeconds)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		if (!IsEnabled)
		{
			return;
		}
		USceneComponent? actorToAttach = ActorToAttach;
		if (actorToAttach == null || !((UnrealObject)actorToAttach).IsValid())
		{
			return;
		}
		bool flag = false;
		GetActorLocation();
		UTraceSphereElement sphereTrace = SphereTrace;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)LastPosition);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)sphereTrace, (IVector)(object)TempVector);
		bool flag2 = TraceElementCommon.Instance.SphereTrace(sphereTrace, "SceneObjectWaterEffect_Update");
		UKuroHitResult hitResult = ((UTraceBaseElement)sphereTrace).HitResult;
		if (flag2 && hitResult != null)
		{
			UKuroHitResult val = hitResult;
			if (val.bBlockingHit)
			{
				int hitCount = val.GetHitCount();
				for (int i = 0; i < hitCount; i++)
				{
					FName collisionProfileName = UKuroCollisionLibrary.GetCollisionProfileName(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val.Components.Get(i)), i);
					if (RenderConfig.WaterCollisionProfileName == collisionProfileName)
					{
						WaterHeight = val.ImpactPointZ_Array.Get(i);
						TempPosition.DeepCopy(TempVector);
						TempPosition.Z = WaterHeight;
						flag = true;
						break;
					}
				}
			}
		}
		if (flag != WasHitWater)
		{
			SpawnFallEffect(Effect, TempPosition);
			if (TriggerOnce)
			{
				StopEffect();
				IsEnabled = false;
			}
		}
		if ((EnableSurfaceEffect & flag) && WasHitWater)
		{
			if (!EffectSystem.Instance.IsValid(SurfaceHandle))
			{
				SpawnEffect(WaterSurfaceEffect);
			}
			if (EffectSystem.Instance.IsValid(SurfaceHandle))
			{
				TempVector.Subtraction(LastPosition, TempVector1);
				float time = (float)(TempVector1.Size() / (double)deltaSeconds);
				EffectSystem.Instance.HandleSeekToTime(SurfaceHandle, time, autoLoop: false);
				FHitResult sweepHitResult = new FHitResult();
				EffectSystem.Instance.GetEffectActor(SurfaceHandle).D_K2_SetActorLocation(TempPosition.ToUeVector(false), bSweep: false, ref sweepHitResult, bTeleport: true);
			}
		}
		else if (SurfaceHandle != 0)
		{
			StopEffect();
		}
		WasHitWater = flag;
		LastPosition.DeepCopy(TempVector);
	}

	public void StopEffect()
	{
		if (EffectSystem.Instance.IsValid(SurfaceHandle))
		{
			EffectSystem.Instance.HandleSeekToTime(SurfaceHandle, 0f, autoLoop: false);
			EffectSystem.Instance.SetHandleLifeCycle(SurfaceHandle, TimeAfterSurfaceEffectStop);
		}
		SurfaceHandle = 0;
	}

	protected void SpawnEffect(string effectDataPath)
	{
		if (!string.IsNullOrEmpty(effectDataPath))
		{
			StopEffect();
			SurfaceHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, in Transform, effectDataPath, "[SceneObjectWaterEffect.SpawnEffect]", null, EEffectType.Scene, (int handle) =>
			{
				EffectSystem.Instance.FreezeHandle(handle, freeze: true);
				EffectSystem.Instance.SetHandleLifeCycle(SurfaceHandle, 10f);
			});
		}
	}

	protected void SpawnFallEffect(string effectDataPath, Vector location)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		EffectSystem instance = EffectSystem.Instance;
		UWorld? world = GlobalData.World;
		FVectorDouble val = location.ToUeVector(false);
		Handle = instance.SpawnUnloopedEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref val)), effectDataPath, "[SceneObjectWaterEffect.SpawnFallEffect]");
	}
}
