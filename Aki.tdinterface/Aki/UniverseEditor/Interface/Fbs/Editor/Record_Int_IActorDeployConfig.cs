using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct Record_Int_IActorDeployConfig : IFlatbufferObject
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

	public IActorDeployConfig? Value
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IActorDeployConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static Record_Int_IActorDeployConfig GetRootAsRecord_Int_IActorDeployConfig(ByteBuffer _bb)
	{
		return GetRootAsRecord_Int_IActorDeployConfig(_bb, default);
	}

	public static Record_Int_IActorDeployConfig GetRootAsRecord_Int_IActorDeployConfig(ByteBuffer _bb, Record_Int_IActorDeployConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public Record_Int_IActorDeployConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<Record_Int_IActorDeployConfig> CreateRecord_Int_IActorDeployConfig(FlatBufferBuilder builder, int Key = 0, Offset<IActorDeployConfig> ValueOffset = default(Offset<IActorDeployConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddValue(builder, ValueOffset);
		AddKey(builder, Key);
		return EndRecord_Int_IActorDeployConfig(builder);
	}

	public static void StartRecord_Int_IActorDeployConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddKey(FlatBufferBuilder builder, int key)
	{
		builder.AddInt(0, key, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, Offset<IActorDeployConfig> valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, valueOffset.Value, 0);
	}

	public static Offset<Record_Int_IActorDeployConfig> EndRecord_Int_IActorDeployConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<Record_Int_IActorDeployConfig>(builder.EndTable());
	}

	public Record_Int_IActorDeployConfigT UnPack()
	{
		Record_Int_IActorDeployConfigT record_Int_IActorDeployConfigT = new Record_Int_IActorDeployConfigT();
		UnPackTo(record_Int_IActorDeployConfigT);
		return record_Int_IActorDeployConfigT;
	}

	public void UnPackTo(Record_Int_IActorDeployConfigT _o)
	{
		_o.Key = Key;
		_o.Value = (Value.HasValue ? Value.Value.UnPack() : null);
	}

	public static Offset<Record_Int_IActorDeployConfig> Pack(FlatBufferBuilder builder, Record_Int_IActorDeployConfigT _o)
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
		Offset<IActorDeployConfig> valueOffset = ((_o.Value == null) ? default(Offset<IActorDeployConfig>) : IActorDeployConfig.Pack(builder, _o.Value));
		return CreateRecord_Int_IActorDeployConfig(builder, _o.Key, valueOffset);
	}
}
