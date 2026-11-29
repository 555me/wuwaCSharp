using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct Record_String_Boolean : IFlatbufferObject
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

	public bool Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Record_String_Boolean GetRootAsRecord_String_Boolean(ByteBuffer _bb)
	{
		return GetRootAsRecord_String_Boolean(_bb, default);
	}

	public static Record_String_Boolean GetRootAsRecord_String_Boolean(ByteBuffer _bb, Record_String_Boolean obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_String_Boolean __assign(int _i, ByteBuffer _bb)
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

	public static Offset<Record_String_Boolean> CreateRecord_String_Boolean(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), bool Value = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddKey(builder, KeyOffset);
		AddValue(builder, Value);
		return EndRecord_String_Boolean(builder);
	}

	public static void StartRecord_String_Boolean(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, bool value)
	{
		builder.AddBool(1, value, false);
	}

	public static Offset<Record_String_Boolean> EndRecord_String_Boolean(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_String_Boolean>(builder.EndTable());
	}

	public Record_String_BooleanT UnPack()
	{
		Record_String_BooleanT record_String_BooleanT = new Record_String_BooleanT();
		UnPackTo(record_String_BooleanT);
		return record_String_BooleanT;
	}

	public void UnPackTo(Record_String_BooleanT _o)
	{
		_o.Key = Key;
		_o.Value = Value;
	}

	public static Offset<Record_String_Boolean> Pack(FlatBufferBuilder builder, Record_String_BooleanT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		return CreateRecord_String_Boolean(builder, keyOffset, _o.Value);
	}
}
