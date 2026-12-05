using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct Record_String_Strings : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static Record_String_Strings GetRootAsRecord_String_Strings(ByteBuffer _bb)
	{
		return GetRootAsRecord_String_Strings(_bb, default);
	}

	public static Record_String_Strings GetRootAsRecord_String_Strings(ByteBuffer _bb, Record_String_Strings obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_String_Strings __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public string Values(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<Record_String_Strings> CreateRecord_String_Strings(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), VectorOffset ValuesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValues(builder, ValuesOffset);
		AddKey(builder, KeyOffset);
		return EndRecord_String_Strings(builder);
	}

	public static void StartRecord_String_Strings(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddValues(FlatBufferBuilder builder, VectorOffset valuesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valuesOffset.Value, 0);
	}

	public static VectorOffset CreateValuesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartValuesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<Record_String_Strings> EndRecord_String_Strings(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_String_Strings>(builder.EndTable());
	}

	public Record_String_StringsT UnPack()
	{
		Record_String_StringsT record_String_StringsT = new Record_String_StringsT();
		UnPackTo(record_String_StringsT);
		return record_String_StringsT;
	}

	public void UnPackTo(Record_String_StringsT _o)
	{
		_o.Key = Key;
		_o.Values = new List<string>();
		for (int i = 0; i < ValuesLength; i++)
		{
			_o.Values.Add(Values(i));
		}
	}

	public static Offset<Record_String_Strings> Pack(FlatBufferBuilder builder, Record_String_StringsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		VectorOffset valuesOffset = default;
		if (_o.Values != null)
		{
			StringOffset[] array = new StringOffset[_o.Values.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Values[i]);
			}
			valuesOffset = CreateValuesVector(builder, array);
		}
		return CreateRecord_String_Strings(builder, keyOffset, valuesOffset);
	}
}
