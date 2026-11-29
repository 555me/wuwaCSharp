using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInitStateMagneticStorm : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInitStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInitStateType.Birth;
			}
			return (EInitStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInitStateMagneticStorm GetRootAsIInitStateMagneticStorm(ByteBuffer _bb)
	{
		return GetRootAsIInitStateMagneticStorm(_bb, default);
	}

	public static IInitStateMagneticStorm GetRootAsIInitStateMagneticStorm(ByteBuffer _bb, IInitStateMagneticStorm obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInitStateMagneticStorm __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInitStateMagneticStorm> CreateIInitStateMagneticStorm(FlatBufferBuilder builder, EInitStateType Type = EInitStateType.Birth)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInitStateMagneticStorm(builder);
	}

	public static void StartIInitStateMagneticStorm(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInitStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInitStateMagneticStorm> EndIInitStateMagneticStorm(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInitStateMagneticStorm>(builder.EndTable());
	}

	public IInitStateMagneticStormT UnPack()
	{
		IInitStateMagneticStormT initStateMagneticStormT = new IInitStateMagneticStormT();
		UnPackTo(initStateMagneticStormT);
		return initStateMagneticStormT;
	}

	public void UnPackTo(IInitStateMagneticStormT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInitStateMagneticStorm> Pack(FlatBufferBuilder builder, IInitStateMagneticStormT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInitStateMagneticStorm(builder, _o.Type);
	}
}
