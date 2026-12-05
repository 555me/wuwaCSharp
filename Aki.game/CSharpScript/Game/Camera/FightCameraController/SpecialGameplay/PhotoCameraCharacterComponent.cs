using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Character)]
public class PhotoCameraCharacterComponent : PhotoCameraComponentBase
{
	private const float MIN_DITHER = 0.01f;

	private const float START_DITHER_VALUE = 0.3f;

	private const float NPC_START_DITHER_VALUE = 0.3f;

	private const float HIDE_DISTANCE_OFFSET = 50f;

	private const float MAX_DISTANCE = 9999999f;

	private const string NPC_PROFILE_KEY = "PhotoCameraCharacterComponent_NpcSweep";

	private readonly Vector PlayerLocation = Vector.Create();

	private TsBaseCharacter? DitheredCharacter;

	private UTraceSphereElement? NpcSphereTrace;

	private float CurrentNpcDitherFov;

	private float NpcCollisionRadius;

	private readonly Vector NpcSweepEnd = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly List<TsBaseCharacter> DitheredNpcSet = new List<TsBaseCharacter>();

	private readonly Dictionary<TsBaseCharacter, float> DitheredNpcDistanceMap = new Dictionary<TsBaseCharacter, float>();

	private readonly List<int> AppliedModeTagIds = new List<int>();

	private TsBaseCharacter? CollisionAppliedCharacter;

	protected override void OnInit()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter character = Host.Character;
		NpcSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)NpcSphereTrace).bIsSingle = false;
		((UTraceBaseElement)NpcSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)NpcSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)NpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		((UTraceBaseElement)NpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		((UTraceBaseElement)NpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
		if (character != null)
		{
			((UTraceBaseElement)NpcSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		}
	}

	protected override void OnModeChangeStart(PhotoCameraType? prev, PhotoCameraType next)
	{
		RefreshModeTag();
		ApplyModeCollision(Host.Character, next);
	}

	protected override void OnModeChangeFinish(PhotoCameraType? prev, PhotoCameraType next)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		StopAutoMoving();
		RestoreAllNpcDither();
		TsBaseCharacter character = Host.Character;
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (character == null || !((UnrealObject)character).IsValid() || currentConfig == null)
		{
			RestoreDither();
		}
		else if (currentConfig.Type != TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Normal) && currentConfig.Type != TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Drone))
		{
			RestoreDither();
		}
		else
		{
			UpdatePlayerDither(character, currentConfig);
		}
	}

	private void StopAutoMoving()
	{
		TsBaseCharacter tsBaseCharacter = Host?.Character;
		if (tsBaseCharacter != null && ((UnrealObject)tsBaseCharacter).IsValid())
		{
			Entity? entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
			if (entityNoBlueprint != null)
			{
				entityNoBlueprint.GetComponent<CharacterInputComponent>()?.InterruptAutoMoving("拍照切换模式");
			}
		}
	}

	protected override void OnCharacterChanged(TsBaseCharacter? character)
	{
		RestoreDither();
		RestoreAllNpcDither();
		ApplyModeCollision(character, Host.CurrentMode);
		if (NpcSphereTrace != null)
		{
			((UTraceBaseElement)NpcSphereTrace).ActorsToIgnore.Empty(true);
			if (character != null)
			{
				((UTraceBaseElement)NpcSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
			}
		}
	}

	protected override void OnActivate()
	{
		SetFightCameraDitherEnable(enable: false);
		Host.Character?.SetDitherEffect(1f, ECharacterDitherType.Fight);
	}

	protected override void OnDeactivate()
	{
		RestoreModeTag();
		RestoreModeCollision();
		RestoreDither();
		RestoreAllNpcDither();
		SetFightCameraDitherEnable(enable: true);
	}

	private void SetFightCameraDitherEnable(bool enable)
	{
		Host.CameraModel?.FightCamera?.LogicComponent?.SetIsDitherEffectEnable(enable);
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter character = Host.Character;
		if (character == null || !((UnrealObject)character).IsValid())
		{
			return;
		}
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig != null)
		{
			if (!(currentConfig.Type == TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Normal)) && !(currentConfig.Type == TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Drone)))
			{
				ApplyDither(character, 1f);
				RestoreAllNpcDither();
			}
			else
			{
				UpdatePlayerDither(character, currentConfig);
				UpdateNpcDither(currentConfig);
			}
		}
	}

	private void UpdatePlayerDither(TsBaseCharacter character, BP_PhotoCameraConfig_C config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Vector playerLocation = PlayerLocation;
		FVectorDouble val = ((AActor)character).D_K2_GetActorLocation();
		playerLocation.FromUeVector(ref val);
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		float distance = (float)Vector.Dist(PlayerLocation, virtualCamera.WorldLocation);
		float pitch = virtualCamera.WorldRotation.Pitch;
		float dither = ComputePlayerDither(config, character, distance, pitch, virtualCamera.Fov);
		ApplyDither(character, dither);
	}

	protected override void OnDestroy()
	{
		RestoreDither();
		RestoreAllNpcDither();
		if (NpcSphereTrace != null)
		{
			((UTraceBaseElement)NpcSphereTrace).Dispose();
			NpcSphereTrace = null;
		}
	}

	private float ComputePlayerDither(BP_PhotoCameraConfig_C config, TsBaseCharacter character, float distance, float cameraPitch, float fov)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		SPhotoCameraMoveConfig moveConfig = config.MoveConfig;
		float num = 1f;
		float num2 = Math.Max(moveConfig.RoleHideDistanceRange.X, moveConfig.RoleHideDistanceRange.Y) + 50f;
		float num3 = Math.Min(moveConfig.RoleHideDistanceRange.X, moveConfig.RoleHideDistanceRange.Y) + 50f;
		if (distance < num2)
		{
			num = Math.Min(num, MathUtils.Instance.RangeClamp(distance, num2, num3, 0.3f, 0.01f));
		}
		float num4 = MathUtils.Instance.WrapAngle(cameraPitch);
		float x = moveConfig.HidePitchRange.X;
		float y = moveConfig.HidePitchRange.Y;
		if (num4 > x)
		{
			num = Math.Min(num, MathUtils.Instance.RangeClamp(num4, x, y, 0.3f, 0.01f));
		}
		float num5 = character.CharacterActorComponent?.HalfHeight ?? 0f;
		if (num5 > 0f && (double)distance > 0.0001 && (double)fov > 0.0001)
		{
			double num6 = Math.Atan(num5 / distance) * 57.295780181884766 * 2.0 / (double)fov;
			float x2 = moveConfig.HideSizeInFrameRange.X;
			float y2 = moveConfig.HideSizeInFrameRange.Y;
			if (num6 > (double)x2)
			{
				num = (float)Math.Min(num, MathUtils.Instance.RangeClamp(num6, (double)x2, (double)y2, 0.30000001192092896, 0.009999999776482582));
			}
		}
		return num;
	}

	private void ApplyDither(TsBaseCharacter character, float dither)
	{
		DitheredCharacter = character;
		character.SetDitherEffect(dither, ECharacterDitherType.Fight);
	}

	private void RestoreDither()
	{
		TsBaseCharacter ditheredCharacter = DitheredCharacter;
		if (ditheredCharacter != null && ((UnrealObject)ditheredCharacter).IsValid())
		{
			ditheredCharacter.SetDitherEffect(1f, ECharacterDitherType.Fight);
		}
		DitheredCharacter = null;
	}

	private void UpdateNpcDither(BP_PhotoCameraConfig_C config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (!(config.Type == TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Normal)) && !(config.Type == TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Drone)))
		{
			RestoreAllNpcDither();
			return;
		}
		ACameraActor cameraActor = Host.CameraActor;
		if (cameraActor == null || !((UnrealObject)cameraActor).IsValid())
		{
			return;
		}
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		SPhotoCameraMoveConfig moveConfig = config.MoveConfig;
		float num = Math.Max(moveConfig.RoleHideDistanceRange.X, moveConfig.RoleHideDistanceRange.Y) + 50f;
		float completeHideDistance = Math.Min(moveConfig.RoleHideDistanceRange.X, moveConfig.RoleHideDistanceRange.Y) + 50f;
		UCameraComponent cameraComponent = cameraActor.CameraComponent;
		float num2 = ((cameraComponent != null) ? cameraComponent.AspectRatio : 1f);
		double num3 = MathUtils.Instance.VerticalFovToHorizontally((double)virtualCamera.Fov, (double)num2);
		if (!MathUtils.Instance.IsNearlyEqual((double)CurrentNpcDitherFov, (double)virtualCamera.Fov, (double?)null))
		{
			CurrentNpcDitherFov = virtualCamera.Fov;
			double num4 = Math.Sin(num3 / 2.0 * 0.01745329238474369) * (double)num * 2.0;
			NpcCollisionRadius = (float)MathUtils.Instance.GetTriangleCircumradius((double)num, (double)num, num4);
		}
		Vector tmpVector = TmpVector;
		FVectorDouble val = ((AActor)cameraActor).D_GetActorForwardVector();
		tmpVector.FromUeVector(ref val);
		TmpVector.Normalize(9.99999993922529E-09);
		TmpVector.Multiply((double)NpcCollisionRadius, TmpVector);
		virtualCamera.WorldLocation.Addition(TmpVector, NpcSweepEnd);
		UTraceSphereElement npcSphereTrace = NpcSphereTrace;
		UKuroHitResult hitResult = ((UTraceBaseElement)npcSphereTrace).HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		((UTraceBaseElement)npcSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		npcSphereTrace.Radius = NpcCollisionRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)npcSphereTrace, (IVector)(object)virtualCamera.WorldLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)npcSphereTrace, (IVector)(object)NpcSweepEnd);
		bool flag = TraceElementCommon.Instance.SphereTrace(npcSphereTrace, "PhotoCameraCharacterComponent_NpcSweep");
		int hitCount = ((UTraceBaseElement)npcSphereTrace).HitResult.GetHitCount();
		if (flag)
		{
			UpdateDitheredNpcDistance(((UTraceBaseElement)npcSphereTrace).HitResult, virtualCamera.WorldLocation);
			foreach (KeyValuePair<TsBaseCharacter, float> item in DitheredNpcDistanceMap)
			{
				TsBaseCharacter key = item.Key;
				float value = item.Value;
				if (IsCharacterIgnoreNpcDither(key))
				{
					key.SetDitherEffect(1f);
					continue;
				}
				key.SetDitherEffect(GetNpcDitherValue(value, num, completeHideDistance));
				if (DitheredNpcSet.Contains(key))
				{
					DitheredNpcSet.Remove(key);
				}
				DitheredNpcSet.Add(key);
			}
		}
		int num5 = DitheredNpcSet.Count - hitCount;
		for (int i = 0; i < num5; i++)
		{
			TsBaseCharacter tsBaseCharacter = ((DitheredNpcSet.Count > 0) ? DitheredNpcSet[0] : null);
			if (tsBaseCharacter != null)
			{
				if (IsCharacterRenderingType((AActor?)(object)tsBaseCharacter))
				{
					tsBaseCharacter.SetDitherEffect(1f);
				}
				DitheredNpcSet.Remove(tsBaseCharacter);
			}
		}
	}

	private void UpdateDitheredNpcDistance(UKuroHitResult hitResult, Vector cameraLocation)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int hitCount = hitResult.GetHitCount();
		DitheredNpcDistanceMap.Clear();
		for (int i = 0; i < hitCount; i++)
		{
			if (hitResult.Actors.Get(i).Get() is TsBaseCharacter tsBaseCharacter && IsCharacterRenderingType((AActor?)(object)tsBaseCharacter))
			{
				TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)TmpVector);
				float num = (DitheredNpcDistanceMap.TryGetValue(tsBaseCharacter, out var value) ? value : 9999999f);
				float num2 = (float)Vector.Dist(TmpVector, cameraLocation);
				if (!(num2 >= num))
				{
					DitheredNpcDistanceMap[tsBaseCharacter] = num2;
				}
			}
		}
	}

	private float GetNpcDitherValue(float distance, float startHideDistance, float completeHideDistance)
	{
		if (distance >= startHideDistance)
		{
			return 1f;
		}
		return MathUtils.Instance.RangeClamp(distance, startHideDistance, completeHideDistance, 0.3f, 0.01f);
	}

	private bool IsCharacterIgnoreNpcDither(TsBaseCharacter character)
	{
		Entity? entityNoBlueprint = character.GetEntityNoBlueprint();
		if (entityNoBlueprint == null)
		{
			return false;
		}
		return entityNoBlueprint.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["功能.通用镜头.忽略碰撞隐藏"]) == true;
	}

	private bool IsCharacterRenderingType(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (actor is TsBaseCharacter tsBaseCharacter)
		{
			return CharacterModel.Instance.GetHandle(tsBaseCharacter.GetEntityIdNoBlueprint())?.Valid ?? false;
		}
		return false;
	}

	private void RestoreAllNpcDither()
	{
		foreach (TsBaseCharacter item in DitheredNpcSet)
		{
			if (((UnrealObject)item).IsValid())
			{
				item.SetDitherEffect(1f);
			}
		}
		DitheredNpcSet.Clear();
		DitheredNpcDistanceMap.Clear();
	}

	private void RefreshModeTag()
	{
		RestoreModeTag();
		TArray<string> val = Host.CurrentConfig?.Tags;
		if (val == null)
		{
			return;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		for (int i = 0; i < val.Num(); i++)
		{
			string text = val.Get(i);
			if (!string.IsNullOrEmpty(text))
			{
				if (!GameplayTagDefine.EGameplayTagId.TryGetValue(text, out var value))
				{
					Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照相机模式Tag配置不存在", new ReadOnlySpan<(string, object)>(("tag", (object)text)));
				}
				else if (!AppliedModeTagIds.Contains(value))
				{
					FormationDataController.Instance.AddPlayerTag(playerId, value);
					AppliedModeTagIds.Add(value);
				}
			}
		}
	}

	private void RestoreModeTag()
	{
		if (AppliedModeTagIds.Count == 0)
		{
			return;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		foreach (int appliedModeTagId in AppliedModeTagIds)
		{
			FormationDataController.Instance.RemovePlayerTag(playerId, appliedModeTagId);
		}
		AppliedModeTagIds.Clear();
	}

	private void ApplyModeCollision(TsBaseCharacter? character, PhotoCameraType? mode)
	{
		RestoreModeCollision();
		if (character == null || !mode.HasValue)
		{
			return;
		}
		CharacterActorComponent characterActorComponent = character.CharacterActorComponent;
		if (characterActorComponent != null)
		{
			float defaultRadius = characterActorComponent.DefaultRadius;
			float modeCollisionRadius = PhotographConfig.Instance.GetModeCollisionRadius(mode.Value, defaultRadius);
			if (modeCollisionRadius != defaultRadius)
			{
				CollisionAppliedCharacter = character;
				characterActorComponent.SetRadiusAndHalfHeight(modeCollisionRadius, characterActorComponent.HalfHeight, bUpdateOverlaps: false);
			}
		}
	}

	private void RestoreModeCollision()
	{
		if (CollisionAppliedCharacter != null)
		{
			CharacterActorComponent characterActorComponent = (((UnrealObject)CollisionAppliedCharacter).IsValid() ? CollisionAppliedCharacter.CharacterActorComponent : null);
			CollisionAppliedCharacter = null;
			characterActorComponent?.SetRadiusAndHalfHeight(characterActorComponent.DefaultRadius, characterActorComponent.HalfHeight, bUpdateOverlaps: false);
		}
	}
}
