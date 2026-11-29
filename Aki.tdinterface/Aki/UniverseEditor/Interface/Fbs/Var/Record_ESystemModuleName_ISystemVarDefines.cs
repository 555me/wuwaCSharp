using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct Record_ESystemModuleName_ISystemVarDefines : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemModuleName Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemModuleName.Common;
			}
			return (ESystemModuleName)__p.bb.Get(num + __p.bb_pos);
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

	public static Record_ESystemModuleName_ISystemVarDefines GetRootAsRecord_ESystemModuleName_ISystemVarDefines(ByteBuffer _bb)
	{
		return GetRootAsRecord_ESystemModuleName_ISystemVarDefines(_bb, default);
	}

	public static Record_ESystemModuleName_ISystemVarDefines GetRootAsRecord_ESystemModuleName_ISystemVarDefines(ByteBuffer _bb, Record_ESystemModuleName_ISystemVarDefines obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_ESystemModuleName_ISystemVarDefines __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISystemVarDefine? Values(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISystemVarDefine).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<Record_ESystemModuleName_ISystemVarDefines> CreateRecord_ESystemModuleName_ISystemVarDefines(FlatBufferBuilder builder, ESystemModuleName Key = ESystemModuleName.Common, VectorOffset ValuesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValues(builder, ValuesOffset);
		AddKey(builder, Key);
		return EndRecord_ESystemModuleName_ISystemVarDefines(builder);
	}

	public static void StartRecord_ESystemModuleName_ISystemVarDefines(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, ESystemModuleName key)
	{
		builder.AddByte(0, (byte)key, (byte)0);
	}

	public static void AddValues(FlatBufferBuilder builder, VectorOffset valuesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valuesOffset.Value, 0);
	}

	public static VectorOffset CreateValuesVector(FlatBufferBuilder builder, Offset<ISystemVarDefine>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, Offset<ISystemVarDefine>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISystemVarDefine>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISystemVarDefine>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISystemVarDefine>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISystemVarDefine>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartValuesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<Record_ESystemModuleName_ISystemVarDefines> EndRecord_ESystemModuleName_ISystemVarDefines(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_ESystemModuleName_ISystemVarDefines>(builder.EndTable());
	}

	public Record_ESystemModuleName_ISystemVarDefinesT UnPack()
	{
		Record_ESystemModuleName_ISystemVarDefinesT record_ESystemModuleName_ISystemVarDefinesT = new Record_ESystemModuleName_ISystemVarDefinesT();
		UnPackTo(record_ESystemModuleName_ISystemVarDefinesT);
		return record_ESystemModuleName_ISystemVarDefinesT;
	}

	public void UnPackTo(Record_ESystemModuleName_ISystemVarDefinesT _o)
	{
		_o.Key = Key;
		_o.Values = new List<ISystemVarDefineT>();
		for (int i = 0; i < ValuesLength; i++)
		{
			_o.Values.Add(Values(i).HasValue ? Values(i).Value.UnPack() : null);
		}
	}

	public static Offset<Record_ESystemModuleName_ISystemVarDefines> Pack(FlatBufferBuilder builder, Record_ESystemModuleName_ISystemVarDefinesT _o)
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
			Offset<ISystemVarDefine>[] array = new Offset<ISystemVarDefine>[_o.Values.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISystemVarDefine.Pack(builder, _o.Values[i]);
			}
			valuesOffset = CreateValuesVector(builder, array);
		}
		return CreateRecord_ESystemModuleName_ISystemVarDefines(builder, _o.Key, valuesOffset);
	}
}
