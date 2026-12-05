using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public struct IPerformerAiAlwaysTrueDecorator : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPerformerAiAlwaysTrueDecorator GetRootAsIPerformerAiAlwaysTrueDecorator(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiAlwaysTrueDecorator(_bb, default);
	}

	public static IPerformerAiAlwaysTrueDecorator GetRootAsIPerformerAiAlwaysTrueDecorator(ByteBuffer _bb, IPerformerAiAlwaysTrueDecorator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiAlwaysTrueDecorator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformerAiAlwaysTrueDecorator> CreateIPerformerAiAlwaysTrueDecorator(FlatBufferBuilder builder, EPerformerAiDecoratorType Type = EPerformerAiDecoratorType.Condition)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPerformerAiAlwaysTrueDecorator(builder);
	}

	public static void StartIPerformerAiAlwaysTrueDecorator(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformerAiDecoratorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPerformerAiAlwaysTrueDecorator> EndIPerformerAiAlwaysTrueDecorator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiAlwaysTrueDecorator>(builder.EndTable());
	}

	public IPerformerAiAlwaysTrueDecoratorT UnPack()
	{
		IPerformerAiAlwaysTrueDecoratorT performerAiAlwaysTrueDecoratorT = new IPerformerAiAlwaysTrueDecoratorT();
		UnPackTo(performerAiAlwaysTrueDecoratorT);
		return performerAiAlwaysTrueDecoratorT;
	}

	public void UnPackTo(IPerformerAiAlwaysTrueDecoratorT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPerformerAiAlwaysTrueDecorator> Pack(FlatBufferBuilder builder, IPerformerAiAlwaysTrueDecoratorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPerformerAiAlwaysTrueDecorator(builder, _o.Type);
	}
}
