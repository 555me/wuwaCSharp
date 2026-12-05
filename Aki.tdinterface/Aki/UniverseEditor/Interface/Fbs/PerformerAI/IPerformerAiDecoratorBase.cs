using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.PerformerAI;

public struct IPerformerAiDecoratorBase : IFlatbufferObject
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

	public static IPerformerAiDecoratorBase GetRootAsIPerformerAiDecoratorBase(ByteBuffer _bb)
	{
		return GetRootAsIPerformerAiDecoratorBase(_bb, default);
	}

	public static IPerformerAiDecoratorBase GetRootAsIPerformerAiDecoratorBase(ByteBuffer _bb, IPerformerAiDecoratorBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPerformerAiDecoratorBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPerformerAiDecoratorBase> CreateIPerformerAiDecoratorBase(FlatBufferBuilder builder, EPerformerAiDecoratorType Type = EPerformerAiDecoratorType.Condition)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPerformerAiDecoratorBase(builder);
	}

	public static void StartIPerformerAiDecoratorBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPerformerAiDecoratorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPerformerAiDecoratorBase> EndIPerformerAiDecoratorBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPerformerAiDecoratorBase>(builder.EndTable());
	}

	public IPerformerAiDecoratorBaseT UnPack()
	{
		IPerformerAiDecoratorBaseT performerAiDecoratorBaseT = new IPerformerAiDecoratorBaseT();
		UnPackTo(performerAiDecoratorBaseT);
		return performerAiDecoratorBaseT;
	}

	public void UnPackTo(IPerformerAiDecoratorBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPerformerAiDecoratorBase> Pack(FlatBufferBuilder builder, IPerformerAiDecoratorBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPerformerAiDecoratorBase(builder, _o.Type);
	}
}
