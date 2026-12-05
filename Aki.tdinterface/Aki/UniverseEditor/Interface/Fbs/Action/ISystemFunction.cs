using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISystemFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemFunction Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemFunction.BuyGoods;
			}
			return (ESystemFunction)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISystemFunction GetRootAsISystemFunction(ByteBuffer _bb)
	{
		return GetRootAsISystemFunction(_bb, default);
	}

	public static ISystemFunction GetRootAsISystemFunction(ByteBuffer _bb, ISystemFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISystemFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISystemFunction> CreateISystemFunction(FlatBufferBuilder builder, ESystemFunction Type = ESystemFunction.BuyGoods)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISystemFunction(builder);
	}

	public static void StartISystemFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemFunction type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISystemFunction> EndISystemFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISystemFunction>(builder.EndTable());
	}

	public ISystemFunctionT UnPack()
	{
		ISystemFunctionT systemFunctionT = new ISystemFunctionT();
		UnPackTo(systemFunctionT);
		return systemFunctionT;
	}

	public void UnPackTo(ISystemFunctionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISystemFunction> Pack(FlatBufferBuilder builder, ISystemFunctionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISystemFunction(builder, _o.Type);
	}
}
