using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct TCsvReignsData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int BasePropertyLength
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

	public int EndingListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TCsvReignsData GetRootAsTCsvReignsData(ByteBuffer _bb)
	{
		return GetRootAsTCsvReignsData(_bb, default);
	}

	public static TCsvReignsData GetRootAsTCsvReignsData(ByteBuffer _bb, TCsvReignsData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvReignsData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IReignsPropertyConfig? BaseProperty(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IReignsPropertyConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IReignsEnding? EndingList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IReignsEnding).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<TCsvReignsData> CreateTCsvReignsData(FlatBufferBuilder builder, int Id = 0, VectorOffset BasePropertyOffset = default(VectorOffset), VectorOffset EndingListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEndingList(builder, EndingListOffset);
		AddBaseProperty(builder, BasePropertyOffset);
		AddId(builder, Id);
		return EndTCsvReignsData(builder);
	}

	public static void StartTCsvReignsData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddBaseProperty(FlatBufferBuilder builder, VectorOffset basePropertyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, basePropertyOffset.Value, 0);
	}

	public static VectorOffset CreateBasePropertyVector(FlatBufferBuilder builder, Offset<IReignsPropertyConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBasePropertyVectorBlock(FlatBufferBuilder builder, Offset<IReignsPropertyConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IReignsPropertyConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBasePropertyVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IReignsPropertyConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IReignsPropertyConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBasePropertyVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IReignsPropertyConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBasePropertyVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEndingList(FlatBufferBuilder builder, VectorOffset endingListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, endingListOffset.Value, 0);
	}

	public static VectorOffset CreateEndingListVector(FlatBufferBuilder builder, Offset<IReignsEnding>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEndingListVectorBlock(FlatBufferBuilder builder, Offset<IReignsEnding>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IReignsEnding>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEndingListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IReignsEnding>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IReignsEnding>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEndingListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IReignsEnding>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEndingListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<TCsvReignsData> EndTCsvReignsData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvReignsData>(builder.EndTable());
	}

	public TCsvReignsDataT UnPack()
	{
		TCsvReignsDataT tCsvReignsDataT = new TCsvReignsDataT();
		UnPackTo(tCsvReignsDataT);
		return tCsvReignsDataT;
	}

	public void UnPackTo(TCsvReignsDataT _o)
	{
		_o.Id = Id;
		_o.BaseProperty = new List<IReignsPropertyConfigT>();
		for (int i = 0; i < BasePropertyLength; i++)
		{
			_o.BaseProperty.Add(BaseProperty(i).HasValue ? BaseProperty(i).Value.UnPack() : null);
		}
		_o.EndingList = new List<IReignsEndingT>();
		for (int j = 0; j < EndingListLength; j++)
		{
			_o.EndingList.Add(EndingList(j).HasValue ? EndingList(j).Value.UnPack() : null);
		}
	}

	public static Offset<TCsvReignsData> Pack(FlatBufferBuilder builder, TCsvReignsDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset basePropertyOffset = default;
		if (_o.BaseProperty != null)
		{
			Offset<IReignsPropertyConfig>[] array = new Offset<IReignsPropertyConfig>[_o.BaseProperty.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IReignsPropertyConfig.Pack(builder, _o.BaseProperty[i]);
			}
			basePropertyOffset = CreateBasePropertyVector(builder, array);
		}
		VectorOffset endingListOffset = default;
		if (_o.EndingList != null)
		{
			Offset<IReignsEnding>[] array2 = new Offset<IReignsEnding>[_o.EndingList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IReignsEnding.Pack(builder, _o.EndingList[j]);
			}
			endingListOffset = CreateEndingListVector(builder, array2);
		}
		return CreateTCsvReignsData(builder, _o.Id, basePropertyOffset, endingListOffset);
	}
}
