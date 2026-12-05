using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILifePointColorBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConfigLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ColorsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public EPieceColorType TargetColor
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EPieceColorType.White;
			}
			return (EPieceColorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILifePointColorBoard GetRootAsILifePointColorBoard(ByteBuffer _bb)
	{
		return GetRootAsILifePointColorBoard(_bb, default);
	}

	public static ILifePointColorBoard GetRootAsILifePointColorBoard(ByteBuffer _bb, ILifePointColorBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILifePointColorBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IColorPiece? Config(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IColorPiece).__assign(__p.__vector(num) + j, __p.bb);
	}

	public EPieceColorType Colors(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return EPieceColorType.White;
		}
		return (EPieceColorType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EPieceColorType> GetColorsBytes()
	{
		return __p.__vector_as_span<EPieceColorType>(6, 1);
	}

	public EPieceColorType[] GetColorsArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EPieceColorType[] array = new EPieceColorType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EPieceColorType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ILifePointColorBoard> CreateILifePointColorBoard(FlatBufferBuilder builder, VectorOffset ConfigOffset = default(VectorOffset), VectorOffset ColorsOffset = default(VectorOffset), EPieceColorType TargetColor = EPieceColorType.White)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddColors(builder, ColorsOffset);
		AddConfig(builder, ConfigOffset);
		AddTargetColor(builder, TargetColor);
		return EndILifePointColorBoard(builder);
	}

	public static void StartILifePointColorBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddConfig(FlatBufferBuilder builder, VectorOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, configOffset.Value, 0);
	}

	public static void StartConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddColors(FlatBufferBuilder builder, VectorOffset colorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, colorsOffset.Value, 0);
	}

	public static VectorOffset CreateColorsVector(FlatBufferBuilder builder, EPieceColorType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateColorsVectorBlock(FlatBufferBuilder builder, EPieceColorType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EPieceColorType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateColorsVectorBlock(FlatBufferBuilder builder, ArraySegment<EPieceColorType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EPieceColorType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateColorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EPieceColorType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartColorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddTargetColor(FlatBufferBuilder builder, EPieceColorType targetColor)
	{
		builder.AddByte(2, (byte)targetColor, (byte)0);
	}

	public static Offset<ILifePointColorBoard> EndILifePointColorBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILifePointColorBoard>(builder.EndTable());
	}

	public ILifePointColorBoardT UnPack()
	{
		ILifePointColorBoardT lifePointColorBoardT = new ILifePointColorBoardT();
		UnPackTo(lifePointColorBoardT);
		return lifePointColorBoardT;
	}

	public void UnPackTo(ILifePointColorBoardT _o)
	{
		_o.Config = new List<IColorPieceT>();
		for (int i = 0; i < ConfigLength; i++)
		{
			_o.Config.Add(Config(i).HasValue ? Config(i).Value.UnPack() : null);
		}
		_o.Colors = new List<EPieceColorType>();
		for (int j = 0; j < ColorsLength; j++)
		{
			_o.Colors.Add(Colors(j));
		}
		_o.TargetColor = TargetColor;
	}

	public static Offset<ILifePointColorBoard> Pack(FlatBufferBuilder builder, ILifePointColorBoardT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset configOffset = default;
		if (_o.Config != null)
		{
			StartConfigVector(builder, _o.Config.Count);
			for (int num = _o.Config.Count - 1; num >= 0; num--)
			{
				IColorPiece.Pack(builder, _o.Config[num]);
			}
			configOffset = builder.EndVector();
		}
		VectorOffset colorsOffset = default;
		if (_o.Colors != null)
		{
			EPieceColorType[] data = _o.Colors.ToArray();
			colorsOffset = CreateColorsVector(builder, data);
		}
		return CreateILifePointColorBoard(builder, configOffset, colorsOffset, _o.TargetColor);
	}
}
