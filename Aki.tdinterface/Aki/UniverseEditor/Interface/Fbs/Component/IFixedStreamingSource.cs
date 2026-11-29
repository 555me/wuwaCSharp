using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFixedStreamingSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStreamingSourceMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStreamingSourceMode.Fixed;
			}
			return (EStreamingSourceMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IStreamingSourceConfig? StreamingSourceConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IStreamingSourceConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFixedStreamingSource GetRootAsIFixedStreamingSource(ByteBuffer _bb)
	{
		return GetRootAsIFixedStreamingSource(_bb, default);
	}

	public static IFixedStreamingSource GetRootAsIFixedStreamingSource(ByteBuffer _bb, IFixedStreamingSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedStreamingSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedStreamingSource> CreateIFixedStreamingSource(FlatBufferBuilder builder, EStreamingSourceMode Type = EStreamingSourceMode.Fixed, Offset<IStreamingSourceConfig> StreamingSourceConfigOffset = default(Offset<IStreamingSourceConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStreamingSourceConfig(builder, StreamingSourceConfigOffset);
		AddType(builder, Type);
		return EndIFixedStreamingSource(builder);
	}

	public static void StartIFixedStreamingSource(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EStreamingSourceMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStreamingSourceConfig(FlatBufferBuilder builder, Offset<IStreamingSourceConfig> streamingSourceConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, streamingSourceConfigOffset.Value, 0);
	}

	public static Offset<IFixedStreamingSource> EndIFixedStreamingSource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedStreamingSource>(builder.EndTable());
	}

	public IFixedStreamingSourceT UnPack()
	{
		IFixedStreamingSourceT fixedStreamingSourceT = new IFixedStreamingSourceT();
		UnPackTo(fixedStreamingSourceT);
		return fixedStreamingSourceT;
	}

	public void UnPackTo(IFixedStreamingSourceT _o)
	{
		_o.Type = Type;
		_o.StreamingSourceConfig = (StreamingSourceConfig.HasValue ? StreamingSourceConfig.Value.UnPack() : null);
	}

	public static Offset<IFixedStreamingSource> Pack(FlatBufferBuilder builder, IFixedStreamingSourceT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IStreamingSourceConfig> streamingSourceConfigOffset = ((_o.StreamingSourceConfig == null) ? default(Offset<IStreamingSourceConfig>) : IStreamingSourceConfig.Pack(builder, _o.StreamingSourceConfig));
		return CreateIFixedStreamingSource(builder, _o.Type, streamingSourceConfigOffset);
	}
}
