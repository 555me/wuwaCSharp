using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct Record_Int_ITalkSequenceTransitions : IFlatbufferObject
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

	public static Record_Int_ITalkSequenceTransitions GetRootAsRecord_Int_ITalkSequenceTransitions(ByteBuffer _bb)
	{
		return GetRootAsRecord_Int_ITalkSequenceTransitions(_bb, default);
	}

	public static Record_Int_ITalkSequenceTransitions GetRootAsRecord_Int_ITalkSequenceTransitions(ByteBuffer _bb, Record_Int_ITalkSequenceTransitions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_Int_ITalkSequenceTransitions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITalkSequenceTransition? Values(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ITalkSequenceTransition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<Record_Int_ITalkSequenceTransitions> CreateRecord_Int_ITalkSequenceTransitions(FlatBufferBuilder builder, int Key = 0, VectorOffset ValuesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValues(builder, ValuesOffset);
		AddKey(builder, Key);
		return EndRecord_Int_ITalkSequenceTransitions(builder);
	}

	public static void StartRecord_Int_ITalkSequenceTransitions(FlatBufferBuilder builder)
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

	public static VectorOffset CreateValuesVector(FlatBufferBuilder builder, Offset<ITalkSequenceTransition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, Offset<ITalkSequenceTransition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITalkSequenceTransition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITalkSequenceTransition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITalkSequenceTransition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITalkSequenceTransition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartValuesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<Record_Int_ITalkSequenceTransitions> EndRecord_Int_ITalkSequenceTransitions(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_Int_ITalkSequenceTransitions>(builder.EndTable());
	}

	public Record_Int_ITalkSequenceTransitionsT UnPack()
	{
		Record_Int_ITalkSequenceTransitionsT record_Int_ITalkSequenceTransitionsT = new Record_Int_ITalkSequenceTransitionsT();
		UnPackTo(record_Int_ITalkSequenceTransitionsT);
		return record_Int_ITalkSequenceTransitionsT;
	}

	public void UnPackTo(Record_Int_ITalkSequenceTransitionsT _o)
	{
		_o.Key = Key;
		_o.Values = new List<ITalkSequenceTransitionT>();
		for (int i = 0; i < ValuesLength; i++)
		{
			_o.Values.Add(Values(i).HasValue ? Values(i).Value.UnPack() : null);
		}
	}

	public static Offset<Record_Int_ITalkSequenceTransitions> Pack(FlatBufferBuilder builder, Record_Int_ITalkSequenceTransitionsT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset valuesOffset = default;
		if (_o.Values != null)
		{
			Offset<ITalkSequenceTransition>[] array = new Offset<ITalkSequenceTransition>[_o.Values.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITalkSequenceTransition.Pack(builder, _o.Values[i]);
			}
			valuesOffset = CreateValuesVector(builder, array);
		}
		return CreateRecord_Int_ITalkSequenceTransitions(builder, _o.Key, valuesOffset);
	}
}
