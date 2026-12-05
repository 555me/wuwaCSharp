using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisIndexedBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int IndexedGridsLength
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

	public IRequiredVector2? BoardSize
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IRequiredVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITetrisIndexedBoard GetRootAsITetrisIndexedBoard(ByteBuffer _bb)
	{
		return GetRootAsITetrisIndexedBoard(_bb, default);
	}

	public static ITetrisIndexedBoard GetRootAsITetrisIndexedBoard(ByteBuffer _bb, ITetrisIndexedBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisIndexedBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITetrisSingleIndexGrid? IndexedGrids(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ITetrisSingleIndexGrid).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITetrisIndexedBoard> CreateITetrisIndexedBoard(FlatBufferBuilder builder, VectorOffset IndexedGridsOffset = default(VectorOffset), Offset<IRequiredVector2> BoardSizeOffset = default(Offset<IRequiredVector2>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBoardSize(builder, BoardSizeOffset);
		AddIndexedGrids(builder, IndexedGridsOffset);
		return EndITetrisIndexedBoard(builder);
	}

	public static void StartITetrisIndexedBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIndexedGrids(FlatBufferBuilder builder, VectorOffset indexedGridsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, indexedGridsOffset.Value, 0);
	}

	public static VectorOffset CreateIndexedGridsVector(FlatBufferBuilder builder, Offset<ITetrisSingleIndexGrid>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIndexedGridsVectorBlock(FlatBufferBuilder builder, Offset<ITetrisSingleIndexGrid>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITetrisSingleIndexGrid>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIndexedGridsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITetrisSingleIndexGrid>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITetrisSingleIndexGrid>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIndexedGridsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITetrisSingleIndexGrid>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIndexedGridsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBoardSize(FlatBufferBuilder builder, Offset<IRequiredVector2> boardSizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, boardSizeOffset.Value, 0);
	}

	public static Offset<ITetrisIndexedBoard> EndITetrisIndexedBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisIndexedBoard>(builder.EndTable());
	}

	public ITetrisIndexedBoardT UnPack()
	{
		ITetrisIndexedBoardT tetrisIndexedBoardT = new ITetrisIndexedBoardT();
		UnPackTo(tetrisIndexedBoardT);
		return tetrisIndexedBoardT;
	}

	public void UnPackTo(ITetrisIndexedBoardT _o)
	{
		_o.IndexedGrids = new List<ITetrisSingleIndexGridT>();
		for (int i = 0; i < IndexedGridsLength; i++)
		{
			_o.IndexedGrids.Add(IndexedGrids(i).HasValue ? IndexedGrids(i).Value.UnPack() : null);
		}
		_o.BoardSize = (BoardSize.HasValue ? BoardSize.Value.UnPack() : null);
	}

	public static Offset<ITetrisIndexedBoard> Pack(FlatBufferBuilder builder, ITetrisIndexedBoardT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset indexedGridsOffset = default;
		if (_o.IndexedGrids != null)
		{
			Offset<ITetrisSingleIndexGrid>[] array = new Offset<ITetrisSingleIndexGrid>[_o.IndexedGrids.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITetrisSingleIndexGrid.Pack(builder, _o.IndexedGrids[i]);
			}
			indexedGridsOffset = CreateIndexedGridsVector(builder, array);
		}
		Offset<IRequiredVector2> boardSizeOffset = ((_o.BoardSize == null) ? default(Offset<IRequiredVector2>) : IRequiredVector2.Pack(builder, _o.BoardSize));
		return CreateITetrisIndexedBoard(builder, indexedGridsOffset, boardSizeOffset);
	}
}
