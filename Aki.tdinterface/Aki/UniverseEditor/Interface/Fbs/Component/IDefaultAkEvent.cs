using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDefaultAkEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAkEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAkEventType.Point;
			}
			return (EAkEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDefaultAkEvent GetRootAsIDefaultAkEvent(ByteBuffer _bb)
	{
		return GetRootAsIDefaultAkEvent(_bb, default);
	}

	public static IDefaultAkEvent GetRootAsIDefaultAkEvent(ByteBuffer _bb, IDefaultAkEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDefaultAkEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDefaultAkEvent> CreateIDefaultAkEvent(FlatBufferBuilder builder, EAkEventType Type = EAkEventType.Point)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDefaultAkEvent(builder);
	}

	public static void StartIDefaultAkEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EAkEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDefaultAkEvent> EndIDefaultAkEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDefaultAkEvent>(builder.EndTable());
	}

	public IDefaultAkEventT UnPack()
	{
		IDefaultAkEventT defaultAkEventT = new IDefaultAkEventT();
		UnPackTo(defaultAkEventT);
		return defaultAkEventT;
	}

	public void UnPackTo(IDefaultAkEventT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDefaultAkEvent> Pack(FlatBufferBuilder builder, IDefaultAkEventT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDefaultAkEvent(builder, _o.Type);
	}
}
