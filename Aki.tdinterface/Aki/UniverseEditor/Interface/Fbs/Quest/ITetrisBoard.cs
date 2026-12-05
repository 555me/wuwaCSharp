using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisBoard : IFlatbufferObject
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

	public static ITetrisBoard GetRootAsITetrisBoard(ByteBuffer _bb)
	{
		return GetRootAsITetrisBoard(_bb, default);
	}

	public static ITetrisBoard GetRootAsITetrisBoard(ByteBuffer _bb, ITetrisBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITetrisSingleGrid? Grids(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ITetrisSingleGrid).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITetrisBoard> CreateITetrisBoard(FlatBufferBuilder builder, VectorOffset GridsOffset = default(VectorOffset), Offset<IRequiredVector2> BoardSizeOffset = default(Offset<IRequiredVector2>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBoardSize(builder, BoardSizeOffset);
		AddGrids(builder, GridsOffset);
		return EndITetrisBoard(builder);
	}

	public static void StartITetrisBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGrids(FlatBufferBuilder builder, VectorOffset gridsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, gridsOffset.Value, 0);
	}

	public static VectorOffset CreateGridsVector(FlatBufferBuilder builder, Offset<ITetrisSingleGrid>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, Offset<ITetrisSingleGrid>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITetrisSingleGrid>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITetrisSingleGrid>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITetrisSingleGrid>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITetrisSingleGrid>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGridsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBoardSize(FlatBufferBuilder builder, Offset<IRequiredVector2> boardSizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, boardSizeOffset.Value, 0);
	}

	public static Offset<ITetrisBoard> EndITetrisBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITetrisBoard>(builder.EndTable());
	}

	public ITetrisBoardT UnPack()
	{
		ITetrisBoardT tetrisBoardT = new ITetrisBoardT();
		UnPackTo(tetrisBoardT);
		return tetrisBoardT;
	}

	public void UnPackTo(ITetrisBoardT _o)
	{
		_o.Grids = new List<ITetrisSingleGridT>();
		for (int i = 0; i < GridsLength; i++)
		{
			_o.Grids.Add(Grids(i).HasValue ? Grids(i).Value.UnPack() : null);
		}
		_o.BoardSize = (BoardSize.HasValue ? BoardSize.Value.UnPack() : null);
	}

	public static Offset<ITetrisBoard> Pack(FlatBufferBuilder builder, ITetrisBoardT _o)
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
		VectorOffset gridsOffset = default;
		if (_o.Grids != null)
		{
			Offset<ITetrisSingleGrid>[] array = new Offset<ITetrisSingleGrid>[_o.Grids.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITetrisSingleGrid.Pack(builder, _o.Grids[i]);
			}
			gridsOffset = CreateGridsVector(builder, array);
		}
		Offset<IRequiredVector2> boardSizeOffset = ((_o.BoardSize == null) ? default(Offset<IRequiredVector2>) : IRequiredVector2.Pack(builder, _o.BoardSize));
		return CreateITetrisBoard(builder, gridsOffset, boardSizeOffset);
	}
}
