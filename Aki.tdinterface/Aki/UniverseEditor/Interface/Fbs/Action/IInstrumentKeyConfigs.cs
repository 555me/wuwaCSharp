using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInstrumentKeyConfigs : IFlatbufferObject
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

	public IInstrumentBoardSize? BoardSize
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IInstrumentBoardSize).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInstrumentKeyConfigs GetRootAsIInstrumentKeyConfigs(ByteBuffer _bb)
	{
		return GetRootAsIInstrumentKeyConfigs(_bb, default);
	}

	public static IInstrumentKeyConfigs GetRootAsIInstrumentKeyConfigs(ByteBuffer _bb, IInstrumentKeyConfigs obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInstrumentKeyConfigs __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IInstrumentKeyAttribute? Grids(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IInstrumentKeyAttribute).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IInstrumentKeyConfigs> CreateIInstrumentKeyConfigs(FlatBufferBuilder builder, VectorOffset GridsOffset = default(VectorOffset), Offset<IInstrumentBoardSize> BoardSizeOffset = default(Offset<IInstrumentBoardSize>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBoardSize(builder, BoardSizeOffset);
		AddGrids(builder, GridsOffset);
		return EndIInstrumentKeyConfigs(builder);
	}

	public static void StartIInstrumentKeyConfigs(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddGrids(FlatBufferBuilder builder, VectorOffset gridsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, gridsOffset.Value, 0);
	}

	public static VectorOffset CreateGridsVector(FlatBufferBuilder builder, Offset<IInstrumentKeyAttribute>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, Offset<IInstrumentKeyAttribute>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInstrumentKeyAttribute>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInstrumentKeyAttribute>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInstrumentKeyAttribute>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGridsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInstrumentKeyAttribute>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGridsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBoardSize(FlatBufferBuilder builder, Offset<IInstrumentBoardSize> boardSizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, boardSizeOffset.Value, 0);
	}

	public static Offset<IInstrumentKeyConfigs> EndIInstrumentKeyConfigs(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInstrumentKeyConfigs>(builder.EndTable());
	}

	public IInstrumentKeyConfigsT UnPack()
	{
		IInstrumentKeyConfigsT instrumentKeyConfigsT = new IInstrumentKeyConfigsT();
		UnPackTo(instrumentKeyConfigsT);
		return instrumentKeyConfigsT;
	}

	public void UnPackTo(IInstrumentKeyConfigsT _o)
	{
		_o.Grids = new List<IInstrumentKeyAttributeT>();
		for (int i = 0; i < GridsLength; i++)
		{
			_o.Grids.Add(Grids(i).HasValue ? Grids(i).Value.UnPack() : null);
		}
		_o.BoardSize = (BoardSize.HasValue ? BoardSize.Value.UnPack() : null);
	}

	public static Offset<IInstrumentKeyConfigs> Pack(FlatBufferBuilder builder, IInstrumentKeyConfigsT _o)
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
			Offset<IInstrumentKeyAttribute>[] array = new Offset<IInstrumentKeyAttribute>[_o.Grids.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IInstrumentKeyAttribute.Pack(builder, _o.Grids[i]);
			}
			gridsOffset = CreateGridsVector(builder, array);
		}
		Offset<IInstrumentBoardSize> boardSizeOffset = ((_o.BoardSize == null) ? default(Offset<IInstrumentBoardSize>) : IInstrumentBoardSize.Pack(builder, _o.BoardSize));
		return CreateIInstrumentKeyConfigs(builder, gridsOffset, boardSizeOffset);
	}
}
