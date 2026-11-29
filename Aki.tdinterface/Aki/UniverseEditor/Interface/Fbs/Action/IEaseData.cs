using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEaseData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEaseType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEaseType.Linear;
			}
			return (EEaseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Duration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEaseData GetRootAsIEaseData(ByteBuffer _bb)
	{
		return GetRootAsIEaseData(_bb, default);
	}

	public static IEaseData GetRootAsIEaseData(ByteBuffer _bb, IEaseData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEaseData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEaseData> CreateIEaseData(FlatBufferBuilder builder, EEaseType Type = EEaseType.Linear, float Duration = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDuration(builder, Duration);
		AddType(builder, Type);
		return EndIEaseData(builder);
	}

	public static void StartIEaseData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEaseType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(1, duration, 0.0);
	}

	public static Offset<IEaseData> EndIEaseData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEaseData>(builder.EndTable());
	}

	public IEaseDataT UnPack()
	{
		IEaseDataT easeDataT = new IEaseDataT();
		UnPackTo(easeDataT);
		return easeDataT;
	}

	public void UnPackTo(IEaseDataT _o)
	{
		_o.Type = Type;
		_o.Duration = Duration;
	}

	public static Offset<IEaseData> Pack(FlatBufferBuilder builder, IEaseDataT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEaseData(builder, _o.Type, _o.Duration);
	}
}
