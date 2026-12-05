using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct Record_Int_Ints : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Key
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

	public int ValuesLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Record_Int_Ints GetRootAsRecord_Int_Ints(ByteBuffer _bb)
	{
		return GetRootAsRecord_Int_Ints(_bb, default);
	}

	public static Record_Int_Ints GetRootAsRecord_Int_Ints(ByteBuffer _bb, Record_Int_Ints obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_Int_Ints __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Values(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetValuesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetValuesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<Record_Int_Ints> CreateRecord_Int_Ints(FlatBufferBuilder builder, int Key = 0, VectorOffset ValuesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValues(builder, ValuesOffset);
		AddKey(builder, Key);
		return EndRecord_Int_Ints(builder);
	}

	public static void StartRecord_Int_Ints(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, int key)
	{
		builder.AddInt(0, key, 0);
	}

	public static void AddValues(FlatBufferBuilder builder, VectorOffset valuesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valuesOffset.Value, 0);
	}

	public static VectorOffset CreateValuesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartValuesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<Record_Int_Ints> EndRecord_Int_Ints(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_Int_Ints>(builder.EndTable());
	}

	public Record_Int_IntsT UnPack()
	{
		Record_Int_IntsT record_Int_IntsT = new Record_Int_IntsT();
		UnPackTo(record_Int_IntsT);
		return record_Int_IntsT;
	}

	public void UnPackTo(Record_Int_IntsT _o)
	{
		_o.Key = Key;
		_o.Values = new List<int>();
		for (int i = 0; i < ValuesLength; i++)
		{
			_o.Values.Add(Values(i));
		}
	}

	public static Offset<Record_Int_Ints> Pack(FlatBufferBuilder builder, Record_Int_IntsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset valuesOffset = default;
		if (_o.Values != null)
		{
			int[] data = _o.Values.ToArray();
			valuesOffset = CreateValuesVector(builder, data);
		}
		return CreateRecord_Int_Ints(builder, _o.Key, valuesOffset);
	}
}
