using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonBtPlaceholder : IFlatbufferObject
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

	public string Name
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TCommonBtPlaceholderValue ValueType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TCommonBtPlaceholderValue.NONE;
			}
			return (TCommonBtPlaceholderValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RefTaskIdsLength
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ICommonBtPlaceholder GetRootAsICommonBtPlaceholder(ByteBuffer _bb)
	{
		return GetRootAsICommonBtPlaceholder(_bb, default);
	}

	public static ICommonBtPlaceholder GetRootAsICommonBtPlaceholder(ByteBuffer _bb, ICommonBtPlaceholder obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtPlaceholder __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? Value<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICommonBtOverrideActionInfo ValueAsICommonBtOverrideActionInfo()
	{
		return this.Value<ICommonBtOverrideActionInfo>().Value;
	}

	public ICommonBtOverrideConditionInfo ValueAsICommonBtOverrideConditionInfo()
	{
		return this.Value<ICommonBtOverrideConditionInfo>().Value;
	}

	public int RefTaskIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRefTaskIdsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetRefTaskIdsArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public static Offset<ICommonBtPlaceholder> CreateICommonBtPlaceholder(FlatBufferBuilder builder, int Id = 0, StringOffset NameOffset = default(StringOffset), TCommonBtPlaceholderValue Value_type = TCommonBtPlaceholderValue.NONE, int ValueOffset = 0, VectorOffset RefTaskIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddRefTaskIds(builder, RefTaskIdsOffset);
		AddValue(builder, ValueOffset);
		AddName(builder, NameOffset);
		AddId(builder, Id);
		AddValueType(builder, Value_type);
		return EndICommonBtPlaceholder(builder);
	}

	public static void StartICommonBtPlaceholder(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddValueType(FlatBufferBuilder builder, TCommonBtPlaceholderValue valueType)
	{
		builder.AddByte(2, (byte)valueType, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int valueOffset)
	{
		builder.AddOffset(3, valueOffset, 0);
	}

	public static void AddRefTaskIds(FlatBufferBuilder builder, VectorOffset refTaskIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, refTaskIdsOffset.Value, 0);
	}

	public static VectorOffset CreateRefTaskIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRefTaskIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefTaskIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRefTaskIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRefTaskIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICommonBtPlaceholder> EndICommonBtPlaceholder(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtPlaceholder>(builder.EndTable());
	}

	public ICommonBtPlaceholderT UnPack()
	{
		ICommonBtPlaceholderT commonBtPlaceholderT = new ICommonBtPlaceholderT();
		UnPackTo(commonBtPlaceholderT);
		return commonBtPlaceholderT;
	}

	public void UnPackTo(ICommonBtPlaceholderT _o)
	{
		_o.Id = Id;
		_o.Name = Name;
		_o.Value = new TCommonBtPlaceholderValueUnion();
		_o.Value.Type = ValueType;
		switch (ValueType)
		{
		case TCommonBtPlaceholderValue.ICommonBtOverrideActionInfo:
			_o.Value.Value = (this.Value<ICommonBtOverrideActionInfo>().HasValue ? this.Value<ICommonBtOverrideActionInfo>().Value.UnPack() : null);
			break;
		case TCommonBtPlaceholderValue.ICommonBtOverrideConditionInfo:
			_o.Value.Value = (this.Value<ICommonBtOverrideConditionInfo>().HasValue ? this.Value<ICommonBtOverrideConditionInfo>().Value.UnPack() : null);
			break;
		}
		_o.RefTaskIds = new List<int>();
		for (int i = 0; i < RefTaskIdsLength; i++)
		{
			_o.RefTaskIds.Add(RefTaskIds(i));
		}
	}

	public static Offset<ICommonBtPlaceholder> Pack(FlatBufferBuilder builder, ICommonBtPlaceholderT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		TCommonBtPlaceholderValue value_type = ((_o.Value != null) ? _o.Value.Type : TCommonBtPlaceholderValue.NONE);
		int valueOffset = ((_o.Value != null) ? TCommonBtPlaceholderValueUnion.Pack(builder, _o.Value) : 0);
		VectorOffset refTaskIdsOffset = default;
		if (_o.RefTaskIds != null)
		{
			int[] data = _o.RefTaskIds.ToArray();
			refTaskIdsOffset = CreateRefTaskIdsVector(builder, data);
		}
		return CreateICommonBtPlaceholder(builder, _o.Id, nameOffset, value_type, valueOffset, refTaskIdsOffset);
	}
}
