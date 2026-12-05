using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBtAlwaysTrueDecorator : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICommonBtAlwaysTrueDecorator GetRootAsICommonBtAlwaysTrueDecorator(ByteBuffer _bb)
	{
		return GetRootAsICommonBtAlwaysTrueDecorator(_bb, default);
	}

	public static ICommonBtAlwaysTrueDecorator GetRootAsICommonBtAlwaysTrueDecorator(ByteBuffer _bb, ICommonBtAlwaysTrueDecorator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtAlwaysTrueDecorator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonBtAlwaysTrueDecorator> CreateICommonBtAlwaysTrueDecorator(FlatBufferBuilder builder, ECommonBtDecoratorType Type = ECommonBtDecoratorType.Condition)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICommonBtAlwaysTrueDecorator(builder);
	}

	public static void StartICommonBtAlwaysTrueDecorator(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonBtDecoratorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICommonBtAlwaysTrueDecorator> EndICommonBtAlwaysTrueDecorator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtAlwaysTrueDecorator>(builder.EndTable());
	}

	public ICommonBtAlwaysTrueDecoratorT UnPack()
	{
		ICommonBtAlwaysTrueDecoratorT commonBtAlwaysTrueDecoratorT = new ICommonBtAlwaysTrueDecoratorT();
		UnPackTo(commonBtAlwaysTrueDecoratorT);
		return commonBtAlwaysTrueDecoratorT;
	}

	public void UnPackTo(ICommonBtAlwaysTrueDecoratorT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICommonBtAlwaysTrueDecorator> Pack(FlatBufferBuilder builder, ICommonBtAlwaysTrueDecoratorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICommonBtAlwaysTrueDecorator(builder, _o.Type);
	}
}
