using System;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsProjectileActor
{
	private const float BOARD_CONTACT_PARAMETER = 1f;

	private const float BASE_PROJECTILE_LENGTH_CM = 15f;

	private const float DEFAULT_EFFECT_SCALE = 1f;

	private const string TRAIL_EFFECT_START_REASON = "Darts.Projectile.Trail.Start";

	private const string TRAIL_EFFECT_STOP_REASON = "Darts.Projectile.Trail.Stop";

	private const string TRAIL_EFFECT_RESET_REASON = "Darts.Projectile.Trail.Reset";

	private const string HIT_EFFECT_SPAWN_REASON = "Darts.Projectile.Hit.Spawn";

	private const string WHOOSH_AUDIO_EVENT = "play_ui_dart40_whoosh";

	private readonly AStaticMeshActor Actor;

	private readonly EffectContext EffectContext;

	private readonly float ScaledProjectileLengthCm;

	private DartsProjectileTrajectory Trajectory;

	private IDartsProjectileCompletionSink? CompletionSink;

	private FVector HitSurfaceNormal;

	private FVector HitSurfaceUp;

	private string HitEffectPath = string.Empty;

	private string TrailEffectPath = string.Empty;

	private float ElapsedSeconds;

	private float LocalXRotationDegrees;

	private int TrailEffectHandle;

	private int ProjectileIndex = -1;

	private int Generation;

	private bool BoardContactHandled;

	private bool HasSurfaceHit;

	private bool RetainOnComplete;

	public bool IsActive { get; private set; }

	public bool IsRetainedOnBoard { get; private set; }

	public EDartsProjectileLifetime Lifetime { get; private set; }

	public bool IsValid
	{
		get
		{
			if (((UnrealObject)Actor).IsValid())
			{
				UStaticMeshComponent staticMeshComponent = Actor.StaticMeshComponent;
				if (staticMeshComponent == null)
				{
					return false;
				}
				return ((UnrealObject)staticMeshComponent).IsValid();
			}
			return false;
		}
	}

	public DartsProjectileActor(AStaticMeshActor actor, float scale)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		Actor = actor;
		EffectContext = new EffectContext(null, (UObject?)(object)actor);
		ScaledProjectileLengthCm = 15f * scale;
		UStaticMeshComponent staticMeshComponent = Actor.StaticMeshComponent;
		if (staticMeshComponent != null)
		{
			((USceneComponent)staticMeshComponent).SetMobility((EComponentMobility)2);
			((UPrimitiveComponent)staticMeshComponent).SetCollisionEnabled((ECollisionEnabled)0);
			((UPrimitiveComponent)staticMeshComponent).SetSimulatePhysics(false);
			((UPrimitiveComponent)staticMeshComponent).SetCastShadow(false);
			((UPrimitiveComponent)staticMeshComponent).MobileCastShadow = false;
		}
		((AActor)Actor).D_SetActorScale3D(new FVectorDouble((double)scale, (double)scale, (double)scale));
		ResetForPool();
	}

	internal bool Configure(UStaticMesh mesh, int projectileIndex, int generation, in DartsProjectileTrajectory trajectory, in FVector hitSurfaceNormal, in FVector hitSurfaceUp, string hitEffectPath, string trailEffectPath, float localXRotationDegrees, bool hasSurfaceHit, bool retainOnComplete, EDartsProjectileLifetime lifetime, IDartsProjectileCompletionSink completionSink)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		UStaticMeshComponent staticMeshComponent = Actor.StaticMeshComponent;
		if (staticMeshComponent == null || !((UnrealObject)staticMeshComponent).IsValid() || mesh == null || !((UnrealObject)mesh).IsValid() || IsActive)
		{
			return false;
		}
		staticMeshComponent.SetStaticMesh(mesh);
		ProjectileIndex = projectileIndex;
		Generation = generation;
		Trajectory = trajectory;
		HitSurfaceNormal = hitSurfaceNormal;
		HitSurfaceUp = hitSurfaceUp;
		HitEffectPath = hitEffectPath;
		TrailEffectPath = trailEffectPath;
		LocalXRotationDegrees = localXRotationDegrees;
		HasSurfaceHit = hasSurfaceHit;
		BoardContactHandled = false;
		RetainOnComplete = retainOnComplete;
		Lifetime = lifetime;
		CompletionSink = completionSink;
		ElapsedSeconds = 0f;
		SetTransform(trajectory.Evaluate(0f), trajectory.EvaluateTangent(0f));
		return true;
	}

	public void Start()
	{
		if (CompletionSink != null && IsValid)
		{
			IsActive = true;
			((AActor)Actor).SetActorHiddenInGame(false);
			AudioSystem.Instance.PostEvent("play_ui_dart40_whoosh", (AActor)(object)Actor, (Nullable)null);
			StartTrailEffect();
		}
	}

	public void Tick(float deltaSeconds)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActive)
		{
			return;
		}
		if (!IsValid)
		{
			Complete();
			return;
		}
		ElapsedSeconds += ((deltaSeconds > 0f) ? deltaSeconds : 0f);
		float num = ElapsedSeconds / Trajectory.DurationSeconds;
		if (num >= Trajectory.EndParameter)
		{
			num = Trajectory.EndParameter;
		}
		SetTransform(Trajectory.Evaluate(num), Trajectory.EvaluateTangent(num));
		if (!BoardContactHandled && num >= 1f)
		{
			HandleBoardContact();
		}
		if (num >= Trajectory.EndParameter)
		{
			Complete();
		}
	}

	public void ResetForPool()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		StopTrailEffect(immediately: true, "Darts.Projectile.Trail.Reset");
		IsActive = false;
		IsRetainedOnBoard = false;
		BoardContactHandled = false;
		HasSurfaceHit = false;
		HitSurfaceNormal = default;
		HitSurfaceUp = default;
		RetainOnComplete = false;
		Lifetime = EDartsProjectileLifetime.CurrentTurn;
		if (((UnrealObject)Actor).IsValid())
		{
			((AActor)Actor).SetActorHiddenInGame(true);
		}
		CompletionSink = null;
		HitEffectPath = string.Empty;
		TrailEffectPath = string.Empty;
		ElapsedSeconds = 0f;
		LocalXRotationDegrees = 0f;
		ProjectileIndex = -1;
		Generation = 0;
	}

	public void Destroy()
	{
		ResetForPool();
		ActorSystem.Instance.Put("DartsProjectileActor.Destroy", (AActor)(object)Actor, (TClearFunction)null);
	}

	private void Complete()
	{
		IDartsProjectileCompletionSink? completionSink = CompletionSink;
		int projectileIndex = ProjectileIndex;
		int generation = Generation;
		IsActive = false;
		IsRetainedOnBoard = RetainOnComplete && IsValid;
		if (!IsRetainedOnBoard && ((UnrealObject)Actor).IsValid())
		{
			((AActor)Actor).SetActorHiddenInGame(true);
		}
		CompletionSink = null;
		completionSink?.OnProjectileCompleted(this, projectileIndex, generation);
	}

	private void HandleBoardContact()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		BoardContactHandled = true;
		if (HasSurfaceHit)
		{
			StopTrailEffect(immediately: false, "Darts.Projectile.Trail.Stop");
			if (!string.IsNullOrWhiteSpace(HitEffectPath))
			{
				EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)GlobalData.World, new Nullable(BuildHitEffectTransform()), HitEffectPath, "Darts.Projectile.Hit.Spawn", EffectContext);
			}
		}
	}

	private void StartTrailEffect()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		StopTrailEffect(immediately: true, "Darts.Projectile.Trail.Reset");
		if (!string.IsNullOrWhiteSpace(TrailEffectPath))
		{
			EffectSystem instance = EffectSystem.Instance;
			TrailEffectHandle = instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(BuildTrailEffectTransform()), TrailEffectPath, "Darts.Projectile.Trail.Start", EffectContext);
			if (!instance.IsValid(TrailEffectHandle))
			{
				TrailEffectHandle = 0;
			}
			else
			{
				instance.GetEffectActor(TrailEffectHandle).K2_AttachToActor((AActor?)(object)Actor, (Nullable)null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
			}
		}
	}

	private void StopTrailEffect(bool immediately, string reason)
	{
		if (TrailEffectHandle != 0)
		{
			EffectSystem instance = EffectSystem.Instance;
			if (instance.IsValid(TrailEffectHandle))
			{
				instance.StopEffectById(TrailEffectHandle, reason, immediately);
			}
			if (immediately || !instance.IsValid(TrailEffectHandle))
			{
				TrailEffectHandle = 0;
			}
		}
	}

	private FTransformDouble BuildTrailEffectTransform()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)Actor).D_K2_GetActorLocation();
		FVectorDouble val2 = ((AActor)Actor).D_GetActorForwardVector();
		FVectorDouble val3 = new FVectorDouble(val.X + val2.X * (double)ScaledProjectileLengthCm, val.Y + val2.Y * (double)ScaledProjectileLengthCm, val.Z + val2.Z * (double)ScaledProjectileLengthCm);
		FTransformDouble result = new FTransformDouble();
		result.SetTranslation(ref val3);
		FQuat val4 = ((AActor)Actor).K2_GetActorQuaternion();
		result.SetRotation(ref val4);
		FVectorDouble val5 = new FVectorDouble(1.0, 1.0, 1.0);
		result.SetScale3D(ref val5);
		return result;
	}

	private FTransformDouble BuildHitEffectTransform()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)Actor).D_K2_GetActorLocation();
		FVectorDouble val2 = new FVectorDouble((double)HitSurfaceUp.X, (double)HitSurfaceUp.Y, (double)HitSurfaceUp.Z);
		FVectorDouble val3 = new FVectorDouble((double)(0f - HitSurfaceNormal.X), (double)(0f - HitSurfaceNormal.Y), (double)(0f - HitSurfaceNormal.Z));
		FRotator val4 = UKismetMathLibrary.D_MakeRotFromZY(ref val2, ref val3);
		FTransformDouble result = new FTransformDouble();
		result.SetTranslation(ref val);
		FQuat val5 = val4.Quaternion();
		result.SetRotation(ref val5);
		FVectorDouble val6 = new FVectorDouble(1.0, 1.0, 1.0);
		result.SetScale3D(ref val6);
		return result;
	}

	private void SetTransform(in FVector position, in FVector tangent)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = new FVectorDouble((double)position.X, (double)position.Y, (double)position.Z);
		FVectorDouble val2 = new FVectorDouble((double)(position.X - tangent.X), (double)(position.Y - tangent.Y), (double)(position.Z - tangent.Z));
		FRotator val3 = UKismetMathLibrary.D_FindLookAtRotation(ref val, ref val2);
		val3.Roll = LocalXRotationDegrees;
		((AActor)Actor).D_K2_SetActorLocationAndRotation(val, val3, false, ref WorldGlobal.SweepHitResult, true);
	}
}
