using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Gameplay.RhythmGame;
using AkiClient.Game.Aki.Data.Level.PlaneYinyou.BP;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class RhythmGameShipController : ControllerBase
{
	private BP_Plane_C? ShipActor;

	private ABP_Plane_C? ShipAnimInstance;

	private int FireEffectHandle = -1;

	private bool LineHitIsL3 = true;

	private readonly List<int> LockIconEffectHandles = new List<int>();

	private int HitLockEffectHandle = -1;

	private TimerHandle? DestroyHitLockEffectHandle;

	private readonly List<int> HighSpeedEffectHandles = new List<int>();

	private readonly List<int> FeverEffectHandles = new List<int>();

	private int FireworksEffectHandle = -1;

	private int SparksLineEffectHandle = -1;

	private static RhythmGameShipController? _Instance;

	public static RhythmGameShipController Instance => _Instance;

	public void Initialize(BP_Plane_C shipActor)
	{
		ShipActor = shipActor;
		USkeletalMeshComponent? skeletalMesh = shipActor.SkeletalMesh;
		ShipAnimInstance = ((skeletalMesh != null) ? skeletalMesh.GetAnimInstance() : null) as ABP_Plane_C;
		SwitchFireLevel();
		SpawnLockIcon();
		EventSystem.Instance.Add(EEventName.OnRhythmGameSpeedLevelConfigIndexChanged, (Delegate)new Action<int>(OnSpeedLevelChanged));
	}

	public void Release()
	{
		ShipActor = null;
		if (EventSystem.Instance.Has(EEventName.OnRhythmGameSpeedLevelConfigIndexChanged, (Delegate)new Action<int>(OnSpeedLevelChanged)))
		{
			EventSystem.Instance.Remove(EEventName.OnRhythmGameSpeedLevelConfigIndexChanged, (Delegate)new Action<int>(OnSpeedLevelChanged));
		}
		if (FireEffectHandle != -1)
		{
			EffectSystem.Instance.StopEffectById(FireEffectHandle, "[RhythmGameShipController] Release Fire Effect", immediately: false);
			FireEffectHandle = -1;
		}
		if (FireworksEffectHandle != -1)
		{
			StopFireworksEffect();
		}
		if (HighSpeedEffectHandles.Count > 0)
		{
			foreach (int highSpeedEffectHandle in HighSpeedEffectHandles)
			{
				EffectSystem.Instance.StopEffectById(highSpeedEffectHandle, "[RhythmGameShipController] Stop High Speed Effect", immediately: false);
			}
			HighSpeedEffectHandles.Clear();
		}
		if (FeverEffectHandles.Count > 0)
		{
			foreach (int feverEffectHandle in FeverEffectHandles)
			{
				EffectSystem.Instance.StopEffectById(feverEffectHandle, "[RhythmGameShipController] Stop Fever Effect", immediately: false);
			}
			FeverEffectHandles.Clear();
		}
		if (HitLockEffectHandle != -1)
		{
			EffectSystem.Instance.StopEffectById(HitLockEffectHandle, "[RhythmGameShipController] Release Hit Lock Effect", immediately: false);
			HitLockEffectHandle = -1;
		}
		if (SparksLineEffectHandle != -1)
		{
			StopSparksLineEffect();
		}
		if (DestroyHitLockEffectHandle != null)
		{
			TimerSystem.Instance.Remove(DestroyHitLockEffectHandle);
			DestroyHitLockEffectHandle = null;
		}
		StopLockIconEffect();
	}

	private void OnSpeedLevelChanged(int value)
	{
		SwitchFireLevel();
		if (value >= 3)
		{
			SpawnHighSpeedEffect();
		}
		else
		{
			StopHighSpeedEffect();
		}
		if (value >= 4)
		{
			SpawnFeverEffect();
			SpawnFireworksEffect();
			SpawnSparksLineEffect();
		}
		else
		{
			StopFeverEffect();
			StopFireworksEffect();
			StopSparksLineEffect();
		}
	}

	private int SpawnAttachedEffect(string effectPath, string logContext, USceneComponent attachComponent, Nullable socketName = null, Action<OneOf<KuroEffectActorHandle, AActor>>? onSpawned = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), effectPath, logContext);
		OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(num);
		effectActor.K2_AttachToComponent(attachComponent, socketName, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
		onSpawned?.Invoke(effectActor);
		return num;
	}

	private void StopEffect(int handle, string logContext)
	{
		if (handle != -1)
		{
			EffectSystem.Instance.StopEffectById(handle, logContext, immediately: false);
		}
	}

	private void SwitchFireLevel()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (ShipActor == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] ShipActor is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RhythmGameSpeedLevelConfig? currentSpeedLevelConfig = RhythmGameModel.Instance.GetCurrentSpeedLevelConfig();
		string text = ((currentSpeedLevelConfig != null) ? ((FSoftObjectPtr)currentSpeedLevelConfig.FireEffectDa).ToAssetPathName() : null);
		if (text == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] FireEffectPath is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		StopEffect(FireEffectHandle, "[RhythmGameShipController] Play New Fire Effect");
		FireEffectHandle = -1;
		FireEffectHandle = SpawnAttachedEffect(text, "[RhythmGameShipController] Play New Fire Effect", (USceneComponent)(object)ShipActor.SkeletalMesh, new FName("Bone_Prop001"), (OneOf<KuroEffectActorHandle, AActor> actor) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected Obj, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			FTransformDouble relativeTransform = new FTransformDouble();
			FRotator val = new FRotator(0f, 90f, 0f);
			FQuat val2 = val.Quaternion();
			relativeTransform.SetRotation(ref val2);
			FHitResult sweepHitResult = new FHitResult();
			actor.D_K2_SetActorRelativeTransform(in relativeTransform, bSweep: false, ref sweepHitResult, bTeleport: false);
		});
	}

	private void SpawnHighSpeedEffect()
	{
		if (ShipActor == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] ShipActor is null", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (HighSpeedEffectHandles.Count > 0)
			{
				return;
			}
			foreach (string item in RhythmGameModelDefine.RhythmGameHighSpeedEffect)
			{
				HighSpeedEffectHandles.Add(SpawnAttachedEffect(item, "[RhythmGameShipController] Spawn High Speed Effect", (USceneComponent)(object)ShipActor.SkeletalMesh));
			}
		}
	}

	private void StopHighSpeedEffect()
	{
		foreach (int highSpeedEffectHandle in HighSpeedEffectHandles)
		{
			EffectSystem.Instance.StopEffectById(highSpeedEffectHandle, "[RhythmGameShipController] Stop High Speed Effect", immediately: false);
		}
		HighSpeedEffectHandles.Clear();
	}

	private void SpawnFeverEffect()
	{
		if (ShipActor == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] ShipActor is null", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (FeverEffectHandles.Count > 0)
			{
				return;
			}
			foreach (string item in RhythmGameModelDefine.RhythmGameFeverEffect)
			{
				FeverEffectHandles.Add(SpawnAttachedEffect(item, "[RhythmGameShipController] Spawn Fever Effect", (USceneComponent)(object)ShipActor.SkeletalMesh));
			}
		}
	}

	private void StopFeverEffect()
	{
		foreach (int feverEffectHandle in FeverEffectHandles)
		{
			EffectSystem.Instance.StopEffectById(feverEffectHandle, "[RhythmGameShipController] Stop Fever Effect", immediately: false);
		}
		FeverEffectHandles.Clear();
	}

	private void SpawnFireworksEffect()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (ShipActor == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] ShipActor is null", default(ReadOnlySpan<(string, object)>));
		}
		else if (FireworksEffectHandle == -1)
		{
			TsGameSplineActor splineActor = RhythmGameController.Instance.GetSplineActor();
			if (splineActor == null)
			{
				Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] SplineActor is null", default(ReadOnlySpan<(string, object)>));
				return;
			}
			USplineComponent? curSplineComponent = RhythmGameModel.Instance.CurSplineComponent;
			float currentSplineDistance = RhythmGameController.Instance.GetRhythmGameShipController().GetCurrentSplineDistance();
			FVectorDouble val = (FVectorDouble)((curSplineComponent != null) ? curSplineComponent.D_GetLocationAtDistanceAlongSpline(currentSplineDistance, (ESplineCoordinateSpace)1) : new FVectorDouble());
			FTransformDouble value = new FTransformDouble();
			value.SetLocation(ref val);
			FRotator val2 = (FRotator)((curSplineComponent != null) ? curSplineComponent.GetRotationAtDistanceAlongSpline(currentSplineDistance, (ESplineCoordinateSpace)1) : new FRotator());
			FQuat val3 = val2.Quaternion();
			value.SetRotation(ref val3);
			FireworksEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_Sparks.DA_Fx_Group_Sparks", "[RhythmGameShipController] Spawn Fireworks Effect");
			EffectSystem.Instance.GetEffectActor(FireworksEffectHandle).K2_AttachToActor((AActor?)(object)splineActor, (Nullable)null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
			AudioSystem.Instance.PostEvent("play_ui_rhythmship_gamefirework");
		}
	}

	private void StopFireworksEffect()
	{
		if (FireworksEffectHandle != -1)
		{
			EffectSystem.Instance.StopEffectById(FireworksEffectHandle, "[RhythmGameShipController] Stop Fireworks Effect", immediately: false);
			FireworksEffectHandle = -1;
		}
	}

	private void SpawnSparksLineEffect()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (ShipActor == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] ShipActor is null", default(ReadOnlySpan<(string, object)>));
		}
		else if (SparksLineEffectHandle == -1)
		{
			TsGameSplineActor splineActor = RhythmGameController.Instance.GetSplineActor();
			if (splineActor == null)
			{
				Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] SplineActor is null", default(ReadOnlySpan<(string, object)>));
				return;
			}
			USplineComponent? curSplineComponent = RhythmGameModel.Instance.CurSplineComponent;
			float currentSplineDistance = RhythmGameController.Instance.GetRhythmGameShipController().GetCurrentSplineDistance();
			FVectorDouble val = (FVectorDouble)((curSplineComponent != null) ? curSplineComponent.D_GetLocationAtDistanceAlongSpline(currentSplineDistance, (ESplineCoordinateSpace)1) : new FVectorDouble());
			FTransformDouble value = new FTransformDouble();
			value.SetLocation(ref val);
			FRotator val2 = (FRotator)((curSplineComponent != null) ? curSplineComponent.GetRotationAtDistanceAlongSpline(currentSplineDistance, (ESplineCoordinateSpace)1) : new FRotator());
			FQuat val3 = val2.Quaternion();
			value.SetRotation(ref val3);
			SparksLineEffectHandle = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_SparkLine.DA_Fx_Group_SparkLine", "[RhythmGameShipController] Spawn Sparks Line Effect");
			EffectSystem.Instance.GetEffectActor(SparksLineEffectHandle).K2_AttachToActor((AActor?)(object)splineActor, (Nullable)null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
		}
	}

	private void StopSparksLineEffect()
	{
		if (SparksLineEffectHandle != -1)
		{
			EffectSystem.Instance.StopEffectById(SparksLineEffectHandle, "[RhythmGameShipController] Stop Sparks Line Effect", immediately: false);
			SparksLineEffectHandle = -1;
		}
	}

	public void SpawnLockIcon()
	{
		if (ShipActor == null || LockIconEffectHandles.Count > 0)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			string effectPath = RhythmGameModelDefine.RhythmGameLockIconEffect[i];
			LockIconEffectHandles.Add(SpawnAttachedEffect(effectPath, "[RhythmGameShipController] Spawn Lock Icon", (USceneComponent)(object)ShipActor.SkeletalMesh, null, (OneOf<KuroEffectActorHandle, AActor> actor) =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Expected Obj, but got Unknown
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				FTransformDouble val = ((USceneComponent)ShipActor.SkeletalMesh).D_GetRelativeTransform();
				FTransformDouble relativeTransform = val.Inverse();
				FRotator val2 = new FRotator(0f, 0f, 0f);
				FQuat val3 = val2.Quaternion();
				relativeTransform.SetRotation(ref val3);
				FHitResult sweepHitResult = new FHitResult();
				actor.D_K2_SetActorRelativeTransform(in relativeTransform, bSweep: false, ref sweepHitResult, bTeleport: false);
			}));
		}
	}

	public void StopLockIconEffect()
	{
		foreach (int lockIconEffectHandle in LockIconEffectHandles)
		{
			EffectSystem.Instance.StopEffectById(lockIconEffectHandle, "[RhythmGameShipController] Stop Lock Icon Effect", immediately: false);
		}
		LockIconEffectHandles.Clear();
	}

	public void TriggerTunnelTranslationAnim(bool isLeft)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		if (ShipAnimInstance == null)
		{
			return;
		}
		if (isLeft)
		{
			ShipAnimInstance.InputSwingL = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputSwingL = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			ShipAnimInstance.InputSwingR = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputSwingR = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void TriggerHitLockEffect()
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		if (ShipActor == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] ShipActor is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (LockIconEffectHandles.Count == 0)
		{
			Log.Instance.Info((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] LockIconEffectHandles is empty, no need to trigger hit lock effect", default(ReadOnlySpan<(string, object)>));
			return;
		}
		string text = RhythmGameModelDefine.RhythmGameLockIconEffect[2];
		if (text == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] HitLockEffect is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (DestroyHitLockEffectHandle != null)
		{
			TimerSystem.Instance.Remove(DestroyHitLockEffectHandle);
			DestroyHitLockEffectHandle = null;
		}
		if (HitLockEffectHandle != -1)
		{
			StopEffect(HitLockEffectHandle, "[RhythmGameShipController] Trigger Hit Lock Effect");
			HitLockEffectHandle = -1;
		}
		HitLockEffectHandle = SpawnAttachedEffect(text, "[RhythmGameShipController] Trigger Hit Lock Effect", (USceneComponent)(object)ShipActor.SkeletalMesh, null, (OneOf<KuroEffectActorHandle, AActor> actor) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected Obj, but got Unknown
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			FTransformDouble val = ((USceneComponent)ShipActor.SkeletalMesh).D_GetRelativeTransform();
			FTransformDouble relativeTransform = val.Inverse();
			FRotator val2 = new FRotator(0f, 0f, 0f);
			FQuat val3 = val2.Quaternion();
			relativeTransform.SetRotation(ref val3);
			FHitResult sweepHitResult = new FHitResult();
			actor.D_K2_SetActorRelativeTransform(in relativeTransform, bSweep: false, ref sweepHitResult, bTeleport: false);
		});
		DestroyHitLockEffectHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (HitLockEffectHandle != -1)
			{
				EffectSystem.Instance.StopEffectById(HitLockEffectHandle, "[RhythmGameShipController] Destroy Hit Lock Effect", immediately: false);
				HitLockEffectHandle = -1;
			}
			DestroyHitLockEffectHandle = null;
		}), 500f, (Stat)null, (string)null, true, 1f);
	}

	public void TriggerTranslationAnim(bool isLeft)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		if (ShipAnimInstance == null)
		{
			return;
		}
		if (isLeft)
		{
			ShipAnimInstance.InputMoveL = true;
			ShipAnimInstance.Horzontal = -1f;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputMoveL = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			ShipAnimInstance.InputMoveR = true;
			ShipAnimInstance.Horzontal = 1f;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputMoveR = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void TriggerRollAnim(bool isLeft)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		if (ShipAnimInstance == null)
		{
			return;
		}
		if (isLeft)
		{
			ShipAnimInstance.InputRollL = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputRollL = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			ShipAnimInstance.InputRollR = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputRollR = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void TriggerLineHit()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		if (ShipAnimInstance == null)
		{
			return;
		}
		if (LineHitIsL3)
		{
			ShipAnimInstance.InputRollL3 = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputRollL3 = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			ShipAnimInstance.InputRollR3 = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputRollR3 = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
		}
		LineHitIsL3 = !LineHitIsL3;
	}

	public void TriggerJumpAnim()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		if (ShipAnimInstance != null)
		{
			ShipAnimInstance.InputJump = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.InputJump = false;
			}), 20f, (Stat)null, (string)null, true, 1f);
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				ShipAnimInstance.Horzontal = 0f;
			}), (float)RhythmGameController.Instance.GetCurrentBeatDurationMs(), (Stat)null, (string)null, true, 1f);
		}
	}

	public void SpawnStartTrailEffect()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (ShipActor == null)
		{
			Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] ShipActor is null", default(ReadOnlySpan<(string, object)>));
		}
		else if (SparksLineEffectHandle == -1)
		{
			TsGameSplineActor splineActor = RhythmGameController.Instance.GetSplineActor();
			if (splineActor == null)
			{
				Log.Instance.Error((ELogModule)325, (ELogAuthor)32, "[RhythmGameShipController] SplineActor is null", default(ReadOnlySpan<(string, object)>));
				return;
			}
			USplineComponent? curSplineComponent = RhythmGameModel.Instance.CurSplineComponent;
			float currentSplineDistance = RhythmGameController.Instance.GetRhythmGameShipController().GetCurrentSplineDistance();
			FVectorDouble val = (FVectorDouble)((curSplineComponent != null) ? curSplineComponent.D_GetLocationAtDistanceAlongSpline(currentSplineDistance, (ESplineCoordinateSpace)1) : new FVectorDouble());
			FTransformDouble value = new FTransformDouble();
			value.SetLocation(ref val);
			FRotator val2 = (FRotator)((curSplineComponent != null) ? curSplineComponent.GetRotationAtDistanceAlongSpline(currentSplineDistance, (ESplineCoordinateSpace)1) : new FRotator());
			FQuat val3 = val2.Quaternion();
			value.SetRotation(ref val3);
			int id = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), "/Game/Aki/Effect/EffectGroup/Scenes/3_2/3_2YinYou/DA_Fx_Group_StartTrail.DA_Fx_Group_StartTrail", "[RhythmGameShipController] Spawn Start Trail Effect");
			EffectSystem.Instance.GetEffectActor(id).K2_AttachToActor((AActor?)(object)splineActor, (Nullable)null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
		}
	}

	public static RhythmGameShipController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RhythmGameShipController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RhythmGameShipController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
