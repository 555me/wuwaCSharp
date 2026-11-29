using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbEvolution : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbPlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return (EBvbPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HandCardIndex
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

	public int BoardPosIndex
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

	public int BoardPosIndexListLength
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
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

	public static IBvbEvolution GetRootAsIBvbEvolution(ByteBuffer _bb)
	{
		return GetRootAsIBvbEvolution(_bb, default);
	}

	public static IBvbEvolution GetRootAsIBvbEvolution(ByteBuffer _bb, IBvbEvolution obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbEvolution __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int BoardPosIndexList(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBoardPosIndexListBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetBoardPosIndexListArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IBvbEvolution> CreateIBvbEvolution(FlatBufferBuilder builder, EBvbPlayerOperationType Type = EBvbPlayerOperationType.BvbDeploy, int HandCardIndex = 0, int BoardPosIndex = 0, VectorOffset BoardPosIndexListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBoardPosIndexList(builder, BoardPosIndexListOffset);
		AddBoardPosIndex(builder, BoardPosIndex);
		AddHandCardIndex(builder, HandCardIndex);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIBvbEvolution(builder);
	}

	public static void StartIBvbEvolution(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHandCardIndex(FlatBufferBuilder builder, int handCardIndex)
	{
		builder.AddInt(1, handCardIndex, 0);
	}

	public static void AddBoardPosIndex(FlatBufferBuilder builder, int boardPosIndex)
	{
		builder.AddInt(2, boardPosIndex, 0);
	}

	public static void AddBoardPosIndexList(FlatBufferBuilder builder, VectorOffset boardPosIndexListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, boardPosIndexListOffset.Value, 0);
	}

	public static VectorOffset CreateBoardPosIndexListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBoardPosIndexListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBoardPosIndexListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBoardPosIndexListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBoardPosIndexListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IBvbEvolution> EndIBvbEvolution(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbEvolution>(builder.EndTable());
	}

	public IBvbEvolutionT UnPack()
	{
		IBvbEvolutionT bvbEvolutionT = new IBvbEvolutionT();
		UnPackTo(bvbEvolutionT);
		return bvbEvolutionT;
	}

	public void UnPackTo(IBvbEvolutionT _o)
	{
		_o.Type = Type;
		_o.HandCardIndex = HandCardIndex;
		_o.BoardPosIndex = BoardPosIndex;
		_o.BoardPosIndexList = new List<int>();
		for (int i = 0; i < BoardPosIndexListLength; i++)
		{
			_o.BoardPosIndexList.Add(BoardPosIndexList(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IBvbEvolution> Pack(FlatBufferBuilder builder, IBvbEvolutionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset boardPosIndexListOffset = default;
		if (_o.BoardPosIndexList != null)
		{
			int[] data = _o.BoardPosIndexList.ToArray();
			boardPosIndexListOffset = CreateBoardPosIndexListVector(builder, data);
		}
		return CreateIBvbEvolution(builder, _o.Type, _o.HandCardIndex, _o.BoardPosIndex, boardPosIndexListOffset, _o.NullMask);
	}
}
