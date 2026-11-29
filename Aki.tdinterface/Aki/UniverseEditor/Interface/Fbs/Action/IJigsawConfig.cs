using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IJigsawConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Row
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Column
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Size
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EJigsawShape Shape
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EJigsawShape.Circle;
			}
			return (EJigsawShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PiecesLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IJigsawConfig GetRootAsIJigsawConfig(ByteBuffer _bb)
	{
		return GetRootAsIJigsawConfig(_bb, default);
	}

	public static IJigsawConfig GetRootAsIJigsawConfig(ByteBuffer _bb, IJigsawConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IJigsawPiece? Pieces(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IJigsawPiece).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IJigsawConfig> CreateIJigsawConfig(FlatBufferBuilder builder, int Row = 0, int Column = 0, int Size = 0, EJigsawShape Shape = EJigsawShape.Circle, VectorOffset PiecesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPieces(builder, PiecesOffset);
		AddSize(builder, Size);
		AddColumn(builder, Column);
		AddRow(builder, Row);
		AddNullMask(builder, NullMask);
		AddShape(builder, Shape);
		return EndIJigsawConfig(builder);
	}

	public static void StartIJigsawConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddRow(FlatBufferBuilder builder, int row)
	{
		builder.AddInt(0, row, 0);
	}

	public static void AddColumn(FlatBufferBuilder builder, int column)
	{
		builder.AddInt(1, column, 0);
	}

	public static void AddSize(FlatBufferBuilder builder, int size)
	{
		builder.AddInt(2, size, 0);
	}

	public static void AddShape(FlatBufferBuilder builder, EJigsawShape shape)
	{
		builder.AddByte(3, (byte)shape, (byte)0);
	}

	public static void AddPieces(FlatBufferBuilder builder, VectorOffset piecesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, piecesOffset.Value, 0);
	}

	public static VectorOffset CreatePiecesVector(FlatBufferBuilder builder, Offset<IJigsawPiece>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePiecesVectorBlock(FlatBufferBuilder builder, Offset<IJigsawPiece>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IJigsawPiece>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePiecesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IJigsawPiece>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IJigsawPiece>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePiecesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IJigsawPiece>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPiecesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IJigsawConfig> EndIJigsawConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IJigsawConfig>(builder.EndTable());
	}

	public IJigsawConfigT UnPack()
	{
		IJigsawConfigT jigsawConfigT = new IJigsawConfigT();
		UnPackTo(jigsawConfigT);
		return jigsawConfigT;
	}

	public void UnPackTo(IJigsawConfigT _o)
	{
		_o.Row = Row;
		_o.Column = Column;
		_o.Size = Size;
		_o.Shape = Shape;
		_o.Pieces = new List<IJigsawPieceT>();
		for (int i = 0; i < PiecesLength; i++)
		{
			_o.Pieces.Add(Pieces(i).HasValue ? Pieces(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IJigsawConfig> Pack(FlatBufferBuilder builder, IJigsawConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset piecesOffset = default;
		if (_o.Pieces != null)
		{
			Offset<IJigsawPiece>[] array = new Offset<IJigsawPiece>[_o.Pieces.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IJigsawPiece.Pack(builder, _o.Pieces[i]);
			}
			piecesOffset = CreatePiecesVector(builder, array);
		}
		return CreateIJigsawConfig(builder, _o.Row, _o.Column, _o.Size, _o.Shape, piecesOffset, _o.NullMask);
	}
}
