using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public class DartsBoardMappingUtil
{
	public static DartsScreenGeometry BuildScreenGeometry(float viewportWidth, float viewportHeight, DartsBoardLayoutRuntimeConfig config)
	{
		float max = MathF.Max(0f, (MathF.Min(viewportWidth, viewportHeight) - 2f) * 0.5f);
		float num = Math.Clamp(config.SafeZonePaddingPx, 0f, max);
		return BuildScreenGeometry(new DartsRect
		{
			MinX = 0f,
			MinY = 0f,
			MaxX = viewportWidth,
			MaxY = viewportHeight
		}, new DartsRect
		{
			MinX = num,
			MinY = num,
			MaxX = viewportWidth - num,
			MaxY = viewportHeight - num
		}, config.BoardRadiusRatio, config.BoardCenterNormalizedX, config.BoardCenterNormalizedY);
	}

	public static DartsScreenGeometry BuildScreenGeometry(DartsRect viewRect, DartsRect safeZone, float radiusRatio, float centerNormalizedX, float centerNormalizedY)
	{
		if (viewRect.MaxX <= viewRect.MinX || viewRect.MaxY <= viewRect.MinY)
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsBoardMappingUtil] ViewRect must have positive size", default(ReadOnlySpan<(string, object)>));
			return new DartsScreenGeometry
			{
				ViewRect = viewRect,
				SafeZone = safeZone,
				CenterXpx = 0f,
				CenterYpx = 0f,
				RadiusPx = 1f,
				WasSafeZoneClamped = true
			};
		}
		float num = viewRect.MaxX - viewRect.MinX;
		float num2 = viewRect.MaxY - viewRect.MinY;
		float num3 = viewRect.MinX + num * centerNormalizedX;
		float num4 = viewRect.MinY + num2 * centerNormalizedY;
		float num5 = radiusRatio * MathF.Min(num, num2);
		float y = MathF.Max(0f, MathF.Min(MathF.Min(num3 - safeZone.MinX, safeZone.MaxX - num3), MathF.Min(num4 - safeZone.MinY, safeZone.MaxY - num4)));
		float num6 = MathF.Min(num5, y);
		return new DartsScreenGeometry
		{
			ViewRect = viewRect,
			SafeZone = safeZone,
			CenterXpx = num3,
			CenterYpx = num4,
			RadiusPx = num6,
			WasSafeZoneClamped = (num6 < num5)
		};
	}

	public static FVector2D BoardLocalToScreen(DartsBoardLocal localMm, DartsBoardLayoutSnapshot layout)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		DartsScreenGeometry screenGeometry = layout.ScreenGeometry;
		if (screenGeometry.RadiusPx <= 0f || layout.LogicalBoardRadiusMm <= 0f)
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsBoardMappingUtil] Screen radius must be positive", default(ReadOnlySpan<(string, object)>));
			return new FVector2D(screenGeometry.CenterXpx, screenGeometry.CenterYpx);
		}
		return new FVector2D(screenGeometry.CenterXpx + localMm.Xmm / layout.LogicalBoardRadiusMm * screenGeometry.RadiusPx, screenGeometry.CenterYpx - localMm.Ymm / layout.LogicalBoardRadiusMm * screenGeometry.RadiusPx);
	}

	public static FVector BoardLocalToWorld(DartsBoardLocal localMm, DartsBoardLayoutSnapshot layout)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		DartsBoardFrame boardFrame = layout.BoardFrame;
		if (boardFrame.ModelOuterRadiusWorld <= 0f || layout.LogicalBoardRadiusMm <= 0f)
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsBoardMappingUtil] World radius must be positive", default(ReadOnlySpan<(string, object)>));
			return new FVector(boardFrame.Center.X, boardFrame.Center.Y, boardFrame.Center.Z);
		}
		float num = boardFrame.ModelOuterRadiusWorld / layout.LogicalBoardRadiusMm;
		return new FVector(boardFrame.Center.X + boardFrame.Right.X * localMm.Xmm * num + boardFrame.Up.X * localMm.Ymm * num, boardFrame.Center.Y + boardFrame.Right.Y * localMm.Xmm * num + boardFrame.Up.Y * localMm.Ymm * num, boardFrame.Center.Z + boardFrame.Right.Z * localMm.Xmm * num + boardFrame.Up.Z * localMm.Ymm * num);
	}

	public static DartsVector2 BoardLocalToMaterialUv(DartsBoardLocal localMm, float logicalBoardRadiusMm)
	{
		float num = logicalBoardRadiusMm * 2f;
		return new DartsVector2(Math.Clamp(0.5f + localMm.Xmm * 0.95f / num, 0f, 1f), Math.Clamp(0.5f - localMm.Ymm * 0.95f / num, 0f, 1f));
	}

	public static DartsProjectionValidation ValidateProjectionLoop(DartsBoardLayoutSnapshot layout, DartsBoardGeometryConfig boardGeometry, Func<FVector, FVector2D> projectWorld)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		List<DartsBoardLocal> list = BuildValidationSamples(boardGeometry);
		List<DartsProjectionSample> list2 = new List<DartsProjectionSample>();
		float num = 0f;
		foreach (DartsBoardLocal item in list)
		{
			FVector2D val = BoardLocalToScreen(item, layout);
			FVector2D val2 = projectWorld(BoardLocalToWorld(item, layout));
			float num2 = val.X;
			float num3 = val.Y;
			float num4 = val2.X;
			float num5 = val2.Y;
			float num6 = MathF.Sqrt((num2 - num4) * (num2 - num4) + (num3 - num5) * (num3 - num5));
			num = MathF.Max(num, num6);
			list2.Add(new DartsProjectionSample
			{
				LocalMm = item,
				ExpectedXpx = num2,
				ExpectedYpx = num3,
				ProjectedXpx = num4,
				ProjectedYpx = num5,
				ErrorPx = num6
			});
		}
		return new DartsProjectionValidation
		{
			IsValid = (num <= layout.EffectiveProjectionTolerancePx),
			MaxErrorPx = num,
			Samples = list2
		};
	}

	private static List<DartsBoardLocal> BuildValidationSamples(DartsBoardGeometryConfig geometry)
	{
		List<DartsBoardLocal> list = new List<DartsBoardLocal>
		{
			new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = 0f
			},
			new DartsBoardLocal
			{
				Xmm = geometry.BoardRadiusMm,
				Ymm = 0f
			},
			new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = geometry.BoardRadiusMm
			}
		};
		foreach (float item in new List<float>
		{
			geometry.InnerBullRadiusMm,
			geometry.OuterBullRadiusMm,
			(geometry.TripleInnerMm + geometry.TripleOuterMm) * 0.5f,
			(geometry.DoubleInnerMm + geometry.DoubleOuterMm) * 0.5f,
			geometry.DoubleOuterMm
		})
		{
			for (int i = 0; i < 8; i++)
			{
				float x = (float)i * (float)Math.PI / 4f;
				list.Add(new DartsBoardLocal
				{
					Xmm = MathF.Cos(x) * item,
					Ymm = MathF.Sin(x) * item
				});
			}
		}
		return list;
	}
}
