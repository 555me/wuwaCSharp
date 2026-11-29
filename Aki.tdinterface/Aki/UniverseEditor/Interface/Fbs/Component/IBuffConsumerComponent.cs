using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBuffConsumerComponent : IFlatbufferObject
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

	public long BuffId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public long BulletId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0L;
			}
			return __p.bb.GetLong(num + __p.bb_pos);
		}
	}

	public int ProducerEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IBuffConsumerComponent GetRootAsIBuffConsumerComponent(ByteBuffer _bb)
	{
		return GetRootAsIBuffConsumerComponent(_bb, default);
	}

	public static IBuffConsumerComponent GetRootAsIBuffConsumerComponent(ByteBuffer _bb, IBuffConsumerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBuffConsumerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBuffConsumerComponent> CreateIBuffConsumerComponent(FlatBufferBuilder builder, bool Disabled = false, long BuffId = 0L, long BulletId = 0L, int ProducerEntityId = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBulletId(builder, BulletId);
		AddBuffId(builder, BuffId);
		AddProducerEntityId(builder, ProducerEntityId);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIBuffConsumerComponent(builder);
	}

	public static void StartIBuffConsumerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddBuffId(FlatBufferBuilder builder, long buffId)
	{
		builder.AddLong(1, buffId, 0L);
	}

	public static void AddBulletId(FlatBufferBuilder builder, long bulletId)
	{
		builder.AddLong(2, bulletId, 0L);
	}

	public static void AddProducerEntityId(FlatBufferBuilder builder, int producerEntityId)
	{
		builder.AddInt(3, producerEntityId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IBuffConsumerComponent> EndIBuffConsumerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBuffConsumerComponent>(builder.EndTable());
	}

	public IBuffConsumerComponentT UnPack()
	{
		IBuffConsumerComponentT buffConsumerComponentT = new IBuffConsumerComponentT();
		UnPackTo(buffConsumerComponentT);
		return buffConsumerComponentT;
	}

	public void UnPackTo(IBuffConsumerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.BuffId = BuffId;
		_o.BulletId = BulletId;
		_o.ProducerEntityId = ProducerEntityId;
		_o.NullMask = NullMask;
	}

	public static Offset<IBuffConsumerComponent> Pack(FlatBufferBuilder builder, IBuffConsumerComponentT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBuffConsumerComponent(builder, _o.Disabled, _o.BuffId, _o.BulletId, _o.ProducerEntityId, _o.NullMask);
	}
}
