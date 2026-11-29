using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveScConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ScId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float DelayTime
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

	public static ILiveScConfig GetRootAsILiveScConfig(ByteBuffer _bb)
	{
		return GetRootAsILiveScConfig(_bb, default);
	}

	public static ILiveScConfig GetRootAsILiveScConfig(ByteBuffer _bb, ILiveScConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveScConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveScConfig> CreateILiveScConfig(FlatBufferBuilder builder, int ScId = 0, float DelayTime = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDelayTime(builder, DelayTime);
		AddScId(builder, ScId);
		return EndILiveScConfig(builder);
	}

	public static void StartILiveScConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddScId(FlatBufferBuilder builder, int scId)
	{
		builder.AddInt(0, scId, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static Offset<ILiveScConfig> EndILiveScConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveScConfig>(builder.EndTable());
	}

	public ILiveScConfigT UnPack()
	{
		ILiveScConfigT liveScConfigT = new ILiveScConfigT();
		UnPackTo(liveScConfigT);
		return liveScConfigT;
	}

	public void UnPackTo(ILiveScConfigT _o)
	{
		_o.ScId = ScId;
		_o.DelayTime = DelayTime;
	}

	public static Offset<ILiveScConfig> Pack(FlatBufferBuilder builder, ILiveScConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveScConfig(builder, _o.ScId, _o.DelayTime);
	}
}
