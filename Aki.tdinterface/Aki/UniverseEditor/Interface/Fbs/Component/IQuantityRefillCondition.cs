using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IQuantityRefillCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESpawnMonsterCompleteCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESpawnMonsterCompleteCondition.AllKill;
			}
			return (ESpawnMonsterCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Quantity
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float DelayRefill
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IQuantityRefillCondition GetRootAsIQuantityRefillCondition(ByteBuffer _bb)
	{
		return GetRootAsIQuantityRefillCondition(_bb, default);
	}

	public static IQuantityRefillCondition GetRootAsIQuantityRefillCondition(ByteBuffer _bb, IQuantityRefillCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuantityRefillCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IQuantityRefillCondition> CreateIQuantityRefillCondition(FlatBufferBuilder builder, ESpawnMonsterCompleteCondition Type = ESpawnMonsterCompleteCondition.AllKill, int Quantity = 0, float DelayRefill = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddDelayRefill(builder, DelayRefill);
		AddQuantity(builder, Quantity);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIQuantityRefillCondition(builder);
	}

	public static void StartIQuantityRefillCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESpawnMonsterCompleteCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQuantity(FlatBufferBuilder builder, int quantity)
	{
		builder.AddInt(1, quantity, 0);
	}

	public static void AddDelayRefill(FlatBufferBuilder builder, float delayRefill)
	{
		builder.AddFloat(2, delayRefill, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IQuantityRefillCondition> EndIQuantityRefillCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuantityRefillCondition>(builder.EndTable());
	}

	public IQuantityRefillConditionT UnPack()
	{
		IQuantityRefillConditionT quantityRefillConditionT = new IQuantityRefillConditionT();
		UnPackTo(quantityRefillConditionT);
		return quantityRefillConditionT;
	}

	public void UnPackTo(IQuantityRefillConditionT _o)
	{
		_o.Type = Type;
		_o.Quantity = Quantity;
		_o.DelayRefill = DelayRefill;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuantityRefillCondition> Pack(FlatBufferBuilder builder, IQuantityRefillConditionT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIQuantityRefillCondition(builder, _o.Type, _o.Quantity, _o.DelayRefill, _o.NullMask);
	}
}
