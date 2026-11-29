using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public struct ICommonBtDecoratorBase : IFlatbufferObject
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

	public static ICommonBtDecoratorBase GetRootAsICommonBtDecoratorBase(ByteBuffer _bb)
	{
		return GetRootAsICommonBtDecoratorBase(_bb, default);
	}

	public static ICommonBtDecoratorBase GetRootAsICommonBtDecoratorBase(ByteBuffer _bb, ICommonBtDecoratorBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtDecoratorBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICommonBtDecoratorBase> CreateICommonBtDecoratorBase(FlatBufferBuilder builder, ECommonBtDecoratorType Type = ECommonBtDecoratorType.Condition)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICommonBtDecoratorBase(builder);
	}

	public static void StartICommonBtDecoratorBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonBtDecoratorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICommonBtDecoratorBase> EndICommonBtDecoratorBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtDecoratorBase>(builder.EndTable());
	}

	public ICommonBtDecoratorBaseT UnPack()
	{
		ICommonBtDecoratorBaseT commonBtDecoratorBaseT = new ICommonBtDecoratorBaseT();
		UnPackTo(commonBtDecoratorBaseT);
		return commonBtDecoratorBaseT;
	}

	public void UnPackTo(ICommonBtDecoratorBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICommonBtDecoratorBase> Pack(FlatBufferBuilder builder, ICommonBtDecoratorBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICommonBtDecoratorBase(builder, _o.Type);
	}
}
