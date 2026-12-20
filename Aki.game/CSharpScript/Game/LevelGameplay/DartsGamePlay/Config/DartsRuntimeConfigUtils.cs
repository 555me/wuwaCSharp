namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsRuntimeConfigUtils
{
	public const float INHERIT_OVERRIDE_VALUE = -1f;

	public static DartsValueResult<DartsResolvedDartConfig> ResolveDartConfig(DartsMotionQteRuntimeConfig motion, DartsDartRuntimeConfig dart)
	{
		DartsValueResult<float?> dartsValueResult = ResolveOverride(dart.PerfectWindowOverrideRatio, motion.PerfectWindowRatio);
		if (dartsValueResult.Success)
		{
			float? value = dartsValueResult.Value;
			if (value.HasValue)
			{
				float valueOrDefault = value.GetValueOrDefault();
				DartsValueResult<float?> dartsValueResult2 = ResolveOverride(dart.GoodWindowOverrideRatio, motion.GoodWindowRatio);
				if (dartsValueResult2.Success)
				{
					value = dartsValueResult2.Value;
					if (value.HasValue)
					{
						float valueOrDefault2 = value.GetValueOrDefault();
						DartsValueResult<float?> dartsValueResult3 = ResolveOverride(dart.ScatterRadiusGoodOverrideMm, motion.ScatterRadiusGoodMm);
						if (dartsValueResult3.Success)
						{
							value = dartsValueResult3.Value;
							if (value.HasValue)
							{
								float valueOrDefault3 = value.GetValueOrDefault();
								DartsValueResult<float?> dartsValueResult4 = ResolveOverride(dart.ScatterRadiusBadOverrideMm, motion.ScatterRadiusBadMm);
								if (dartsValueResult4.Success)
								{
									value = dartsValueResult4.Value;
									if (value.HasValue)
									{
										float valueOrDefault4 = value.GetValueOrDefault();
										DartsValueResult<float?> dartsValueResult5 = ResolveOverride(dart.RandomMoveSpeedMouseOverride, motion.RandomMoveSpeedMouseMmPerSecond);
										if (dartsValueResult5.Success)
										{
											value = dartsValueResult5.Value;
											if (value.HasValue)
											{
												float valueOrDefault5 = value.GetValueOrDefault();
												DartsValueResult<float?> dartsValueResult6 = ResolveOverride(dart.RandomMoveSpeedJoystickOverride, motion.RandomMoveSpeedJoystickMmPerSecond);
												if (dartsValueResult6.Success)
												{
													value = dartsValueResult6.Value;
													if (value.HasValue)
													{
														float valueOrDefault6 = value.GetValueOrDefault();
														if (valueOrDefault >= valueOrDefault2)
														{
															return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, $"Dart {dart.DartId}: PerfectWindowRatio must be smaller than GoodWindowRatio");
														}
														if (motion.ScatterRadiusPerfectMm > valueOrDefault3 || valueOrDefault3 > valueOrDefault4)
														{
															return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, $"Dart {dart.DartId}: scatter radii must be non-decreasing from Perfect to Bad");
														}
														if (motion.SnapToRandomSpeedMmPerSecond <= valueOrDefault6)
														{
															return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, $"Dart {dart.DartId}: SnapToRandomSpeedMmPerSecond must be greater than RandomMoveSpeedJoystickMmPerSecond");
														}
														return DartsResult.OkValue(new DartsResolvedDartConfig
														{
															DartId = dart.DartId,
															PerfectWindowRatio = valueOrDefault,
															GoodWindowRatio = valueOrDefault2,
															ScatterRadiusPerfectMm = motion.ScatterRadiusPerfectMm,
															ScatterRadiusGoodMm = valueOrDefault3,
															ScatterRadiusBadMm = valueOrDefault4,
															RandomMoveSpeedMouseMmPerSecond = valueOrDefault5,
															RandomMoveSpeedJoystickMmPerSecond = valueOrDefault6
														});
													}
												}
												return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, dartsValueResult6.Message);
											}
										}
										return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, dartsValueResult5.Message);
									}
								}
								return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, dartsValueResult4.Message);
							}
						}
						return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, dartsValueResult3.Message);
					}
				}
				return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, dartsValueResult2.Message);
			}
		}
		return DartsResult.FailValue<DartsResolvedDartConfig>(EDartsResultCode.InvalidConfig, dartsValueResult.Message);
	}

	private static DartsValueResult<float?> ResolveOverride(float overrideValue, float baseline)
	{
		if (overrideValue != -1f && overrideValue < 0f)
		{
			return DartsResult.FailValue<float?>(EDartsResultCode.InvalidConfig, $"Darts override must be -1 or non-negative: {overrideValue}");
		}
		return DartsResult.OkValue((float?)((overrideValue == -1f) ? baseline : overrideValue));
	}
}
