using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct StringValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Value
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static StringValue GetRootAsStringValue(ByteBuffer _bb)
	{
		return GetRootAsStringValue(_bb, default);
	}

	public static StringValue GetRootAsStringValue(ByteBuffer _bb, StringValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public StringValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetValueBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetValueArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<StringValue> CreateStringValue(FlatBufferBuilder builder, StringOffset valueOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddValue(builder, valueOffset);
		return EndStringValue(builder);
	}

	public static void StartStringValue(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddValue(FlatBufferBuilder builder, StringOffset valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, valueOffset.Value, 0);
	}

	public static Offset<StringValue> EndStringValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<StringValue>(builder.EndTable());
	}

	public StringValueT UnPack()
	{
		StringValueT stringValueT = new StringValueT();
		UnPackTo(stringValueT);
		return stringValueT;
	}

	public void UnPackTo(StringValueT _o)
	{
		_o.Value = Value;
	}

	public static Offset<StringValue> Pack(FlatBufferBuilder builder, StringValueT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset valueOffset = ((_o.Value == null) ? default(StringOffset) : builder.CreateString(_o.Value));
		return CreateStringValue(builder, valueOffset);
	}
}
