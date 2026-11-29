using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBuffProducerComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TAddBuffMode AddBuffModeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TAddBuffMode.NONE;
			}
			return (TAddBuffMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public long BuffId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBuffProducerComponent GetRootAsIBuffProducerComponent(ByteBuffer _bb)
	{
		return GetRootAsIBuffProducerComponent(_bb, default);
	}

	public static IBuffProducerComponent GetRootAsIBuffProducerComponent(ByteBuffer _bb, IBuffProducerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuffProducerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? AddBuffMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAdsorbAddBuff AddBuffModeAsIAdsorbAddBuff()
	{
		return this.AddBuffMode<IAdsorbAddBuff>().Value;
	}

	public IFireBulletAddBuff AddBuffModeAsIFireBulletAddBuff()
	{
		return this.AddBuffMode<IFireBulletAddBuff>().Value;
	}

	public IImmediateAddBuff AddBuffModeAsIImmediateAddBuff()
	{
		return this.AddBuffMode<IImmediateAddBuff>().Value;
	}

	public static Offset<IBuffProducerComponent> CreateIBuffProducerComponent(FlatBufferBuilder builder, bool Disabled = false, TAddBuffMode AddBuffMode_type = TAddBuffMode.NONE, int AddBuffModeOffset = 0, long BuffId = 0L, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBuffId(builder, BuffId);
		AddAddBuffMode(builder, AddBuffModeOffset);
		AddNullMask(builder, NullMask);
		AddAddBuffModeType(builder, AddBuffMode_type);
		AddDisabled(builder, Disabled);
		return EndIBuffProducerComponent(builder);
	}

	public static void StartIBuffProducerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddAddBuffModeType(FlatBufferBuilder builder, TAddBuffMode addBuffModeType)
	{
		builder.AddByte(1, (byte)addBuffModeType, (byte)0);
	}

	public static void AddAddBuffMode(FlatBufferBuilder builder, int addBuffModeOffset)
	{
		builder.AddOffset(2, addBuffModeOffset, 0);
	}

	public static void AddBuffId(FlatBufferBuilder builder, long buffId)
	{
		builder.AddLong(3, buffId, 0L);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IBuffProducerComponent> EndIBuffProducerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuffProducerComponent>(builder.EndTable());
	}

	public IBuffProducerComponentT UnPack()
	{
		IBuffProducerComponentT buffProducerComponentT = new IBuffProducerComponentT();
		UnPackTo(buffProducerComponentT);
		return buffProducerComponentT;
	}

	public void UnPackTo(IBuffProducerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.AddBuffMode = new TAddBuffModeUnion();
		_o.AddBuffMode.Type = AddBuffModeType;
		switch (AddBuffModeType)
		{
		case TAddBuffMode.IAdsorbAddBuff:
			_o.AddBuffMode.Value = (this.AddBuffMode<IAdsorbAddBuff>().HasValue ? this.AddBuffMode<IAdsorbAddBuff>().Value.UnPack() : null);
			break;
		case TAddBuffMode.IFireBulletAddBuff:
			_o.AddBuffMode.Value = (this.AddBuffMode<IFireBulletAddBuff>().HasValue ? this.AddBuffMode<IFireBulletAddBuff>().Value.UnPack() : null);
			break;
		case TAddBuffMode.IImmediateAddBuff:
			_o.AddBuffMode.Value = (this.AddBuffMode<IImmediateAddBuff>().HasValue ? this.AddBuffMode<IImmediateAddBuff>().Value.UnPack() : null);
			break;
		}
		_o.BuffId = BuffId;
		_o.NullMask = NullMask;
	}

	public static Offset<IBuffProducerComponent> Pack(FlatBufferBuilder builder, IBuffProducerComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TAddBuffMode addBuffMode_type = ((_o.AddBuffMode != null) ? _o.AddBuffMode.Type : TAddBuffMode.NONE);
		int addBuffModeOffset = ((_o.AddBuffMode != null) ? TAddBuffModeUnion.Pack(builder, _o.AddBuffMode) : 0);
		return CreateIBuffProducerComponent(builder, _o.Disabled, addBuffMode_type, addBuffModeOffset, _o.BuffId, _o.NullMask);
	}
}
