using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsSupportedWalking : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsSupported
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

	public static ICheckIsSupportedWalking GetRootAsICheckIsSupportedWalking(ByteBuffer _bb)
	{
		return GetRootAsICheckIsSupportedWalking(_bb, default);
	}

	public static ICheckIsSupportedWalking GetRootAsICheckIsSupportedWalking(ByteBuffer _bb, ICheckIsSupportedWalking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsSupportedWalking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsSupportedWalking> CreateICheckIsSupportedWalking(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsSupported = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsSupported(builder, IsSupported);
		AddType(builder, Type);
		return EndICheckIsSupportedWalking(builder);
	}

	public static void StartICheckIsSupportedWalking(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsSupported(FlatBufferBuilder builder, bool isSupported)
	{
		builder.AddBool(1, isSupported, false);
	}

	public static Offset<ICheckIsSupportedWalking> EndICheckIsSupportedWalking(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsSupportedWalking>(builder.EndTable());
	}

	public ICheckIsSupportedWalkingT UnPack()
	{
		ICheckIsSupportedWalkingT checkIsSupportedWalkingT = new ICheckIsSupportedWalkingT();
		UnPackTo(checkIsSupportedWalkingT);
		return checkIsSupportedWalkingT;
	}

	public void UnPackTo(ICheckIsSupportedWalkingT _o)
	{
		_o.Type = Type;
		_o.IsSupported = IsSupported;
	}

	public static Offset<ICheckIsSupportedWalking> Pack(FlatBufferBuilder builder, ICheckIsSupportedWalkingT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsSupportedWalking(builder, _o.Type, _o.IsSupported);
	}
}
