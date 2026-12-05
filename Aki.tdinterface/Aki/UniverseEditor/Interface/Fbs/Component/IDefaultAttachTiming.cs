using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDefaultAttachTiming : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAttachTimingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAttachTimingType.Default;
			}
			return (EAttachTimingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDefaultAttachTiming GetRootAsIDefaultAttachTiming(ByteBuffer _bb)
	{
		return GetRootAsIDefaultAttachTiming(_bb, default);
	}

	public static IDefaultAttachTiming GetRootAsIDefaultAttachTiming(ByteBuffer _bb, IDefaultAttachTiming obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDefaultAttachTiming __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDefaultAttachTiming> CreateIDefaultAttachTiming(FlatBufferBuilder builder, EAttachTimingType Type = EAttachTimingType.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDefaultAttachTiming(builder);
	}

	public static void StartIDefaultAttachTiming(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAttachTimingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDefaultAttachTiming> EndIDefaultAttachTiming(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDefaultAttachTiming>(builder.EndTable());
	}

	public IDefaultAttachTimingT UnPack()
	{
		IDefaultAttachTimingT defaultAttachTimingT = new IDefaultAttachTimingT();
		UnPackTo(defaultAttachTimingT);
		return defaultAttachTimingT;
	}

	public void UnPackTo(IDefaultAttachTimingT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDefaultAttachTiming> Pack(FlatBufferBuilder builder, IDefaultAttachTimingT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDefaultAttachTiming(builder, _o.Type);
	}
}
