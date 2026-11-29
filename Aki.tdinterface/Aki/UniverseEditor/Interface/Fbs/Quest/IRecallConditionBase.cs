using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRecallConditionBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERecallConditionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERecallConditionType.ByEntityType;
			}
			return (ERecallConditionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ERecallOperation Operation
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ERecallOperation.Include;
			}
			return (ERecallOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRecallConditionBase GetRootAsIRecallConditionBase(ByteBuffer _bb)
	{
		return GetRootAsIRecallConditionBase(_bb, default);
	}

	public static IRecallConditionBase GetRootAsIRecallConditionBase(ByteBuffer _bb, IRecallConditionBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRecallConditionBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRecallConditionBase> CreateIRecallConditionBase(FlatBufferBuilder builder, ERecallConditionType Type = ERecallConditionType.ByEntityType, ERecallOperation Operation = ERecallOperation.Include)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOperation(builder, Operation);
		AddType(builder, Type);
		return EndIRecallConditionBase(builder);
	}

	public static void StartIRecallConditionBase(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERecallConditionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOperation(FlatBufferBuilder builder, ERecallOperation operation)
	{
		builder.AddByte(1, (byte)operation, (byte)0);
	}

	public static Offset<IRecallConditionBase> EndIRecallConditionBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRecallConditionBase>(builder.EndTable());
	}

	public IRecallConditionBaseT UnPack()
	{
		IRecallConditionBaseT recallConditionBaseT = new IRecallConditionBaseT();
		UnPackTo(recallConditionBaseT);
		return recallConditionBaseT;
	}

	public void UnPackTo(IRecallConditionBaseT _o)
	{
		_o.Type = Type;
		_o.Operation = Operation;
	}

	public static Offset<IRecallConditionBase> Pack(FlatBufferBuilder builder, IRecallConditionBaseT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRecallConditionBase(builder, _o.Type, _o.Operation);
	}
}
