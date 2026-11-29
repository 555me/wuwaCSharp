using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelBuildingGridConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelId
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

	public int CellSize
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

	public int GridsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int _MaxGridId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelBuildingGridConfig GetRootAsILevelBuildingGridConfig(ByteBuffer _bb)
	{
		return GetRootAsILevelBuildingGridConfig(_bb, default);
	}

	public static ILevelBuildingGridConfig GetRootAsILevelBuildingGridConfig(ByteBuffer _bb, ILevelBuildingGridConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelBuildingGridConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILevelBuildingGrid? Grids(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelBuildingGrid).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelBuildingGridConfig> CreateILevelBuildingGridConfig(FlatBufferBuilder builder, int LevelId = 0, int CellSize = 0, VectorOffset GridsOffset = default(VectorOffset), int _maxGridId = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		Add_MaxGridId(builder, _maxGridId);
		AddGrids(builder, GridsOffset);
		AddCellSize(builder, CellSize);
		AddLevelId(builder, LevelId);
		return EndILevelBuildingGridConfig(builder);
	}

	public static void StartILevelBuildingGridConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(0, levelId, 0);
	}

	public static void AddCellSize(FlatBufferBuilder builder, int cellSize)
	{
		builder.AddInt(1, cellSize, 0);
	}

	public static void AddGrids(FlatBufferBuilder builder, VectorOffset gridsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, gridsOffset.Value, 0);
	}

	public static VectorOffset CreateGridsVector(FlatBufferBuilder builder, Offset<ILevelBuildingGrid>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, Offset<ILevelBuildingGrid>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelBuildingGrid>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelBuildingGrid>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelBuildingGrid>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelBuildingGrid>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGridsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_MaxGridId(FlatBufferBuilder builder, int _MaxGridId)
	{
		builder.AddInt(3, _MaxGridId, 0);
	}

	public static Offset<ILevelBuildingGridConfig> EndILevelBuildingGridConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelBuildingGridConfig>(builder.EndTable());
	}

	public ILevelBuildingGridConfigT UnPack()
	{
		ILevelBuildingGridConfigT levelBuildingGridConfigT = new ILevelBuildingGridConfigT();
		UnPackTo(levelBuildingGridConfigT);
		return levelBuildingGridConfigT;
	}

	public void UnPackTo(ILevelBuildingGridConfigT _o)
	{
		_o.LevelId = LevelId;
		_o.CellSize = CellSize;
		_o.Grids = new List<ILevelBuildingGridT>();
		for (int i = 0; i < GridsLength; i++)
		{
			_o.Grids.Add(Grids(i).HasValue ? Grids(i).Value.UnPack() : null);
		}
		_o._MaxGridId = _MaxGridId;
	}

	public static Offset<ILevelBuildingGridConfig> Pack(FlatBufferBuilder builder, ILevelBuildingGridConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset gridsOffset = default;
		if (_o.Grids != null)
		{
			Offset<ILevelBuildingGrid>[] array = new Offset<ILevelBuildingGrid>[_o.Grids.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILevelBuildingGrid.Pack(builder, _o.Grids[i]);
			}
			gridsOffset = CreateGridsVector(builder, array);
		}
		return CreateILevelBuildingGridConfig(builder, _o.LevelId, _o.CellSize, gridsOffset, _o._MaxGridId);
	}
}
