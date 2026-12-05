using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableClientFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableClientFunctionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableClientFunctionType.HealthBarDisplay;
			}
			return (EEnableClientFunctionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableClientFunction GetRootAsIEnableClientFunction(ByteBuffer _bb)
	{
		return GetRootAsIEnableClientFunction(_bb, default);
	}

	public static IEnableClientFunction GetRootAsIEnableClientFunction(ByteBuffer _bb, IEnableClientFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableClientFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableClientFunction> CreateIEnableClientFunction(FlatBufferBuilder builder, EEnableClientFunctionType Type = EEnableClientFunctionType.HealthBarDisplay)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEnableClientFunction(builder);
	}

	public static void StartIEnableClientFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableClientFunctionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEnableClientFunction> EndIEnableClientFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableClientFunction>(builder.EndTable());
	}

	public IEnableClientFunctionT UnPack()
	{
		IEnableClientFunctionT enableClientFunctionT = new IEnableClientFunctionT();
		UnPackTo(enableClientFunctionT);
		return enableClientFunctionT;
	}

	public void UnPackTo(IEnableClientFunctionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEnableClientFunction> Pack(FlatBufferBuilder builder, IEnableClientFunctionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableClientFunction(builder, _o.Type);
	}
}
