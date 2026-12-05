using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBoxAkEvent : IFlatbufferObject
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

	public EAudioType AudioType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAudioType.AudioAMB;
			}
			return (EAudioType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Priority
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBoxAkEvent GetRootAsIBoxAkEvent(ByteBuffer _bb)
	{
		return GetRootAsIBoxAkEvent(_bb, default);
	}

	public static IBoxAkEvent GetRootAsIBoxAkEvent(ByteBuffer _bb, IBoxAkEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBoxAkEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBoxAkEvent> CreateIBoxAkEvent(FlatBufferBuilder builder, EAkEventType Type = EAkEventType.Point, EAudioType AudioType = EAudioType.AudioAMB, int Priority = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPriority(builder, Priority);
		AddAudioType(builder, AudioType);
		AddType(builder, Type);
		return EndIBoxAkEvent(builder);
	}

	public static void StartIBoxAkEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EAkEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAudioType(FlatBufferBuilder builder, EAudioType audioType)
	{
		builder.AddByte(1, (byte)audioType, (byte)0);
	}

	public static void AddPriority(FlatBufferBuilder builder, int priority)
	{
		builder.AddInt(2, priority, 0);
	}

	public static Offset<IBoxAkEvent> EndIBoxAkEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBoxAkEvent>(builder.EndTable());
	}

	public IBoxAkEventT UnPack()
	{
		IBoxAkEventT boxAkEventT = new IBoxAkEventT();
		UnPackTo(boxAkEventT);
		return boxAkEventT;
	}

	public void UnPackTo(IBoxAkEventT _o)
	{
		_o.Type = Type;
		_o.AudioType = AudioType;
		_o.Priority = Priority;
	}

	public static Offset<IBoxAkEvent> Pack(FlatBufferBuilder builder, IBoxAkEventT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBoxAkEvent(builder, _o.Type, _o.AudioType, _o.Priority);
	}
}
