using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockBoardConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GridsTypeLength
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

	public int GridsLength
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

	public IVector2? BoardSize
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IRollBlockBoardConfig GetRootAsIRollBlockBoardConfig(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockBoardConfig(_bb, default);
	}

	public static IRollBlockBoardConfig GetRootAsIRollBlockBoardConfig(ByteBuffer _bb, IRollBlockBoardConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockBoardConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TRollBlockGrid GridsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TRollBlockGrid.NONE;
		}
		return (TRollBlockGrid)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TRollBlockGrid> GetGridsTypeBytes()
	{
		return __p.__vector_as_span<TRollBlockGrid>(4, 1);
	}

	public TRollBlockGrid[] GetGridsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TRollBlockGrid[] array = new TRollBlockGrid[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TRollBlockGrid)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Grids<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IRollBlockBoardConfig> CreateIRollBlockBoardConfig(FlatBufferBuilder builder, VectorOffset Grids_typeOffset = default(VectorOffset), VectorOffset GridsOffset = default(VectorOffset), Offset<IVector2> BoardSizeOffset = default(Offset<IVector2>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBoardSize(builder, BoardSizeOffset);
		AddGrids(builder, GridsOffset);
		AddGridsType(builder, Grids_typeOffset);
		return EndIRollBlockBoardConfig(builder);
	}

	public static void StartIRollBlockBoardConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddGridsType(FlatBufferBuilder builder, VectorOffset gridsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, gridsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateGridsTypeVector(FlatBufferBuilder builder, TRollBlockGrid[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsTypeVectorBlock(FlatBufferBuilder builder, TRollBlockGrid[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TRollBlockGrid>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TRollBlockGrid> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TRollBlockGrid>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TRollBlockGrid>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGridsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddGrids(FlatBufferBuilder builder, VectorOffset gridsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, gridsOffset.Value, 0);
	}

	public static VectorOffset CreateGridsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGridsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBoardSize(FlatBufferBuilder builder, Offset<IVector2> boardSizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, boardSizeOffset.Value, 0);
	}

	public static Offset<IRollBlockBoardConfig> EndIRollBlockBoardConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockBoardConfig>(builder.EndTable());
	}

	public IRollBlockBoardConfigT UnPack()
	{
		IRollBlockBoardConfigT rollBlockBoardConfigT = new IRollBlockBoardConfigT();
		UnPackTo(rollBlockBoardConfigT);
		return rollBlockBoardConfigT;
	}

	public void UnPackTo(IRollBlockBoardConfigT _o)
	{
		_o.Grids = new List<TRollBlockGridUnion>();
		for (int i = 0; i < GridsLength; i++)
		{
			TRollBlockGridUnion tRollBlockGridUnion = new TRollBlockGridUnion();
			tRollBlockGridUnion.Type = GridsType(i);
			switch (GridsType(i))
			{
			case TRollBlockGrid.IRollBlockGridBreakTrigger:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridBreakTrigger>(i).HasValue ? this.Grids<IRollBlockGridBreakTrigger>(i).Value.UnPack() : null);
				break;
			case TRollBlockGrid.IRollBlockGridEmpty:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridEmpty>(i).HasValue ? this.Grids<IRollBlockGridEmpty>(i).Value.UnPack() : null);
				break;
			case TRollBlockGrid.IRollBlockGridFallFloor:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridFallFloor>(i).HasValue ? this.Grids<IRollBlockGridFallFloor>(i).Value.UnPack() : null);
				break;
			case TRollBlockGrid.IRollBlockGridFloor:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridFloor>(i).HasValue ? this.Grids<IRollBlockGridFloor>(i).Value.UnPack() : null);
				break;
			case TRollBlockGrid.IRollBlockGridGoal:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridGoal>(i).HasValue ? this.Grids<IRollBlockGridGoal>(i).Value.UnPack() : null);
				break;
			case TRollBlockGrid.IRollBlockGridJumpFloor:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridJumpFloor>(i).HasValue ? this.Grids<IRollBlockGridJumpFloor>(i).Value.UnPack() : null);
				break;
			case TRollBlockGrid.IRollBlockGridLaser:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridLaser>(i).HasValue ? this.Grids<IRollBlockGridLaser>(i).Value.UnPack() : null);
				break;
			case TRollBlockGrid.IRollBlockGridLinkGoal:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridLinkGoal>(i).HasValue ? this.Grids<IRollBlockGridLinkGoal>(i).Value.UnPack() : null);
				break;
			case TRollBlockGrid.IRollBlockGridQuantum:
				tRollBlockGridUnion.Value = (this.Grids<IRollBlockGridQuantum>(i).HasValue ? this.Grids<IRollBlockGridQuantum>(i).Value.UnPack() : null);
				break;
			}
			_o.Grids.Add(tRollBlockGridUnion);
		}
		_o.BoardSize = (BoardSize.HasValue ? BoardSize.Value.UnPack() : null);
	}

	public static Offset<IRollBlockBoardConfig> Pack(FlatBufferBuilder builder, IRollBlockBoardConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset grids_typeOffset = default;
		if (_o.Grids != null)
		{
			TRollBlockGrid[] array = new TRollBlockGrid[_o.Grids.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Grids[i].Type;
			}
			grids_typeOffset = CreateGridsTypeVector(builder, array);
		}
		VectorOffset gridsOffset = default;
		if (_o.Grids != null)
		{
			int[] array2 = new int[_o.Grids.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TRollBlockGridUnion.Pack(builder, _o.Grids[j]);
			}
			gridsOffset = CreateGridsVector(builder, array2);
		}
		Offset<IVector2> boardSizeOffset = ((_o.BoardSize == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.BoardSize));
		return CreateIRollBlockBoardConfig(builder, grids_typeOffset, gridsOffset, boardSizeOffset);
	}
}
