using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHookLockScreenDetectTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHookLockScreenDetectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHookLockScreenDetectType.CentralEllipse;
			}
			return (EHookLockScreenDetectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHookLockScreenDetectTypeBase GetRootAsIHookLockScreenDetectTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIHookLockScreenDetectTypeBase(_bb, default);
	}

	public static IHookLockScreenDetectTypeBase GetRootAsIHookLockScreenDetectTypeBase(ByteBuffer _bb, IHookLockScreenDetectTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHookLockScreenDetectTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHookLockScreenDetectTypeBase> CreateIHookLockScreenDetectTypeBase(FlatBufferBuilder builder, EHookLockScreenDetectType Type = EHookLockScreenDetectType.CentralEllipse)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHookLockScreenDetectTypeBase(builder);
	}

	public static void StartIHookLockScreenDetectTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHookLockScreenDetectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHookLockScreenDetectTypeBase> EndIHookLockScreenDetectTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHookLockScreenDetectTypeBase>(builder.EndTable());
	}

	public IHookLockScreenDetectTypeBaseT UnPack()
	{
		IHookLockScreenDetectTypeBaseT hookLockScreenDetectTypeBaseT = new IHookLockScreenDetectTypeBaseT();
		UnPackTo(hookLockScreenDetectTypeBaseT);
		return hookLockScreenDetectTypeBaseT;
	}

	public void UnPackTo(IHookLockScreenDetectTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHookLockScreenDetectTypeBase> Pack(FlatBufferBuilder builder, IHookLockScreenDetectTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHookLockScreenDetectTypeBase(builder, _o.Type);
	}
}
