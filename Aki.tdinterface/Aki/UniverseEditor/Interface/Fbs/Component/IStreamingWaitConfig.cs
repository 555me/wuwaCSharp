using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStreamingWaitConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float MinWaitStreamDuration
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxWaitStreamDuration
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

	public static IStreamingWaitConfig GetRootAsIStreamingWaitConfig(ByteBuffer _bb)
	{
		return GetRootAsIStreamingWaitConfig(_bb, default);
	}

	public static IStreamingWaitConfig GetRootAsIStreamingWaitConfig(ByteBuffer _bb, IStreamingWaitConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStreamingWaitConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStreamingWaitConfig> CreateIStreamingWaitConfig(FlatBufferBuilder builder, float MinWaitStreamDuration = 0f, float MaxWaitStreamDuration = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMaxWaitStreamDuration(builder, MaxWaitStreamDuration);
		AddMinWaitStreamDuration(builder, MinWaitStreamDuration);
		return EndIStreamingWaitConfig(builder);
	}

	public static void StartIStreamingWaitConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMinWaitStreamDuration(FlatBufferBuilder builder, float minWaitStreamDuration)
	{
		builder.AddFloat(0, minWaitStreamDuration, 0.0);
	}

	public static void AddMaxWaitStreamDuration(FlatBufferBuilder builder, float maxWaitStreamDuration)
	{
		builder.AddFloat(1, maxWaitStreamDuration, 0.0);
	}

	public static Offset<IStreamingWaitConfig> EndIStreamingWaitConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStreamingWaitConfig>(builder.EndTable());
	}

	public IStreamingWaitConfigT UnPack()
	{
		IStreamingWaitConfigT streamingWaitConfigT = new IStreamingWaitConfigT();
		UnPackTo(streamingWaitConfigT);
		return streamingWaitConfigT;
	}

	public void UnPackTo(IStreamingWaitConfigT _o)
	{
		_o.MinWaitStreamDuration = MinWaitStreamDuration;
		_o.MaxWaitStreamDuration = MaxWaitStreamDuration;
	}

	public static Offset<IStreamingWaitConfig> Pack(FlatBufferBuilder builder, IStreamingWaitConfigT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStreamingWaitConfig(builder, _o.MinWaitStreamDuration, _o.MaxWaitStreamDuration);
	}
}
