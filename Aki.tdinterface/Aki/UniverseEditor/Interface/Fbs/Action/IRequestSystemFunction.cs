using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRequestSystemFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IBuyGoods? SystemFunction
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IBuyGoods).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRequestSystemFunction GetRootAsIRequestSystemFunction(ByteBuffer _bb)
	{
		return GetRootAsIRequestSystemFunction(_bb, default);
	}

	public static IRequestSystemFunction GetRootAsIRequestSystemFunction(ByteBuffer _bb, IRequestSystemFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRequestSystemFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRequestSystemFunction> CreateIRequestSystemFunction(FlatBufferBuilder builder, Offset<IBuyGoods> SystemFunctionOffset = default(Offset<IBuyGoods>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSystemFunction(builder, SystemFunctionOffset);
		return EndIRequestSystemFunction(builder);
	}

	public static void StartIRequestSystemFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSystemFunction(FlatBufferBuilder builder, Offset<IBuyGoods> systemFunctionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, systemFunctionOffset.Value, 0);
	}

	public static Offset<IRequestSystemFunction> EndIRequestSystemFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRequestSystemFunction>(builder.EndTable());
	}

	public IRequestSystemFunctionT UnPack()
	{
		IRequestSystemFunctionT requestSystemFunctionT = new IRequestSystemFunctionT();
		UnPackTo(requestSystemFunctionT);
		return requestSystemFunctionT;
	}

	public void UnPackTo(IRequestSystemFunctionT _o)
	{
		_o.SystemFunction = (SystemFunction.HasValue ? SystemFunction.Value.UnPack() : null);
	}

	public static Offset<IRequestSystemFunction> Pack(FlatBufferBuilder builder, IRequestSystemFunctionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBuyGoods> systemFunctionOffset = ((_o.SystemFunction == null) ? default(Offset<IBuyGoods>) : IBuyGoods.Pack(builder, _o.SystemFunction));
		return CreateIRequestSystemFunction(builder, systemFunctionOffset);
	}
}
