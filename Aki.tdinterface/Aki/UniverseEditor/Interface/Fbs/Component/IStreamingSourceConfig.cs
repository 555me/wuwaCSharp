using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStreamingSourceConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StreamingSourceTargetEntityId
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

	public bool IsNoRenderStreaming
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStreamingSourceConfig GetRootAsIStreamingSourceConfig(ByteBuffer _bb)
	{
		return GetRootAsIStreamingSourceConfig(_bb, default);
	}

	public static IStreamingSourceConfig GetRootAsIStreamingSourceConfig(ByteBuffer _bb, IStreamingSourceConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStreamingSourceConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStreamingSourceConfig> CreateIStreamingSourceConfig(FlatBufferBuilder builder, int StreamingSourceTargetEntityId = 0, bool IsNoRenderStreaming = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStreamingSourceTargetEntityId(builder, StreamingSourceTargetEntityId);
		AddNullMask(builder, NullMask);
		AddIsNoRenderStreaming(builder, IsNoRenderStreaming);
		return EndIStreamingSourceConfig(builder);
	}

	public static void StartIStreamingSourceConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddStreamingSourceTargetEntityId(FlatBufferBuilder builder, int streamingSourceTargetEntityId)
	{
		builder.AddInt(0, streamingSourceTargetEntityId, 0);
	}

	public static void AddIsNoRenderStreaming(FlatBufferBuilder builder, bool isNoRenderStreaming)
	{
		builder.AddBool(1, isNoRenderStreaming, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IStreamingSourceConfig> EndIStreamingSourceConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStreamingSourceConfig>(builder.EndTable());
	}

	public IStreamingSourceConfigT UnPack()
	{
		IStreamingSourceConfigT streamingSourceConfigT = new IStreamingSourceConfigT();
		UnPackTo(streamingSourceConfigT);
		return streamingSourceConfigT;
	}

	public void UnPackTo(IStreamingSourceConfigT _o)
	{
		_o.StreamingSourceTargetEntityId = StreamingSourceTargetEntityId;
		_o.IsNoRenderStreaming = IsNoRenderStreaming;
		_o.NullMask = NullMask;
	}

	public static Offset<IStreamingSourceConfig> Pack(FlatBufferBuilder builder, IStreamingSourceConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStreamingSourceConfig(builder, _o.StreamingSourceTargetEntityId, _o.IsNoRenderStreaming, _o.NullMask);
	}
}
