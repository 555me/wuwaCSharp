using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public struct IPerformerAiCoolDownDecorator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPerformerAiDecoratorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPerformerAiDecoratorType.Condition;
			}
			return (EPerformerAiDecoratorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CoolDown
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPerformerAiCoolDownDecorator GetRootAsIPerformerAiCoolDownDecorator(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiCoolDownDecorator(_bb, default);
	}

	public static IPerformerAiCoolDownDecorator GetRootAsIPerformerAiCoolDownDecorator(ByteBuffer _bb, IPerformerAiCoolDownDecorator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiCoolDownDecorator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformerAiCoolDownDecorator> CreateIPerformerAiCoolDownDecorator(FlatBufferBuilder builder, EPerformerAiDecoratorType Type = EPerformerAiDecoratorType.Condition, int CoolDown = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCoolDown(builder, CoolDown);
		AddType(builder, Type);
		return EndIPerformerAiCoolDownDecorator(builder);
	}

	public static void StartIPerformerAiCoolDownDecorator(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformerAiDecoratorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCoolDown(FlatBufferBuilder builder, int coolDown)
	{
		builder.AddInt(1, coolDown, 0);
	}

	public static Offset<IPerformerAiCoolDownDecorator> EndIPerformerAiCoolDownDecorator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiCoolDownDecorator>(builder.EndTable());
	}

	public IPerformerAiCoolDownDecoratorT UnPack()
	{
		IPerformerAiCoolDownDecoratorT performerAiCoolDownDecoratorT = new IPerformerAiCoolDownDecoratorT();
		UnPackTo(performerAiCoolDownDecoratorT);
		return performerAiCoolDownDecoratorT;
	}

	public void UnPackTo(IPerformerAiCoolDownDecoratorT _o)
	{
		_o.Type = Type;
		_o.CoolDown = CoolDown;
	}

	public static Offset<IPerformerAiCoolDownDecorator> Pack(FlatBufferBuilder builder, IPerformerAiCoolDownDecoratorT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPerformerAiCoolDownDecorator(builder, _o.Type, _o.CoolDown);
	}
}
