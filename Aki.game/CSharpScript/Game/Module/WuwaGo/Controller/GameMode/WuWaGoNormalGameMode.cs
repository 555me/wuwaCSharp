using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.WuwaGo.Controller.Role;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameMode;

public class WuWaGoNormalGameMode : WuWaGoGameModeBase
{
	private readonly Vector FollowCameraTargetScratch = Vector.Create();

	private const bool ENABLE_GRID_LINK_DEBUG = true;

	private const bool ENABLE_GEAR_TRACK_DEBUG = false;

	[StaticVariableRuleIgnore]
	private static readonly Vector DebugLocalUpStep = Vector.Create(0.0, 0.0, 20.0);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor DebugColorGreen = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor DebugColorGear = new FLinearColor(1f, 0.4f, 0f, 1f);

	private readonly HashSet<string> DebugGearGridKeys = new HashSet<string>();

	private readonly Vector DebugScratchArrowOrigin = Vector.Create();

	private readonly Vector DebugScratchLocalUp = Vector.Create();

	private readonly Vector DebugScratchLocalHalfDelta = Vector.Create();

	private readonly Vector DebugScratchHalfDeltaWorld = Vector.Create();

	private readonly Vector DebugScratchArrowHalfEnd = Vector.Create();

	private readonly Quat DebugScratchQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected override bool OnStart()
	{
		PrimeFollowCameraToMainControl();
		return true;
	}

	protected override bool OnEnd()
	{
		CameraController.Instance.MainModel.FightCamera?.LogicComponent?.RestoreCameraFromAdjust(1f);
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (WuWaGoModel.Instance.EnableDebug)
		{
			DrawDebug(GameData);
		}
		UpdateFollowCameraToMainControl();
		if (!IsDeathSequenceActive && !IsCinematicPlaying)
		{
			RoundManager.Tick(delta);
		}
	}

	private void PrimeFollowCameraToMainControl()
	{
		if (UpdateFollowCameraToMainControl())
		{
			FightCamera? fightCamera = CameraController.Instance.MainModel.FightCamera;
			if (fightCamera != null)
			{
				((Entity)fightCamera).GetComponent<FightCameraLogicComponent>()?.SnapZoneFollowToCurrentTarget();
			}
		}
	}

	private bool UpdateFollowCameraToMainControl()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		FightCamera? fightCamera = CameraController.Instance.MainModel.FightCamera;
		FightCameraLogicComponent fightCameraLogicComponent = ((fightCamera != null) ? ((Entity)fightCamera).GetComponent<FightCameraLogicComponent>() : null);
		Nullable val = GameData.MainControlRole?.GetWorldLocation();
		if (fightCameraLogicComponent == null || !val.HasValue)
		{
			return false;
		}
		Vector followCameraTargetScratch = FollowCameraTargetScratch;
		FVectorDouble value = val.Value;
		followCameraTargetScratch.FromUeVector(ref value);
		fightCameraLogicComponent.UpdateZoneFollowTargetPosition(FollowCameraTargetScratch);
		return true;
	}

	private void DrawDebug(WuWaGoGameData gameData)
	{
		DrawMainControlCoordinateText(gameData);
		DrawCurProcessUnitArrow(gameData);
		DrawAllGridLinks(gameData);
	}

	private void DrawMainControlCoordinateText(WuWaGoGameData gameData)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val != null)
		{
			Vector val2 = gameData.MainControlRole?.Coordinate;
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, val.ToUeVector(false), $"({val2?.X ?? 0.0},{val2?.Y ?? 0.0},{val2?.Z ?? 0.0})", (AActor)null, (Nullable)DebugColorGreen, 0f);
		}
	}

	private void DrawCurProcessUnitArrow(WuWaGoGameData gameData)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		WuWaGoRoleController curProcessUnit = RoundManager.CurProcessUnit;
		if (curProcessUnit != null)
		{
			Vector worldPositionByCoordinate = WuWaGoUtil.GetWorldPositionByCoordinate(gameData.OriginTransform, curProcessUnit.BaseRole.Coordinate);
			worldPositionByCoordinate.Z += 300.0;
			Vector val = Vector.Create();
			val.DeepCopy(worldPositionByCoordinate);
			val.Z -= 50.0;
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, worldPositionByCoordinate.ToUeVector(false), val.ToUeVector(false), 100f, DebugColorGreen, 1f, 25f);
		}
	}

	private void DrawAllGridLinks(WuWaGoGameData gameData)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (_, wuWaGoGrid2) in gameData.Girds)
		{
			DrawGridLinkDebug(gameData, wuWaGoGrid2, wuWaGoGrid2.LinkedDirections, DebugColorGreen);
		}
	}

	private void DrawGearTrackLinks(WuWaGoGameData gameData)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (WuWaGoGrid item in CollectGearTrackGrids(gameData))
		{
			DrawGridLinkDebug(gameData, item, item.GearLinkDirections, DebugColorGear);
		}
	}

	private IReadOnlyList<WuWaGoGrid> CollectGearTrackGrids(WuWaGoGameData gameData)
	{
		DebugGearGridKeys.Clear();
		List<WuWaGoGrid> list = new List<WuWaGoGrid>();
		foreach (WuWaGoGameplayEntityBase item in gameData.GetGameplayEntitiesByType((EWuWaGoEntityType)4))
		{
			foreach (int trackEntityId in (item as WuWaGoGearTrapEntity).TrackEntityIds)
			{
				WuWaGoGrid gameplayGridByPbDataId = gameData.GetGameplayGridByPbDataId(trackEntityId);
				if (gameplayGridByPbDataId != null && gameplayGridByPbDataId.HasGearPath)
				{
					string coordinateKeyByVector = WuWaGoUtil.GetCoordinateKeyByVector(gameplayGridByPbDataId.Coordinate);
					if (DebugGearGridKeys.Add(coordinateKeyByVector))
					{
						list.Add(gameplayGridByPbDataId);
					}
				}
			}
		}
		return list;
	}

	private void DrawGridLinkDebug(WuWaGoGameData gameData, WuWaGoGrid grid, IReadOnlyList<Vector> directions, FLinearColor color)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I4
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		IWallFrame wallFrame = (((int)grid.GridShape == 0) ? grid.WallFrame : null);
		if ((int)grid.GridShape == 0 && wallFrame == null)
		{
			return;
		}
		Vector worldPositionByCoordinate = WuWaGoUtil.GetWorldPositionByCoordinate(gameData.OriginTransform, grid.Coordinate);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, worldPositionByCoordinate.ToUeVector(false), 15f, 12, (Nullable)color, 1f, 0f);
		UKismetSystemLibrary.D_DrawDebugString((UObject)(object)GlobalData.World, worldPositionByCoordinate.ToUeVector(false), $"{grid.Coordinate.X},{grid.Coordinate.Y},{grid.Coordinate.Z}", (AActor)null, (Nullable)color, 0f);
		Quat rotation = gameData.OriginTransform.GetRotation();
		rotation.Multiply(grid.Rotator.Quaternion((Quat)null), DebugScratchQuat);
		DebugScratchQuat.RotateVector(DebugLocalUpStep, DebugScratchLocalUp);
		worldPositionByCoordinate.Addition(DebugScratchLocalUp, DebugScratchArrowOrigin);
		int singleGridSize = WuWaGoGlobal.Setting.SingleGridSize;
		int num = wallFrame?.WallNormalX ?? 0;
		int num2 = wallFrame?.WallNormalY ?? 0;
		foreach (Vector direction in directions)
		{
			double num3 = ((wallFrame != null) ? (direction.X * (double)num + direction.Y * (double)num2) : 0.0);
			double num4 = direction.X - num3 * (double)num;
			double num5 = direction.Y - num3 * (double)num2;
			double num6 = (((int)grid.GridShape == 1) ? 0.0 : direction.Z);
			double num7 = Math.Max(Math.Max(Math.Abs(num4), Math.Abs(num5)), Math.Abs(num6));
			if (num7 != 0.0)
			{
				double num8 = 0.5 / num7;
				DebugScratchLocalHalfDelta.Set(num4 * num8, num5 * num8, num6 * num8);
				DebugScratchLocalHalfDelta.MultiplyEqual((double)singleGridSize);
				rotation.RotateVector(DebugScratchLocalHalfDelta, DebugScratchHalfDeltaWorld);
				DebugScratchArrowOrigin.Addition(DebugScratchHalfDeltaWorld, DebugScratchArrowHalfEnd);
				UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, DebugScratchArrowOrigin.ToUeVector(false), DebugScratchArrowHalfEnd.ToUeVector(false), 100f, color, 1f, 5f);
			}
		}
	}

	static WuWaGoNormalGameMode()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
	}
}
