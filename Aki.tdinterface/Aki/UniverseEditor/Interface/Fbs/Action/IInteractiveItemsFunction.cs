using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractiveItemsFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableFunctionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableFunctionType.TeleportDungeon;
			}
			return (EEnableFunctionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool Enable
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractiveItemsFunction GetRootAsIInteractiveItemsFunction(ByteBuffer _bb)
	{
		return GetRootAsIInteractiveItemsFunction(_bb, default);
	}

	public static IInteractiveItemsFunction GetRootAsIInteractiveItemsFunction(ByteBuffer _bb, IInteractiveItemsFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractiveItemsFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractiveItemsFunction> CreateIInteractiveItemsFunction(FlatBufferBuilder builder, EEnableFunctionType Type = EEnableFunctionType.TeleportDungeon, bool Enable = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEnable(builder, Enable);
		AddType(builder, Type);
		return EndIInteractiveItemsFunction(builder);
	}

	public static void StartIInteractiveItemsFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableFunctionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(1, enable, false);
	}

	public static Offset<IInteractiveItemsFunction> EndIInteractiveItemsFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractiveItemsFunction>(builder.EndTable());
	}

	public IInteractiveItemsFunctionT UnPack()
	{
		IInteractiveItemsFunctionT interactiveItemsFunctionT = new IInteractiveItemsFunctionT();
		UnPackTo(interactiveItemsFunctionT);
		return interactiveItemsFunctionT;
	}

	public void UnPackTo(IInteractiveItemsFunctionT _o)
	{
		_o.Type = Type;
		_o.Enable = Enable;
	}

	public static Offset<IInteractiveItemsFunction> Pack(FlatBufferBuilder builder, IInteractiveItemsFunctionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractiveItemsFunction(builder, _o.Type, _o.Enable);
	}
}
