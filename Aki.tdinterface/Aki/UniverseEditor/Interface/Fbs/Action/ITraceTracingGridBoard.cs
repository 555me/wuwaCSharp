using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITraceTracingGridBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GridsLength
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

	public IVector2? BoardSize
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITraceTracingGridBoard GetRootAsITraceTracingGridBoard(ByteBuffer _bb)
	{
		return GetRootAsITraceTracingGridBoard(_bb, default);
	}

	public static ITraceTracingGridBoard GetRootAsITraceTracingGridBoard(ByteBuffer _bb, ITraceTracingGridBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITraceTracingGridBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ETraceTracingGridType Grids(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return ETraceTracingGridType.Block;
		}
		return (ETraceTracingGridType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ETraceTracingGridType> GetGridsBytes()
	{
		return __p.__vector_as_span<ETraceTracingGridType>(4, 1);
	}

	public ETraceTracingGridType[] GetGridsArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ETraceTracingGridType[] array = new ETraceTracingGridType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ETraceTracingGridType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ITraceTracingGridBoard> CreateITraceTracingGridBoard(FlatBufferBuilder builder, VectorOffset GridsOffset = default(VectorOffset), Offset<IVector2> BoardSizeOffset = default(Offset<IVector2>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBoardSize(builder, BoardSizeOffset);
		AddGrids(builder, GridsOffset);
		return EndITraceTracingGridBoard(builder);
	}

	public static void StartITraceTracingGridBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGrids(FlatBufferBuilder builder, VectorOffset gridsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, gridsOffset.Value, 0);
	}

	public static VectorOffset CreateGridsVector(FlatBufferBuilder builder, ETraceTracingGridType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, ETraceTracingGridType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ETraceTracingGridType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, ArraySegment<ETraceTracingGridType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ETraceTracingGridType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ETraceTracingGridType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGridsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddBoardSize(FlatBufferBuilder builder, Offset<IVector2> boardSizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, boardSizeOffset.Value, 0);
	}

	public static Offset<ITraceTracingGridBoard> EndITraceTracingGridBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITraceTracingGridBoard>(builder.EndTable());
	}

	public ITraceTracingGridBoardT UnPack()
	{
		ITraceTracingGridBoardT traceTracingGridBoardT = new ITraceTracingGridBoardT();
		UnPackTo(traceTracingGridBoardT);
		return traceTracingGridBoardT;
	}

	public void UnPackTo(ITraceTracingGridBoardT _o)
	{
		_o.Grids = new List<ETraceTracingGridType>();
		for (int i = 0; i < GridsLength; i++)
		{
			_o.Grids.Add(Grids(i));
		}
		_o.BoardSize = (BoardSize.HasValue ? BoardSize.Value.UnPack() : null);
	}

	public static Offset<ITraceTracingGridBoard> Pack(FlatBufferBuilder builder, ITraceTracingGridBoardT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset gridsOffset = default;
		if (_o.Grids != null)
		{
			ETraceTracingGridType[] data = _o.Grids.ToArray();
			gridsOffset = CreateGridsVector(builder, data);
		}
		Offset<IVector2> boardSizeOffset = ((_o.BoardSize == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.BoardSize));
		return CreateITraceTracingGridBoard(builder, gridsOffset, boardSizeOffset);
	}
}
