using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStreamingSourceTriggerPointComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int Radius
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

	public TStreamingSourceConfig StreamingSourceType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TStreamingSourceConfig.NONE;
			}
			return (TStreamingSourceConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IStreamingSourceTriggerPointComponent GetRootAsIStreamingSourceTriggerPointComponent(ByteBuffer _bb)
	{
		return GetRootAsIStreamingSourceTriggerPointComponent(_bb, default);
	}

	public static IStreamingSourceTriggerPointComponent GetRootAsIStreamingSourceTriggerPointComponent(ByteBuffer _bb, IStreamingSourceTriggerPointComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStreamingSourceTriggerPointComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StreamingSource<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConditionalStreamingSource StreamingSourceAsIConditionalStreamingSource()
	{
		return this.StreamingSource<IConditionalStreamingSource>().Value;
	}

	public IFixedStreamingSource StreamingSourceAsIFixedStreamingSource()
	{
		return this.StreamingSource<IFixedStreamingSource>().Value;
	}

	public static Offset<IStreamingSourceTriggerPointComponent> CreateIStreamingSourceTriggerPointComponent(FlatBufferBuilder builder, bool Disabled = false, int Radius = 0, TStreamingSourceConfig StreamingSource_type = TStreamingSourceConfig.NONE, int StreamingSourceOffset = 0, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddStreamingSource(builder, StreamingSourceOffset);
		AddRadius(builder, Radius);
		AddNullMask(builder, NullMask);
		AddStreamingSourceType(builder, StreamingSource_type);
		AddDisabled(builder, Disabled);
		return EndIStreamingSourceTriggerPointComponent(builder);
	}

	public static void StartIStreamingSourceTriggerPointComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRadius(FlatBufferBuilder builder, int radius)
	{
		builder.AddInt(1, radius, 0);
	}

	public static void AddStreamingSourceType(FlatBufferBuilder builder, TStreamingSourceConfig streamingSourceType)
	{
		builder.AddByte(2, (byte)streamingSourceType, (byte)0);
	}

	public static void AddStreamingSource(FlatBufferBuilder builder, int streamingSourceOffset)
	{
		builder.AddOffset(3, streamingSourceOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IStreamingSourceTriggerPointComponent> EndIStreamingSourceTriggerPointComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStreamingSourceTriggerPointComponent>(builder.EndTable());
	}

	public IStreamingSourceTriggerPointComponentT UnPack()
	{
		IStreamingSourceTriggerPointComponentT streamingSourceTriggerPointComponentT = new IStreamingSourceTriggerPointComponentT();
		UnPackTo(streamingSourceTriggerPointComponentT);
		return streamingSourceTriggerPointComponentT;
	}

	public void UnPackTo(IStreamingSourceTriggerPointComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Radius = Radius;
		_o.StreamingSource = new TStreamingSourceConfigUnion();
		_o.StreamingSource.Type = StreamingSourceType;
		switch (StreamingSourceType)
		{
		case TStreamingSourceConfig.IConditionalStreamingSource:
			_o.StreamingSource.Value = (this.StreamingSource<IConditionalStreamingSource>().HasValue ? this.StreamingSource<IConditionalStreamingSource>().Value.UnPack() : null);
			break;
		case TStreamingSourceConfig.IFixedStreamingSource:
			_o.StreamingSource.Value = (this.StreamingSource<IFixedStreamingSource>().HasValue ? this.StreamingSource<IFixedStreamingSource>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IStreamingSourceTriggerPointComponent> Pack(FlatBufferBuilder builder, IStreamingSourceTriggerPointComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TStreamingSourceConfig streamingSource_type = ((_o.StreamingSource != null) ? _o.StreamingSource.Type : TStreamingSourceConfig.NONE);
		int streamingSourceOffset = ((_o.StreamingSource != null) ? TStreamingSourceConfigUnion.Pack(builder, _o.StreamingSource) : 0);
		return CreateIStreamingSourceTriggerPointComponent(builder, _o.Disabled, _o.Radius, streamingSource_type, streamingSourceOffset, _o.NullMask);
	}
}
