using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITuningStandGridBoard : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITuningStandGridBoard GetRootAsITuningStandGridBoard(ByteBuffer _bb)
	{
		return GetRootAsITuningStandGridBoard(_bb, default);
	}

	public static ITuningStandGridBoard GetRootAsITuningStandGridBoard(ByteBuffer _bb, ITuningStandGridBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITuningStandGridBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ETuningStandGridType Grids(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return ETuningStandGridType.Empty;
		}
		return (ETuningStandGridType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ETuningStandGridType> GetGridsBytes()
	{
		return __p.__vector_as_span<ETuningStandGridType>(4, 1);
	}

	public ETuningStandGridType[] GetGridsArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ETuningStandGridType[] array = new ETuningStandGridType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ETuningStandGridType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ITuningStandGridBoard> CreateITuningStandGridBoard(FlatBufferBuilder builder, VectorOffset GridsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddGrids(builder, GridsOffset);
		return EndITuningStandGridBoard(builder);
	}

	public static void StartITuningStandGridBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddGrids(FlatBufferBuilder builder, VectorOffset gridsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, gridsOffset.Value, 0);
	}

	public static VectorOffset CreateGridsVector(FlatBufferBuilder builder, ETuningStandGridType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, ETuningStandGridType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ETuningStandGridType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, ArraySegment<ETuningStandGridType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ETuningStandGridType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ETuningStandGridType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGridsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static Offset<ITuningStandGridBoard> EndITuningStandGridBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITuningStandGridBoard>(builder.EndTable());
	}

	public ITuningStandGridBoardT UnPack()
	{
		ITuningStandGridBoardT tuningStandGridBoardT = new ITuningStandGridBoardT();
		UnPackTo(tuningStandGridBoardT);
		return tuningStandGridBoardT;
	}

	public void UnPackTo(ITuningStandGridBoardT _o)
	{
		_o.Grids = new List<ETuningStandGridType>();
		for (int i = 0; i < GridsLength; i++)
		{
			_o.Grids.Add(Grids(i));
		}
	}

	public static Offset<ITuningStandGridBoard> Pack(FlatBufferBuilder builder, ITuningStandGridBoardT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset gridsOffset = default;
		if (_o.Grids != null)
		{
			ETuningStandGridType[] data = _o.Grids.ToArray();
			gridsOffset = CreateGridsVector(builder, data);
		}
		return CreateITuningStandGridBoard(builder, gridsOffset);
	}
}
