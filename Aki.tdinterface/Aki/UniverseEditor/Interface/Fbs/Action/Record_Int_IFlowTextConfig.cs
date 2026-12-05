using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct Record_Int_IFlowTextConfig : IFlatbufferObject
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

	public IFlowTextConfig? Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowTextConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Record_Int_IFlowTextConfig GetRootAsRecord_Int_IFlowTextConfig(ByteBuffer _bb)
	{
		return GetRootAsRecord_Int_IFlowTextConfig(_bb, default);
	}

	public static Record_Int_IFlowTextConfig GetRootAsRecord_Int_IFlowTextConfig(ByteBuffer _bb, Record_Int_IFlowTextConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_Int_IFlowTextConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<Record_Int_IFlowTextConfig> CreateRecord_Int_IFlowTextConfig(FlatBufferBuilder builder, int Key = 0, Offset<IFlowTextConfig> ValueOffset = default(Offset<IFlowTextConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, ValueOffset);
		AddKey(builder, Key);
		return EndRecord_Int_IFlowTextConfig(builder);
	}

	public static void StartRecord_Int_IFlowTextConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, int key)
	{
		builder.AddInt(0, key, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, Offset<IFlowTextConfig> valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valueOffset.Value, 0);
	}

	public static Offset<Record_Int_IFlowTextConfig> EndRecord_Int_IFlowTextConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_Int_IFlowTextConfig>(builder.EndTable());
	}

	public Record_Int_IFlowTextConfigT UnPack()
	{
		Record_Int_IFlowTextConfigT record_Int_IFlowTextConfigT = new Record_Int_IFlowTextConfigT();
		UnPackTo(record_Int_IFlowTextConfigT);
		return record_Int_IFlowTextConfigT;
	}

	public void UnPackTo(Record_Int_IFlowTextConfigT _o)
	{
		_o.Key = Key;
		_o.Value = (Value.HasValue ? Value.Value.UnPack() : null);
	}

	public static Offset<Record_Int_IFlowTextConfig> Pack(FlatBufferBuilder builder, Record_Int_IFlowTextConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFlowTextConfig> valueOffset = ((_o.Value == null) ? default(Offset<IFlowTextConfig>) : IFlowTextConfig.Pack(builder, _o.Value));
		return CreateRecord_Int_IFlowTextConfig(builder, _o.Key, valueOffset);
	}
}
