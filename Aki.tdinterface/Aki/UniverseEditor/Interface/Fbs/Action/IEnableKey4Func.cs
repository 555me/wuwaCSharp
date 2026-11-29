using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableKey4Func : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnable
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EEnableKey4FuncKey FuncKey
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EEnableKey4FuncKey.TimeScaled;
			}
			return (EEnableKey4FuncKey)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEnableKey4Func GetRootAsIEnableKey4Func(ByteBuffer _bb)
	{
		return GetRootAsIEnableKey4Func(_bb, default);
	}

	public static IEnableKey4Func GetRootAsIEnableKey4Func(ByteBuffer _bb, IEnableKey4Func obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableKey4Func __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableKey4Func> CreateIEnableKey4Func(FlatBufferBuilder builder, bool IsEnable = false, EEnableKey4FuncKey FuncKey = EEnableKey4FuncKey.TimeScaled)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFuncKey(builder, FuncKey);
		AddIsEnable(builder, IsEnable);
		return EndIEnableKey4Func(builder);
	}

	public static void StartIEnableKey4Func(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIsEnable(FlatBufferBuilder builder, bool isEnable)
	{
		builder.AddBool(0, isEnable, false);
	}

	public static void AddFuncKey(FlatBufferBuilder builder, EEnableKey4FuncKey funcKey)
	{
		builder.AddByte(1, (byte)funcKey, (byte)0);
	}

	public static Offset<IEnableKey4Func> EndIEnableKey4Func(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableKey4Func>(builder.EndTable());
	}

	public IEnableKey4FuncT UnPack()
	{
		IEnableKey4FuncT enableKey4FuncT = new IEnableKey4FuncT();
		UnPackTo(enableKey4FuncT);
		return enableKey4FuncT;
	}

	public void UnPackTo(IEnableKey4FuncT _o)
	{
		_o.IsEnable = IsEnable;
		_o.FuncKey = FuncKey;
	}

	public static Offset<IEnableKey4Func> Pack(FlatBufferBuilder builder, IEnableKey4FuncT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableKey4Func(builder, _o.IsEnable, _o.FuncKey);
	}
}
