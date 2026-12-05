using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBtCoolDownDecorator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonBtDecoratorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonBtDecoratorType.Condition;
			}
			return (ECommonBtDecoratorType)__p.bb.Get(num + __p.bb_pos);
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

	public static ICommonBtCoolDownDecorator GetRootAsICommonBtCoolDownDecorator(ByteBuffer _bb)
	{
		return GetRootAsICommonBtCoolDownDecorator(_bb, default);
	}

	public static ICommonBtCoolDownDecorator GetRootAsICommonBtCoolDownDecorator(ByteBuffer _bb, ICommonBtCoolDownDecorator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtCoolDownDecorator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonBtCoolDownDecorator> CreateICommonBtCoolDownDecorator(FlatBufferBuilder builder, ECommonBtDecoratorType Type = ECommonBtDecoratorType.Condition, int CoolDown = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCoolDown(builder, CoolDown);
		AddType(builder, Type);
		return EndICommonBtCoolDownDecorator(builder);
	}

	public static void StartICommonBtCoolDownDecorator(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonBtDecoratorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCoolDown(FlatBufferBuilder builder, int coolDown)
	{
		builder.AddInt(1, coolDown, 0);
	}

	public static Offset<ICommonBtCoolDownDecorator> EndICommonBtCoolDownDecorator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtCoolDownDecorator>(builder.EndTable());
	}

	public ICommonBtCoolDownDecoratorT UnPack()
	{
		ICommonBtCoolDownDecoratorT commonBtCoolDownDecoratorT = new ICommonBtCoolDownDecoratorT();
		UnPackTo(commonBtCoolDownDecoratorT);
		return commonBtCoolDownDecoratorT;
	}

	public void UnPackTo(ICommonBtCoolDownDecoratorT _o)
	{
		_o.Type = Type;
		_o.CoolDown = CoolDown;
	}

	public static Offset<ICommonBtCoolDownDecorator> Pack(FlatBufferBuilder builder, ICommonBtCoolDownDecoratorT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICommonBtCoolDownDecorator(builder, _o.Type, _o.CoolDown);
	}
}
