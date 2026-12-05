using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveDanmakuTrackCountParam : IFlatbufferObject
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

	public int TrackCount
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ILiveDanmakuTrackCountParam GetRootAsILiveDanmakuTrackCountParam(ByteBuffer _bb)
	{
		return GetRootAsILiveDanmakuTrackCountParam(_bb, default);
	}

	public static ILiveDanmakuTrackCountParam GetRootAsILiveDanmakuTrackCountParam(ByteBuffer _bb, ILiveDanmakuTrackCountParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveDanmakuTrackCountParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveDanmakuTrackCountParam> CreateILiveDanmakuTrackCountParam(FlatBufferBuilder builder, ELiveParamType Type = ELiveParamType.Heat, int TrackCount = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTrackCount(builder, TrackCount);
		AddType(builder, Type);
		return EndILiveDanmakuTrackCountParam(builder);
	}

	public static void StartILiveDanmakuTrackCountParam(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTrackCount(FlatBufferBuilder builder, int trackCount)
	{
		builder.AddInt(1, trackCount, 0);
	}

	public static Offset<ILiveDanmakuTrackCountParam> EndILiveDanmakuTrackCountParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveDanmakuTrackCountParam>(builder.EndTable());
	}

	public ILiveDanmakuTrackCountParamT UnPack()
	{
		ILiveDanmakuTrackCountParamT liveDanmakuTrackCountParamT = new ILiveDanmakuTrackCountParamT();
		UnPackTo(liveDanmakuTrackCountParamT);
		return liveDanmakuTrackCountParamT;
	}

	public void UnPackTo(ILiveDanmakuTrackCountParamT _o)
	{
		_o.Type = Type;
		_o.TrackCount = TrackCount;
	}

	public static Offset<ILiveDanmakuTrackCountParam> Pack(FlatBufferBuilder builder, ILiveDanmakuTrackCountParamT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveDanmakuTrackCountParam(builder, _o.Type, _o.TrackCount);
	}
}
