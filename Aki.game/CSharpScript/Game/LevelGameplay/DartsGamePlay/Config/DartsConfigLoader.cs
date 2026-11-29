using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Data.Gameplay.Darts;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsConfigLoader
{
	private const float RELEASE_NORMALIZED_TIME = 0.5f;

	private const float PRESENTATION_TASK_TIMEOUT_SECONDS = 10f;

	private const string EMPTY_SOFT_OBJECT_PATH = "None";

	private int LoadGeneration;

	private int LoadingHandle = -1;

	private int SnapshotSequence;

	public UniTask<DartsValueResult<DartsRuntimeConfig>> LoadAsync()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		int generation = ++LoadGeneration;
		UniTaskCompletionSource<DartsValueResult<DartsRuntimeConfig>> completion = new UniTaskCompletionSource<DartsValueResult<DartsRuntimeConfig>>();
		try
		{
			ResourceSystem.Instance.LoadTypeAsync("BP_DartsGameplayConfig_C", (Action)(() =>
			{
				try
				{
					if (generation != LoadGeneration)
					{
						completion.TrySetResult(Cancelled());
					}
					else
					{
						LoadingHandle = ResourceSystem.Instance.LoadAsync<BP_DartsGameplayConfig_C>("/Game/Aki/Data/Gameplay/Darts/DA_DartsGameplayConfig.DA_DartsGameplayConfig", (Action<BP_DartsGameplayConfig_C, string>)((BP_DartsGameplayConfig_C? asset, string _) =>
						{
							LoadingHandle = -1;
							try
							{
								if (generation != LoadGeneration)
								{
									completion.TrySetResult(Cancelled());
								}
								else if (asset == null)
								{
									completion.TrySetResult(DartsResult.FailValue<DartsRuntimeConfig>(EDartsResultCode.ResourceMissing, "Failed to load darts BPDA: /Game/Aki/Data/Gameplay/Darts/DA_DartsGameplayConfig.DA_DartsGameplayConfig"));
								}
								else
								{
									completion.TrySetResult(BuildRuntimeConfig(asset));
								}
							}
							catch (Exception ex3)
							{
								completion.TrySetResult(DartsResult.FailValue<DartsRuntimeConfig>(EDartsResultCode.InvalidConfig, ex3.Message));
							}
						}), 100, "js_undefined");
					}
				}
				catch (Exception ex2)
				{
					completion.TrySetException(ex2);
				}
			}), "js_undefined");
		}
		catch (Exception ex)
		{
			completion.TrySetException(ex);
		}
		return completion.Task;
	}

	public void Cancel()
	{
		LoadGeneration++;
		if (LoadingHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(LoadingHandle);
			LoadingHandle = -1;
		}
	}

	private DartsValueResult<DartsRuntimeConfig> BuildRuntimeConfig(BP_DartsGameplayConfig_C asset)
	{
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = ValidateParallelArrayLengths(asset);
		if (list.Count > 0)
		{
			return DartsResult.FailValue<DartsRuntimeConfig>(EDartsResultCode.InvalidConfig, string.Join(" | ", list));
		}
		DartsValueResult<Dictionary<EDartsMode, DartsModeRule>> dartsValueResult = DartsConfig.Instance.BuildModeRules();
		if (!dartsValueResult.Success || dartsValueResult.Value == null)
		{
			return DartsResult.FailValue<DartsRuntimeConfig>(dartsValueResult.Code, dartsValueResult.Message);
		}
		DartsValueResult<Dictionary<int, DartsDartRuntimeConfig>> dartsValueResult2 = CopyDarts(asset);
		if (!dartsValueResult2.Success || dartsValueResult2.Value == null)
		{
			return DartsResult.FailValue<DartsRuntimeConfig>(dartsValueResult2.Code, dartsValueResult2.Message);
		}
		DartsBoardLayoutRuntimeConfig dartsBoardLayoutRuntimeConfig = CopyBoardLayout(asset);
		DartsBoardGeometryConfig dartsBoardGeometryConfig = DartsRuleConstants.BuildBoardGeometry(dartsBoardLayoutRuntimeConfig.LogicalBoardDiameterMm, asset.InnerBullRadiusMm, asset.OuterBullRadiusMm, asset.TripleInnerRadiusMm, asset.TripleOuterRadiusMm, asset.DoubleInnerRadiusMm, asset.DoubleOuterRadiusMm);
		DartsAiRuntimeConfig dartsAiRuntimeConfig = CopyAiConfig(asset);
		DartsProjectilePresentationRuntimeConfig projectilePresentation = CopyProjectilePresentation(asset);
		DartsValueResult<string> dartsValueResult3 = CopyRequiredTexturePath(asset.NanzhuIcon, "NanzhuIcon");
		if (!dartsValueResult3.Success || dartsValueResult3.Value == null)
		{
			return DartsResult.FailValue<DartsRuntimeConfig>(dartsValueResult3.Code, dartsValueResult3.Message);
		}
		DartsValueResult<string> dartsValueResult4 = CopyRequiredTexturePath(asset.NvzhuIcon, "NvzhuIcon");
		if (!dartsValueResult4.Success || dartsValueResult4.Value == null)
		{
			return DartsResult.FailValue<DartsRuntimeConfig>(dartsValueResult4.Code, dartsValueResult4.Message);
		}
		DartsValueResult<DartsAimPresentationRuntimeConfig> dartsValueResult5 = CopyAimPresentation(asset);
		if (!dartsValueResult5.Success || dartsValueResult5.Value == null)
		{
			return DartsResult.FailValue<DartsRuntimeConfig>(dartsValueResult5.Code, dartsValueResult5.Message);
		}
		DartsTuningConfigSource dartsTuningConfigSource = new DartsTuningConfigSource
		{
			ConfigVersion = asset.ConfigVersion,
			HelpId = asset.HelpId,
			PlayerThrowDartDuration = asset.PlayerThrowDartDuration,
			ExchangeTurnDuration = asset.ExchangeTurnDuration,
			SettlementDuration = asset.SettlementDuration,
			MaterialHitDurationSeconds = asset.MaterialHitDurationSeconds,
			MaterialRefreshDurationSeconds = asset.MaterialRefreshDurationSeconds,
			PlayableRolePrepareCameraOffsetCm = asset.PlayableRolePrepareCameraOffsetCm,
			PrepareViewCameraRelativeTransform = asset.PrepareViewCameraRelativeTransform,
			PrepareViewCameraFOV = asset.PrepareViewCameraFOV,
			MotionQte = CopyMotionQte(asset),
			Ai = dartsAiRuntimeConfig,
			ProjectilePresentation = projectilePresentation,
			Darts = NoLinq.ToList<DartsDartRuntimeConfig>((IEnumerable<DartsDartRuntimeConfig>)dartsValueResult2.Value.Values),
			BoardGeometry = dartsBoardGeometryConfig,
			BoardLayout = dartsBoardLayoutRuntimeConfig,
			DebugPresentation = CopyDebugPresentation(asset)
		};
		DartsConfigValidationResult dartsConfigValidationResult = DartsConfigValidator.Validate(dartsTuningConfigSource);
		if (!dartsConfigValidationResult.IsValid)
		{
			return DartsResult.FailValue<DartsRuntimeConfig>(EDartsResultCode.InvalidConfig, string.Join(" | ", dartsConfigValidationResult.Errors));
		}
		foreach (string warning in dartsConfigValidationResult.Warnings)
		{
			Log.Instance.Warn((ELogModule)47, (ELogAuthor)105, "[DartsConfigLoader] Config warning", new ReadOnlySpan<(string, object)>(("warning", (object)warning)));
		}
		DartsValueResult<Dictionary<int, DartsResolvedDartConfig>> dartsValueResult6 = BuildResolvedDarts(dartsTuningConfigSource.MotionQte, dartsValueResult2.Value);
		if (!dartsValueResult6.Success || dartsValueResult6.Value == null)
		{
			return DartsResult.FailValue<DartsRuntimeConfig>(dartsValueResult6.Code, dartsValueResult6.Message);
		}
		DartsCanonicalBoardLookup boardLookup = new DartsCanonicalBoardLookup(dartsBoardGeometryConfig);
		return DartsResult.OkValue(new DartsRuntimeConfig
		{
			SnapshotId = $"{asset.ConfigVersion}-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{++SnapshotSequence}",
			ConfigVersion = asset.ConfigVersion,
			HelpId = dartsTuningConfigSource.HelpId,
			NeedRemainProjectile = asset.NeedRemainProjectile,
			PlayerThrowDartDuration = dartsTuningConfigSource.PlayerThrowDartDuration,
			ExchangeTurnDuration = dartsTuningConfigSource.ExchangeTurnDuration,
			SettlementDuration = dartsTuningConfigSource.SettlementDuration,
			MaterialHitDurationSeconds = dartsTuningConfigSource.MaterialHitDurationSeconds,
			MaterialRefreshDurationSeconds = dartsTuningConfigSource.MaterialRefreshDurationSeconds,
			GreetingSequencePath = ((FSoftObjectPtr)asset.GreetingSeq).ToAssetPathName(),
			ExchangeTurnSequencePath = ((FSoftObjectPtr)asset.ExchangeTurnSeq).ToAssetPathName(),
			FemaleCheckoutSequencePath = ((FSoftObjectPtr)asset.CheckoutSeq).ToAssetPathName(),
			MaleCheckoutSequencePath = ((FSoftObjectPtr)asset.CheckoutMaleSeq).ToAssetPathName(),
			VictorySequencePath = ((FSoftObjectPtr)asset.VictorySeq).ToAssetPathName(),
			DefeatSequencePath = ((FSoftObjectPtr)asset.DefeatSeq).ToAssetPathName(),
			PlayableRolePrepareCameraOffsetCm = dartsTuningConfigSource.PlayableRolePrepareCameraOffsetCm,
			PrepareViewCameraRelativeTransform = dartsTuningConfigSource.PrepareViewCameraRelativeTransform,
			PrepareViewCameraFOV = dartsTuningConfigSource.PrepareViewCameraFOV,
			Rule = DartsRuleConstants.BuildRuntimeConfig(dartsValueResult.Value, dartsBoardGeometryConfig),
			BoardLayout = dartsBoardLayoutRuntimeConfig,
			AimPresentation = dartsValueResult5.Value,
			Flight = DartsRuleConstants.BuildFlightConstants(),
			MotionQte = dartsTuningConfigSource.MotionQte,
			Ai = dartsAiRuntimeConfig,
			BoardLookup = boardLookup,
			CheckoutSolver = new DartsCheckoutSolver(boardLookup, dartsAiRuntimeConfig.CheckoutSearchMaxNodes, dartsAiRuntimeConfig.CheckoutMaxRemain),
			ProjectilePresentation = projectilePresentation,
			MalePlayerIconPath = dartsValueResult3.Value,
			FemalePlayerIconPath = dartsValueResult4.Value,
			DartsById = dartsValueResult2.Value,
			ResolvedDartsById = dartsValueResult6.Value,
			DebugPresentation = dartsTuningConfigSource.DebugPresentation
		});
	}

	private static DartsValueResult<Dictionary<int, DartsResolvedDartConfig>> BuildResolvedDarts(DartsMotionQteRuntimeConfig motion, IReadOnlyDictionary<int, DartsDartRuntimeConfig> darts)
	{
		Dictionary<int, DartsResolvedDartConfig> dictionary = new Dictionary<int, DartsResolvedDartConfig>(darts.Count);
		foreach (var (key, dart) in darts)
		{
			DartsValueResult<DartsResolvedDartConfig> dartsValueResult = DartsRuntimeConfigUtils.ResolveDartConfig(motion, dart);
			if (!dartsValueResult.Success)
			{
				return DartsResult.FailValue<Dictionary<int, DartsResolvedDartConfig>>(dartsValueResult.Code, dartsValueResult.Message);
			}
			dictionary.Add(key, dartsValueResult.Value);
		}
		return DartsResult.OkValue(dictionary);
	}

	private static DartsValueResult<Dictionary<int, DartsDartRuntimeConfig>> CopyDarts(BP_DartsGameplayConfig_C asset)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DartItem> items = DartsConfig.Instance.GetItems();
		if (items == null || items.Count == 0)
		{
			return DartsResult.FailValue<Dictionary<int, DartsDartRuntimeConfig>>(EDartsResultCode.MissingData, "DartItem config is empty");
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DartItem item in items)
		{
			DartItem current = item;
			hashSet.Add(current.Id);
		}
		Dictionary<int, DartsDartRuntimeConfig> dictionary = new Dictionary<int, DartsDartRuntimeConfig>();
		for (int i = 0; i < asset.DartIds.Num(); i++)
		{
			int num = asset.DartIds.Get(i);
			if (!hashSet.Contains(num))
			{
				return DartsResult.FailValue<Dictionary<int, DartsDartRuntimeConfig>>(EDartsResultCode.InvalidConfig, $"BPDA references missing DartItem {num}");
			}
			TSoftObjectPtr<UStaticMesh> val = asset.DartMesh.Get(i);
			if (val == (TSoftObjectPtr<UStaticMesh>)null || !ObjectUtils.SoftObjectReferenceValid<UStaticMesh>(val))
			{
				return DartsResult.FailValue<Dictionary<int, DartsDartRuntimeConfig>>(EDartsResultCode.InvalidConfig, $"BPDA DartMesh is invalid for DartItem {num}");
			}
			string meshPath = ((FSoftObjectPtr)val).ToAssetPathName();
			DartsValueResult<string> dartsValueResult = CopyOptionalEffectPath(asset.DartHitFx.Get(i), $"{"DartHitFx"}[{i}]");
			if (!dartsValueResult.Success || dartsValueResult.Value == null)
			{
				return DartsResult.FailValue<Dictionary<int, DartsDartRuntimeConfig>>(dartsValueResult.Code, dartsValueResult.Message);
			}
			DartsValueResult<string> dartsValueResult2 = CopyOptionalEffectPath(asset.DartTrailFx.Get(i), $"{"DartTrailFx"}[{i}]");
			if (!dartsValueResult2.Success || dartsValueResult2.Value == null)
			{
				return DartsResult.FailValue<Dictionary<int, DartsDartRuntimeConfig>>(dartsValueResult2.Code, dartsValueResult2.Message);
			}
			if (!dictionary.TryAdd(num, new DartsDartRuntimeConfig
			{
				DartId = num,
				MeshPath = meshPath,
				HitEffectPath = dartsValueResult.Value,
				TrailEffectPath = dartsValueResult2.Value,
				PerfectWindowOverrideRatio = asset.DartPerfectWindowOverrideRatio.Get(i),
				GoodWindowOverrideRatio = asset.DartGoodWindowOverrideRatio.Get(i),
				ScatterRadiusGoodOverrideMm = asset.DartAimInnerRadiusOverrideMm.Get(i),
				ScatterRadiusBadOverrideMm = asset.DartAimOuterRadiusOverrideMm.Get(i),
				RandomMoveSpeedMouseOverride = asset.DartRandomMoveSpeedMouseOverride.Get(i),
				RandomMoveSpeedJoystickOverride = asset.DartRandomMoveSpeedJoystickOverride.Get(i)
			}))
			{
				return DartsResult.FailValue<Dictionary<int, DartsDartRuntimeConfig>>(EDartsResultCode.InvalidConfig, $"BPDA contains duplicate DartId {num}");
			}
		}
		foreach (int item2 in hashSet)
		{
			if (!dictionary.ContainsKey(item2))
			{
				return DartsResult.FailValue<Dictionary<int, DartsDartRuntimeConfig>>(EDartsResultCode.InvalidConfig, $"BPDA tuning is missing for DartItem {item2}");
			}
		}
		return DartsResult.OkValue(dictionary);
	}

	private static DartsAiRuntimeConfig CopyAiConfig(BP_DartsGameplayConfig_C asset)
	{
		return new DartsAiRuntimeConfig
		{
			CheckoutMaxRemain = 180,
			CatchUpScoreGap = (int)asset.CatchUpScoreGap,
			CheckoutSearchMaxNodes = 256,
			TargetSelectionMaxAttempts = 16,
			AccuracySampleMaxAttempts = 8,
			FinalRoundReplanMaxAttempts = 16,
			MaxProjectilesPerAction = 3,
			AiActionIntervalSeconds = asset.AiActionIntervalSeconds,
			PresentationBarrierTimeoutSeconds = asset.PresentationBarrierTimeoutSeconds,
			EnablePlanTrace = asset.EnablePlanTrace
		};
	}

	private static DartsProjectilePresentationRuntimeConfig CopyProjectilePresentation(BP_DartsGameplayConfig_C asset)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new DartsProjectilePresentationRuntimeConfig
		{
			ProjectileSpawnOffsetCameraLocalCm = asset.ProjectileSpawnOffsetCameraLocalCm,
			ProjectileFlightDurationSeconds = asset.ProjectileFlightDurationSeconds,
			ProjectileArcHeightCm = asset.ProjectileArcHeightCm,
			ProjectileMissContinueSeconds = asset.ProjectileMissContinueSeconds,
			ProjectileActorPoolCapacity = 6,
			ProjectileScale = asset.ProjectileScale
		};
	}

	private static DartsValueResult<string> CopyRequiredTexturePath(TSoftObjectPtr<UTexture> textureReference, string fieldName)
	{
		return CopyRequiredAssetPath<UTexture>(textureReference, fieldName);
	}

	private static DartsValueResult<string> CopyRequiredSpritePath(TSoftObjectPtr<ULGUITexturePackerSpriteData> spriteReference, string fieldName)
	{
		return CopyRequiredAssetPath<ULGUITexturePackerSpriteData>(spriteReference, fieldName);
	}

	private static DartsValueResult<string> CopyOptionalEffectPath(TSoftObjectPtr<UPrimaryDataAsset>? effectReference, string fieldName)
	{
		if (effectReference == (TSoftObjectPtr<UPrimaryDataAsset>)null)
		{
			return DartsResult.OkValue(string.Empty);
		}
		string text = ((FSoftObjectPtr)effectReference).ToAssetPathName();
		if (string.IsNullOrWhiteSpace(text) || text == "None")
		{
			return DartsResult.OkValue(string.Empty);
		}
		if (!ObjectUtils.SoftObjectReferenceValid<UPrimaryDataAsset>(effectReference))
		{
			return DartsResult.FailValue<string>(EDartsResultCode.InvalidConfig, "Darts BPDA effect asset is invalid: " + fieldName);
		}
		return DartsResult.OkValue(text);
	}

	private static DartsValueResult<string> CopyRequiredAssetPath<TAsset>(TSoftObjectPtr<TAsset> assetReference, string fieldName) where TAsset : UnrealUObject
	{
		string value = ((FSoftObjectPtr)assetReference).ToAssetPathName();
		if (string.IsNullOrWhiteSpace(value))
		{
			return DartsResult.FailValue<string>(EDartsResultCode.ResourceMissing, "Darts BPDA asset is missing: " + fieldName);
		}
		return DartsResult.OkValue(value);
	}

	private static DartsValueResult<DartsAimPresentationRuntimeConfig> CopyAimPresentation(BP_DartsGameplayConfig_C asset)
	{
		if (!float.IsFinite(asset.AimScoreTipChangePosLimitMm) || asset.AimScoreTipChangePosLimitMm < 0f)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(EDartsResultCode.InvalidConfig, "AimScoreTipChangePosLimitMm must be non-negative");
		}
		DartsValueResult<string> dartsValueResult = CopyRequiredTexturePath(asset.QteScaleBadPath, "QteScaleBadPath");
		if (!dartsValueResult.Success || dartsValueResult.Value == null)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(dartsValueResult.Code, dartsValueResult.Message);
		}
		DartsValueResult<string> dartsValueResult2 = CopyRequiredTexturePath(asset.QteScaleGoodPath, "QteScaleGoodPath");
		if (!dartsValueResult2.Success || dartsValueResult2.Value == null)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(dartsValueResult2.Code, dartsValueResult2.Message);
		}
		DartsValueResult<string> dartsValueResult3 = CopyRequiredTexturePath(asset.QteScalePerfectPath, "QteScalePerfectPath");
		if (!dartsValueResult3.Success || dartsValueResult3.Value == null)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(dartsValueResult3.Code, dartsValueResult3.Message);
		}
		DartsValueResult<string> dartsValueResult4 = CopyRequiredSpritePath(asset.QteBackgroundBadPath, "QteBackgroundBadPath");
		if (!dartsValueResult4.Success || dartsValueResult4.Value == null)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(dartsValueResult4.Code, dartsValueResult4.Message);
		}
		DartsValueResult<string> dartsValueResult5 = CopyRequiredSpritePath(asset.QteBackgroundGoodPath, "QteBackgroundGoodPath");
		if (!dartsValueResult5.Success || dartsValueResult5.Value == null)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(dartsValueResult5.Code, dartsValueResult5.Message);
		}
		DartsValueResult<string> dartsValueResult6 = CopyRequiredSpritePath(asset.QteBackgroundPerfectPath, "QteBackgroundPerfectPath");
		if (!dartsValueResult6.Success || dartsValueResult6.Value == null)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(dartsValueResult6.Code, dartsValueResult6.Message);
		}
		DartsValueResult<string> dartsValueResult7 = CopyRequiredSpritePath(asset.DartGameScoreFrameYellow, "DartGameScoreFrameYellow");
		if (!dartsValueResult7.Success || dartsValueResult7.Value == null)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(dartsValueResult7.Code, dartsValueResult7.Message);
		}
		DartsValueResult<string> dartsValueResult8 = CopyRequiredSpritePath(asset.DartGameScoreFrameRed, "DartGameScoreFrameRed");
		if (!dartsValueResult8.Success || dartsValueResult8.Value == null)
		{
			return DartsResult.FailValue<DartsAimPresentationRuntimeConfig>(dartsValueResult8.Code, dartsValueResult8.Message);
		}
		return DartsResult.OkValue(new DartsAimPresentationRuntimeConfig
		{
			AimScoreTipChangePosLimitMm = asset.AimScoreTipChangePosLimitMm,
			QteScaleBadPath = dartsValueResult.Value,
			QteScaleGoodPath = dartsValueResult2.Value,
			QteScalePerfectPath = dartsValueResult3.Value,
			QteBackgroundBadPath = dartsValueResult4.Value,
			QteBackgroundGoodPath = dartsValueResult5.Value,
			QteBackgroundPerfectPath = dartsValueResult6.Value,
			DartGameScoreFrameYellowPath = dartsValueResult7.Value,
			DartGameScoreFrameRedPath = dartsValueResult8.Value
		});
	}

	private static DartsMotionQteRuntimeConfig CopyMotionQte(BP_DartsGameplayConfig_C asset)
	{
		return new DartsMotionQteRuntimeConfig
		{
			GamepadAimScale = asset.GamepadAimScale,
			MobileAimScale = asset.MobileAimScale,
			AimDeadZone = asset.AimDeadZone,
			RandomInitialRadiusMinMm = asset.RandomInitialRadiusMinMm,
			RandomInitialRadiusMaxMm = asset.RandomInitialRadiusMaxMm,
			RandomMoveSpeedMouseMmPerSecond = asset.RandomMoveSpeedMouseMmPerSecond,
			RandomMoveSpeedJoystickMmPerSecond = asset.RandomMoveSpeedJoystickMmPerSecond,
			RandomDirectionIntervalMinSeconds = asset.RandomDirectionIntervalMinSeconds,
			RandomDirectionIntervalMaxSeconds = asset.RandomDirectionIntervalMaxSeconds,
			RandomTurnSpeedDegreesPerSecond = asset.RandomTurnSpeedDegreesPerSecond,
			RandomDirectionMaxChangeDegrees = asset.RandomDirectionMaxChangeDegrees,
			RandomBoundarySteerDistanceMm = asset.RandomBoundarySteerDistanceMm,
			MouseDeltaSensitivityMm = asset.MouseDeltaSensitivityMm,
			MouseInputWeight = asset.MouseInputWeight,
			MouseIntentHoldSeconds = asset.MouseIntentHoldSeconds,
			GamepadInputWeight = asset.GamepadInputWeight,
			MobileInputWeight = asset.MobileInputWeight,
			StickResponseExponent = asset.StickResponseExponent,
			FullPullBlendStart = asset.FullPullBlendStart,
			SnapToRandomSpeedMmPerSecond = asset.SnapToRandomSpeedMmPerSecond,
			SnapDistanceEpsilonMm = asset.SnapDistanceEpsilonMm,
			AimSimulationStepSeconds = asset.AimSimulationStepSeconds,
			PerfectWindowRatio = asset.PerfectWindowRatio,
			GoodWindowRatio = asset.GoodWindowRatio,
			QteCycleDurationSeconds = asset.QteCycleDurationSeconds,
			ScatterRadiusPerfectMm = asset.ScatterRadiusPerfectMm,
			ScatterRadiusGoodMm = asset.ScatterRadiusGoodMm,
			ScatterRadiusBadMm = asset.ScatterRadiusBadMm
		};
	}

	private static DartsDebugPresentationRuntimeConfig CopyDebugPresentation(BP_DartsGameplayConfig_C asset)
	{
		return new DartsDebugPresentationRuntimeConfig
		{
			IsDebugMode = asset.IsDebugMode,
			MarkerSizePx = asset.MarkerSizePx,
			ShowBoardRings = asset.ShowBoardRings,
			ShowSectorNumbers = asset.ShowSectorNumbers,
			ShowAimPoint = asset.ShowAimPoint,
			ShowFinalPoint = asset.ShowFinalPoint,
			ReleaseFallbackNormalizedTime = 0.5f,
			TaskTimeoutSeconds = 10f
		};
	}

	private static DartsBoardLayoutRuntimeConfig CopyBoardLayout(BP_DartsGameplayConfig_C asset)
	{
		return new DartsBoardLayoutRuntimeConfig
		{
			LogicalBoardDiameterMm = asset.LogicalBoardDiameterMm,
			ModelOuterDiameterMm = asset.ModelOuterDiameterMm,
			ModelDecorationOuterDiameterMm = asset.ModelDecorationOuterDiameterMm,
			BoardRadiusRatio = asset.BoardRadiusRatio,
			SafeZonePaddingPx = asset.SafeZonePaddingPx,
			BoardCenterNormalizedX = asset.BoardCenterNormalizedX,
			BoardCenterNormalizedY = asset.BoardCenterNormalizedY,
			CameraFovDegrees = asset.CameraFovDegrees,
			ProjectionTolerancePx = asset.ProjectionTolerancePx,
			ProjectionToleranceRatio = asset.ProjectionToleranceRatio
		};
	}

	private static List<string> ValidateParallelArrayLengths(BP_DartsGameplayConfig_C asset)
	{
		List<string> list = new List<string>();
		ValidateArrayGroup("Darts", new (string, int)[10]
		{
			("DartIds", asset.DartIds.Num()),
			("DartMesh", asset.DartMesh.Num()),
			("DartHitFx", asset.DartHitFx.Num()),
			("DartTrailFx", asset.DartTrailFx.Num()),
			("DartAimInnerRadiusOverrideMm", asset.DartAimInnerRadiusOverrideMm.Num()),
			("DartAimOuterRadiusOverrideMm", asset.DartAimOuterRadiusOverrideMm.Num()),
			("DartPerfectWindowOverrideRatio", asset.DartPerfectWindowOverrideRatio.Num()),
			("DartGoodWindowOverrideRatio", asset.DartGoodWindowOverrideRatio.Num()),
			("DartRandomMoveSpeedMouseOverride", asset.DartRandomMoveSpeedMouseOverride.Num()),
			("DartRandomMoveSpeedJoystickOverride", asset.DartRandomMoveSpeedJoystickOverride.Num())
		}, list);
		return list;
	}

	private static void ValidateArrayGroup(string group, (string Name, int Length)[] fields, List<string> errors, int? requiredLength = null)
	{
		int num = requiredLength ?? fields[0].Length;
		for (int i = 0; i < fields.Length; i++)
		{
			if (fields[i].Length != num)
			{
				List<string> list = new List<string>();
				for (int j = 0; j < fields.Length; j++)
				{
					var (value, value2) = fields[j];
					list.Add($"{value}={value2}");
				}
				errors.Add($"{group} parallel array lengths must equal {num}: {string.Join(", ", list)}");
				break;
			}
		}
	}

	private static DartsValueResult<DartsRuntimeConfig> Cancelled()
	{
		return DartsResult.FailValue<DartsRuntimeConfig>(EDartsResultCode.Cancelled, "Darts config load was cancelled");
	}
}
