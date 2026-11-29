using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveDanmakuIntervalParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveParamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveParamType.Heat;
			}
			return (ELiveParamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float SendInterval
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

	public static ILiveDanmakuIntervalParam GetRootAsILiveDanmakuIntervalParam(ByteBuffer _bb)
	{
		return GetRootAsILiveDanmakuIntervalParam(_bb, default);
	}

	public static ILiveDanmakuIntervalParam GetRootAsILiveDanmakuIntervalParam(ByteBuffer _bb, ILiveDanmakuIntervalParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveDanmakuIntervalParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveDanmakuIntervalParam> CreateILiveDanmakuIntervalParam(FlatBufferBuilder builder, ELiveParamType Type = ELiveParamType.Heat, float SendInterval = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSendInterval(builder, SendInterval);
		AddType(builder, Type);
		return EndILiveDanmakuIntervalParam(builder);
	}

	public static void StartILiveDanmakuIntervalParam(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSendInterval(FlatBufferBuilder builder, float sendInterval)
	{
		builder.AddFloat(1, sendInterval, 0.0);
	}

	public static Offset<ILiveDanmakuIntervalParam> EndILiveDanmakuIntervalParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveDanmakuIntervalParam>(builder.EndTable());
	}

	public ILiveDanmakuIntervalParamT UnPack()
	{
		ILiveDanmakuIntervalParamT liveDanmakuIntervalParamT = new ILiveDanmakuIntervalParamT();
		UnPackTo(liveDanmakuIntervalParamT);
		return liveDanmakuIntervalParamT;
	}

	public void UnPackTo(ILiveDanmakuIntervalParamT _o)
	{
		_o.Type = Type;
		_o.SendInterval = SendInterval;
	}

	public static Offset<ILiveDanmakuIntervalParam> Pack(FlatBufferBuilder builder, ILiveDanmakuIntervalParamT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveDanmakuIntervalParam(builder, _o.Type, _o.SendInterval);
	}
}
