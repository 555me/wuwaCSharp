using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHookLockScreenDetectTypeCentralEllipse : IFlatbufferObject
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

	public static IHookLockScreenDetectTypeCentralEllipse GetRootAsIHookLockScreenDetectTypeCentralEllipse(ByteBuffer _bb)
	{
		return GetRootAsIHookLockScreenDetectTypeCentralEllipse(_bb, default);
	}

	public static IHookLockScreenDetectTypeCentralEllipse GetRootAsIHookLockScreenDetectTypeCentralEllipse(ByteBuffer _bb, IHookLockScreenDetectTypeCentralEllipse obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHookLockScreenDetectTypeCentralEllipse __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHookLockScreenDetectTypeCentralEllipse> CreateIHookLockScreenDetectTypeCentralEllipse(FlatBufferBuilder builder, EHookLockScreenDetectType Type = EHookLockScreenDetectType.CentralEllipse)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHookLockScreenDetectTypeCentralEllipse(builder);
	}

	public static void StartIHookLockScreenDetectTypeCentralEllipse(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHookLockScreenDetectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHookLockScreenDetectTypeCentralEllipse> EndIHookLockScreenDetectTypeCentralEllipse(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHookLockScreenDetectTypeCentralEllipse>(builder.EndTable());
	}

	public IHookLockScreenDetectTypeCentralEllipseT UnPack()
	{
		IHookLockScreenDetectTypeCentralEllipseT hookLockScreenDetectTypeCentralEllipseT = new IHookLockScreenDetectTypeCentralEllipseT();
		UnPackTo(hookLockScreenDetectTypeCentralEllipseT);
		return hookLockScreenDetectTypeCentralEllipseT;
	}

	public void UnPackTo(IHookLockScreenDetectTypeCentralEllipseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHookLockScreenDetectTypeCentralEllipse> Pack(FlatBufferBuilder builder, IHookLockScreenDetectTypeCentralEllipseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHookLockScreenDetectTypeCentralEllipse(builder, _o.Type);
	}
}
