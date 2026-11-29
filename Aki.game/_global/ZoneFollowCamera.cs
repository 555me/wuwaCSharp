using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Gameplay.ZoneFollowCamera;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;
using UnrealEngine;

public class ZoneFollowCamera : ISpecialGameplayCamera
{
	private ACameraActor? CameraActor;

	private FightCameraLogicComponent? FightCameraLogicComp;

	private bool IsSettingsValid;

	private float LerpSpeed;

	private readonly Vector DefaultCameraOffset = Vector.Create();

	private readonly Rotator DefaultCameraRotation = Rotator.Create();

	private readonly List<ZoneSnapshot> CachedZoneConfigs = new List<ZoneSnapshot>();

	private float? TargetFov;

	private float? CurrentFov;

	private readonly Vector TargetCameraPosition = Vector.Create();

	private readonly Rotator TargetCameraRotation = Rotator.Create();

	private readonly Vector TempVec0 = Vector.Create();

	private readonly Vector TempVec1 = Vector.Create();

	private readonly Vector TempVec2 = Vector.Create();

	private readonly Vector TempVec3 = Vector.Create();

	private readonly Rotator TempRot0 = Rotator.Create();

	private readonly Vector CurPositionCache = Vector.Create();

	private readonly Rotator CurRotationCache = Rotator.Create();

	private readonly List<int> ZoneIndexListCache = new List<int>();

	private readonly List<float> DistanceListCache = new List<float>();

	private readonly Vector LastPlayerPosition = Vector.Create();

	private bool HasLastPlayerPosition;

	private readonly Vector ExternalPlayerPosition = Vector.Create();

	private bool UseExternalPlayerPosition;

	public void OnInit(ACameraActor camera, CameraModelInstance cameraModel)
	{
		CameraActor = camera;
		FightCameraLogicComp = cameraModel.FightCamera?.LogicComponent;
	}

	public void Update(float deltaTime)
	{
		ACameraActor? cameraActor = CameraActor;
		if (cameraActor != null && ((UnrealObject)cameraActor).IsValid() && IsSettingsValid)
		{
			Vector currentPlayerPosition = GetCurrentPlayerPosition();
			if (HasLastPlayerPosition && Vector.Distance(currentPlayerPosition, LastPlayerPosition) < 0.0001)
			{
				LerpCameraToTarget(deltaTime);
				return;
			}
			LastPlayerPosition.DeepCopy(currentPlayerPosition);
			HasLastPlayerPosition = true;
			UpdateTargetCameraPositionAndRotation(currentPlayerPosition);
			LerpCameraToTarget(deltaTime);
		}
	}

	public void OnDestroy()
	{
		IsSettingsValid = false;
		HasLastPlayerPosition = false;
		UseExternalPlayerPosition = false;
		ExternalPlayerPosition.Set(0.0, 0.0, 0.0);
		ZoneIndexListCache.Clear();
		DistanceListCache.Clear();
		CachedZoneConfigs.Clear();
		CameraActor = null;
		FightCameraLogicComp = null;
		TargetFov = null;
		CurrentFov = null;
	}

	public void SetCameraSettings(SZoneFollowCameraSettings settings)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		LerpSpeed = settings.LerpSpeed;
		Vector defaultCameraOffset = DefaultCameraOffset;
		FVector defaultCameraOffset2 = settings.DefaultCameraOffset;
		defaultCameraOffset.FromUeVector(ref defaultCameraOffset2);
		Rotator defaultCameraRotation = DefaultCameraRotation;
		FRotator defaultCameraRotation2 = settings.DefaultCameraRotation;
		defaultCameraRotation.FromUeRotator(ref defaultCameraRotation2);
		if (!TargetFov.HasValue)
		{
			CurrentFov = settings.CameraFov;
		}
		TargetFov = settings.CameraFov;
		int num = settings.ZoneConfigs.Num();
		while (CachedZoneConfigs.Count < num)
		{
			CachedZoneConfigs.Add(new ZoneSnapshot());
		}
		if (CachedZoneConfigs.Count > num)
		{
			CachedZoneConfigs.RemoveRange(num, CachedZoneConfigs.Count - num);
		}
		for (int i = 0; i < num; i++)
		{
			SZoneFollowCameraZoneSetting sZoneFollowCameraZoneSetting = settings.ZoneConfigs.Get(i);
			ZoneSnapshot zoneSnapshot = CachedZoneConfigs[i];
			Vector centerPosition = zoneSnapshot.CenterPosition;
			defaultCameraOffset2 = sZoneFollowCameraZoneSetting.CenterPosition;
			centerPosition.FromUeVector(ref defaultCameraOffset2);
			Vector cameraOffset = zoneSnapshot.CameraOffset;
			defaultCameraOffset2 = sZoneFollowCameraZoneSetting.CameraOffset;
			cameraOffset.FromUeVector(ref defaultCameraOffset2);
			Vector cameraOffsetAlpha = zoneSnapshot.CameraOffsetAlpha;
			defaultCameraOffset2 = sZoneFollowCameraZoneSetting.CameraOffsetAlpha;
			cameraOffsetAlpha.FromUeVector(ref defaultCameraOffset2);
			Rotator cameraRotation = zoneSnapshot.CameraRotation;
			defaultCameraRotation2 = sZoneFollowCameraZoneSetting.CameraRotation;
			cameraRotation.FromUeRotator(ref defaultCameraRotation2);
			zoneSnapshot.HasBox = true;
			Transform boxTransform = zoneSnapshot.BoxTransform;
			FTransform boxTransform2 = sZoneFollowCameraZoneSetting.BoxTransform;
			boxTransform.FromUeTransform(ref boxTransform2);
			Vector boxExtend = zoneSnapshot.BoxExtend;
			defaultCameraOffset2 = sZoneFollowCameraZoneSetting.BoxExtend;
			boxExtend.FromUeVector(ref defaultCameraOffset2);
		}
		IsSettingsValid = true;
		HasLastPlayerPosition = false;
	}

	public void ApplyInitialTransform()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		ACameraActor? cameraActor = CameraActor;
		if (cameraActor != null && ((UnrealObject)cameraActor).IsValid())
		{
			Vector currentPlayerPosition = GetCurrentPlayerPosition();
			if (IsSettingsValid)
			{
				UpdateTargetCameraPositionAndRotation(currentPlayerPosition);
			}
			else
			{
				currentPlayerPosition.Addition(DefaultCameraOffset, TargetCameraPosition);
				TargetCameraRotation.DeepCopy(DefaultCameraRotation);
			}
			LastPlayerPosition.DeepCopy(currentPlayerPosition);
			HasLastPlayerPosition = true;
			((AActor)CameraActor).D_K2_SetActorLocationAndRotation(TargetCameraPosition.ToUeVector(false), TargetCameraRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
			CameraActor.CameraComponent.SetFieldOfView(TargetFov ?? 90f);
			CurrentFov = TargetFov ?? 90f;
			if (!TargetFov.HasValue)
			{
				Log.Instance.Warn((ELogModule)28, (ELogAuthor)104, "ApplyInitialTransform", new ReadOnlySpan<(string, object)>((" TargetFov is undefined, using default FOV", (object)90)));
			}
		}
	}

	public void UpdateExternalPlayerPosition(Vector position)
	{
		ExternalPlayerPosition.DeepCopy(position);
	}

	public void EnableExternalPlayerPosition(bool isUseExternal)
	{
		if (UseExternalPlayerPosition != isUseExternal)
		{
			HasLastPlayerPosition = false;
			if (isUseExternal && FightCameraLogicComp != null)
			{
				ExternalPlayerPosition.DeepCopy(FightCameraLogicComp.PlayerLocation);
			}
			UseExternalPlayerPosition = isUseExternal;
		}
	}

	private Vector GetCurrentPlayerPosition()
	{
		if (UseExternalPlayerPosition)
		{
			return ExternalPlayerPosition;
		}
		return FightCameraLogicComp.PlayerLocation;
	}

	private void LerpCameraToTarget(float deltaTime)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		ACameraActor? cameraActor = CameraActor;
		if (cameraActor != null && ((UnrealObject)cameraActor).IsValid())
		{
			Vector curPositionCache = CurPositionCache;
			FVectorDouble val = ((AActor)CameraActor).D_K2_GetActorLocation();
			curPositionCache.FromUeVector(ref val);
			Rotator curRotationCache = CurRotationCache;
			FRotator val2 = ((AActor)CameraActor).K2_GetActorRotation();
			curRotationCache.FromUeRotator(ref val2);
			MathUtils.Instance.VectorInterpTo(CurPositionCache, TargetCameraPosition, (double)deltaTime, (double)LerpSpeed, TempVec1);
			MathUtils.Instance.RotatorInterpTo(CurRotationCache, TargetCameraRotation, (double)deltaTime, (double)LerpSpeed, TempRot0);
			((AActor)CameraActor).D_K2_SetActorLocation(TempVec1.ToUeVector(false), false, ref WorldGlobal.SweepHitResult, false);
			((AActor)CameraActor).K2_SetActorRotation(TempRot0.ToUeRotator(), false);
			if (TargetFov.HasValue && CurrentFov.HasValue)
			{
				CurrentFov = (float)MathUtils.Instance.InterpTo((double)CurrentFov.Value, (double)TargetFov.Value, (double)deltaTime, (double)LerpSpeed);
				CameraActor.CameraComponent.SetFieldOfView(CurrentFov.Value);
			}
		}
	}

	private void FindActorInZone(Vector curPosition)
	{
		ZoneIndexListCache.Clear();
		for (int i = 0; i < CachedZoneConfigs.Count; i++)
		{
			ZoneSnapshot zoneSnapshot = CachedZoneConfigs[i];
			if (zoneSnapshot.HasBox && IsPointInBoxWithTransform(curPosition, zoneSnapshot.BoxTransform, zoneSnapshot.BoxExtend))
			{
				ZoneIndexListCache.Add(i);
			}
		}
	}

	private bool IsPointInBoxWithTransform(Vector point, Transform boxWorldTransform, Vector boxExtent)
	{
		boxWorldTransform.InverseTransformPosition(point, TempVec2);
		if (Math.Abs(TempVec2.X) <= Math.Abs(boxExtent.X) && Math.Abs(TempVec2.Y) <= Math.Abs(boxExtent.Y))
		{
			return Math.Abs(TempVec2.Z) <= Math.Abs(boxExtent.Z);
		}
		return false;
	}

	private void UpdateTargetCameraPositionAndRotation(Vector curPosition)
	{
		FindActorInZone(curPosition);
		int count = ZoneIndexListCache.Count;
		if (count == 0)
		{
			UpdateTargetPositionFromPlayerPosition(curPosition);
			return;
		}
		DistanceListCache.Clear();
		float num = 0f;
		for (int i = 0; i < count; i++)
		{
			float num2 = (float)(1.0 / (Vector.Distance(curPosition, CachedZoneConfigs[ZoneIndexListCache[i]].CenterPosition) + 1E-08));
			num += num2;
			DistanceListCache.Add(num2);
		}
		TargetCameraPosition.Set(0.0, 0.0, 0.0);
		float num3 = 0f;
		for (int j = 0; j < count; j++)
		{
			float num4 = DistanceListCache[j] / num;
			ZoneSnapshot zoneSnapshot = CachedZoneConfigs[ZoneIndexListCache[j]];
			curPosition.Subtraction(zoneSnapshot.CenterPosition, TempVec1);
			TempVec1.Multiply(zoneSnapshot.CameraOffsetAlpha, TempVec1);
			zoneSnapshot.CenterPosition.Addition(zoneSnapshot.CameraOffset, TempVec3);
			TempVec3.Addition(TempVec1, TempVec1);
			TempVec1.Multiply((double)num4, TempVec0);
			TargetCameraPosition.AdditionEqual(TempVec0);
			num3 += num4;
			if (j == 0)
			{
				TargetCameraRotation.DeepCopy(zoneSnapshot.CameraRotation);
				continue;
			}
			Rotator.Lerp(TargetCameraRotation, zoneSnapshot.CameraRotation, num4 / num3, TempRot0);
			TargetCameraRotation.DeepCopy(TempRot0);
		}
	}

	private void UpdateTargetPositionFromPlayerPosition(Vector playerPosition)
	{
		playerPosition.Addition(DefaultCameraOffset, TargetCameraPosition);
		TargetCameraRotation.DeepCopy(DefaultCameraRotation);
	}
}
