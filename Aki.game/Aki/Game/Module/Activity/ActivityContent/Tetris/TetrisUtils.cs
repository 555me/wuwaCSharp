using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class TetrisUtils : Singleton
{
	private static TetrisUtils? _instance;

	public static TetrisUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TetrisUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public BlockInstance CreateInstance(ShapeConfig config)
	{
		List<(int, int)> list = new List<(int, int)>();
		int length = config.Matrix.GetLength(0);
		if (length > 0)
		{
			int length2 = config.Matrix.GetLength(1);
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < length2; j++)
				{
					if (config.Matrix[i, j] == 1)
					{
						list.Add((i, j));
					}
				}
			}
		}
		return new BlockInstance
		{
			Config = config,
			Offsets = list.ToArray(),
			ColorId = 0,
			GemType = EGemType.None,
			GemFill = EGemFillType.None,
			GemOffSet = 0,
			Rotation = ETetrisRotation.Origin
		};
	}

	public static (int Row, int Column)? GetDropTargetOffset(BlockInstance block, FVector2D boundRectCentrePosition, float gridWidth, float gridHeight)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		int boundRectWidth = block.BoundRectWidth;
		int boundRectHeight = block.BoundRectHeight;
		FVector2D pos;
		switch (block.Rotation)
		{
		case ETetrisRotation.Origin:
		case ETetrisRotation.Clockwise180:
			pos = new FVector2D(boundRectCentrePosition.X - (float)(boundRectWidth - 1) * gridWidth / 2f, boundRectCentrePosition.Y + (float)(boundRectHeight - 1) * gridHeight / 2f);
			break;
		case ETetrisRotation.Clockwise90:
		case ETetrisRotation.Clockwise270:
			pos = new FVector2D(boundRectCentrePosition.X - (float)(boundRectHeight - 1) * gridWidth / 2f, boundRectCentrePosition.Y + (float)(boundRectWidth - 1) * gridHeight / 2f);
			break;
		default:
			throw new ArgumentOutOfRangeException("block", block, null);
		}
		return CalcBoardRawColumnByPosition(pos, gridWidth, gridHeight);
	}

	public static (int Row, int Column) GetRotatedOffset((int Row, int Column) blockOffsets, int boundRectWidth, int boundRectHeight, ETetrisRotation rotation)
	{
		return rotation switch
		{
			ETetrisRotation.Origin => blockOffsets, 
			ETetrisRotation.Clockwise90 => (Row: blockOffsets.Column, Column: boundRectHeight - 1 - blockOffsets.Row), 
			ETetrisRotation.Clockwise180 => (Row: boundRectHeight - 1 - blockOffsets.Row, Column: boundRectWidth - 1 - blockOffsets.Column), 
			ETetrisRotation.Clockwise270 => (Row: boundRectWidth - 1 - blockOffsets.Column, Column: blockOffsets.Row), 
			_ => throw new ArgumentOutOfRangeException("rotation", rotation, null), 
		};
	}

	public static FVector2D GetRotatedAnchorOffset((int Row, int Column) blockOffsets, int boundRectWidth, int boundRectHeight, float gridWidth, float gridHeight, ETetrisRotation rotation)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		(float, float) tuple;
		switch (rotation)
		{
		case ETetrisRotation.Origin:
		case ETetrisRotation.Clockwise180:
			tuple = (0f - (float)(boundRectWidth - 1) * gridWidth / 2f, (float)(boundRectHeight - 1) * gridHeight / 2f);
			break;
		case ETetrisRotation.Clockwise90:
		case ETetrisRotation.Clockwise270:
			tuple = (0f - (float)(boundRectHeight - 1) * gridWidth / 2f, (float)(boundRectWidth - 1) * gridHeight / 2f);
			break;
		default:
			throw new ArgumentOutOfRangeException("rotation", rotation, null);
		}
		(float, float) tuple2 = tuple;
		float item = tuple2.Item1;
		float item2 = tuple2.Item2;
		(int, int) rotatedOffset = GetRotatedOffset(blockOffsets, boundRectWidth, boundRectHeight, rotation);
		return new FVector2D(item + (float)rotatedOffset.Item2 * gridWidth, item2 - (float)rotatedOffset.Item1 * gridHeight);
	}

	public static float GetRotateHotkeyAnchorOffsetX(int boundRectWidth, int boundRectHeight, float gridWidth, ETetrisRotation rotation)
	{
		switch (rotation)
		{
		case ETetrisRotation.Origin:
		case ETetrisRotation.Clockwise180:
			return (float)boundRectWidth / 2f * gridWidth;
		case ETetrisRotation.Clockwise90:
		case ETetrisRotation.Clockwise270:
			return (float)boundRectHeight / 2f * gridWidth;
		default:
			throw new ArgumentOutOfRangeException("rotation", rotation, null);
		}
	}

	public static FVector2D GetRotateCentreOffset(int boundRectWidth, int boundRectHeight, float gridWidth, float gridHeight, ETetrisRotation rotation)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsInTouch())
		{
			FVector2D result;
			switch (rotation)
			{
			case ETetrisRotation.Origin:
			case ETetrisRotation.Clockwise180:
				result = new FVector2D(0f - ((float)(boundRectWidth - 1) * gridWidth / 2f + gridWidth), (float)(boundRectHeight - 1) * gridHeight / 2f);
				break;
			case ETetrisRotation.Clockwise90:
			case ETetrisRotation.Clockwise270:
				result = new FVector2D(0f - ((float)(boundRectHeight - 1) * gridWidth / 2f + gridWidth), (float)(boundRectWidth - 1) * gridHeight / 2f);
				break;
			default:
				throw new ArgumentOutOfRangeException("rotation", rotation, null);
			}
			return result;
		}
		return FVector2D.ZeroVector;
	}

	public static FVector2D GetRotateCentreVector(FVector2D dragPosition, int boundRectWidth, int boundRectHeight, float gridWidth, float gridHeight, ETetrisRotation rotation)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		FVector2D rotateCentreOffset = GetRotateCentreOffset(boundRectWidth, boundRectHeight, gridWidth, gridHeight, rotation);
		return (ref dragPosition) + (ref rotateCentreOffset);
	}

	public static (int Row, int Column)? CalcBoardRawColumnByPosition(FVector2D pos, float gridWidth, float gridHeight)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)MathF.Floor(4f + pos.X / gridWidth);
		int num2 = (int)MathF.Floor(4f - pos.Y / gridHeight);
		if (num < 0 || num >= 8 || num2 < 0 || num2 >= 8)
		{
			return null;
		}
		return (num2, num);
	}

	public static EGameMode CheckLevelMode(Tetris levelConfig)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (levelConfig.Mode == 3)
		{
			return EGameMode.Infinite;
		}
		for (int i = 0; i < levelConfig.TargetResultsLength; i++)
		{
			IntIntMap value = levelConfig.TargetResults(i).Value;
			for (int j = 0; j < value.MapIntIntLength; j++)
			{
				DicIntInt value2 = value.MapIntInt(j).Value;
				if (value2.Key == 0 && value2.Value > 0)
				{
					return EGameMode.Score;
				}
			}
		}
		return EGameMode.GemCollection;
	}

	public static bool IsEggLevel(Tetris levelConfig)
	{
		return levelConfig.Mode == 2;
	}

	public static bool IsActivityEggLevel(Tetris levelConfig)
	{
		if (levelConfig.ActivityId != 0)
		{
			int mode = levelConfig.Mode;
			if ((uint)(mode - 2) <= 1u)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsHardLevel(Tetris levelConfig)
	{
		return levelConfig.Mode == 1;
	}

	public static bool IsActivityLevel(Tetris levelConfig)
	{
		return levelConfig.ActivityId != 0;
	}

	public static int GenPosKey(int row, int column)
	{
		return row * 8 + column;
	}

	public static (int Row, int Column) ParsePosKey(int key)
	{
		return (Row: key / 8, Column: key % 8);
	}

	public static FVector2D RotatePosition(FVector2D position, float t)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!(t < 0f) && !(t > 1f))
		{
			if (t == 1f)
			{
				return new FVector2D(position.Y, 0f - position.X);
			}
			var (num, num2) = FMath.SinCos((float)Math.PI / 2f * t);
			return new FVector2D(position.X * num2 + position.Y * num, (0f - position.X) * num + position.Y * num2);
		}
		throw new ArgumentOutOfRangeException("t", t, "t必须在[0, 1]之间。");
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TetrisUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TetrisUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
