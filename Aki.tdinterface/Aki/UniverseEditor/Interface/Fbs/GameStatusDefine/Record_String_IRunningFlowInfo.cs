using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct Record_String_IRunningFlowInfo : IFlatbufferObject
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

	public IRunningFlowInfo? Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IRunningFlowInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Record_String_IRunningFlowInfo GetRootAsRecord_String_IRunningFlowInfo(ByteBuffer _bb)
	{
		return GetRootAsRecord_String_IRunningFlowInfo(_bb, default);
	}

	public static Record_String_IRunningFlowInfo GetRootAsRecord_String_IRunningFlowInfo(ByteBuffer _bb, Record_String_IRunningFlowInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_String_IRunningFlowInfo __assign(int _i, ByteBuffer _bb)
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

	public static Offset<Record_String_IRunningFlowInfo> CreateRecord_String_IRunningFlowInfo(FlatBufferBuilder builder, StringOffset KeyOffset = default(StringOffset), Offset<IRunningFlowInfo> ValueOffset = default(Offset<IRunningFlowInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, ValueOffset);
		AddKey(builder, KeyOffset);
		return EndRecord_String_IRunningFlowInfo(builder);
	}

	public static void StartRecord_String_IRunningFlowInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, Offset<IRunningFlowInfo> valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valueOffset.Value, 0);
	}

	public static Offset<Record_String_IRunningFlowInfo> EndRecord_String_IRunningFlowInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_String_IRunningFlowInfo>(builder.EndTable());
	}

	public Record_String_IRunningFlowInfoT UnPack()
	{
		Record_String_IRunningFlowInfoT record_String_IRunningFlowInfoT = new Record_String_IRunningFlowInfoT();
		UnPackTo(record_String_IRunningFlowInfoT);
		return record_String_IRunningFlowInfoT;
	}

	public void UnPackTo(Record_String_IRunningFlowInfoT _o)
	{
		_o.Key = Key;
		_o.Value = (Value.HasValue ? Value.Value.UnPack() : null);
	}

	public static Offset<Record_String_IRunningFlowInfo> Pack(FlatBufferBuilder builder, Record_String_IRunningFlowInfoT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		Offset<IRunningFlowInfo> valueOffset = ((_o.Value == null) ? default(Offset<IRunningFlowInfo>) : IRunningFlowInfo.Pack(builder, _o.Value));
		return CreateRecord_String_IRunningFlowInfo(builder, keyOffset, valueOffset);
	}
}
