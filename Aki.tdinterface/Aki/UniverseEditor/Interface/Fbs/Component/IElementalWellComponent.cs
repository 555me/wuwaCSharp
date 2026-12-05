using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalWellComponent : IFlatbufferObject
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

	public EElementalWellEntryType WellType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EElementalWellEntryType.Entry;
			}
			return (EElementalWellEntryType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IWellStreamingRenderConfig? StreamingRenderConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IWellStreamingRenderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IStreamingWaitConfig? StreamWaitConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IStreamingWaitConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string StreamingFinishedToState
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LeaveRangeToState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabBindPointKey
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IElementalWellComponent GetRootAsIElementalWellComponent(ByteBuffer _bb)
	{
		return GetRootAsIElementalWellComponent(_bb, default);
	}

	public static IElementalWellComponent GetRootAsIElementalWellComponent(ByteBuffer _bb, IElementalWellComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalWellComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStreamingFinishedToStateBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetStreamingFinishedToStateArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetLeaveRangeToStateBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetLeaveRangeToStateArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetPrefabBindPointKeyBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetPrefabBindPointKeyArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<IElementalWellComponent> CreateIElementalWellComponent(FlatBufferBuilder builder, bool Disabled = false, EElementalWellEntryType WellType = EElementalWellEntryType.Entry, Offset<IWellStreamingRenderConfig> StreamingRenderConfigOffset = default(Offset<IWellStreamingRenderConfig>), Offset<IStreamingWaitConfig> StreamWaitConfigOffset = default(Offset<IStreamingWaitConfig>), StringOffset StreamingFinishedToStateOffset = default(StringOffset), StringOffset LeaveRangeToStateOffset = default(StringOffset), StringOffset PrefabBindPointKeyOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddPrefabBindPointKey(builder, PrefabBindPointKeyOffset);
		AddLeaveRangeToState(builder, LeaveRangeToStateOffset);
		AddStreamingFinishedToState(builder, StreamingFinishedToStateOffset);
		AddStreamWaitConfig(builder, StreamWaitConfigOffset);
		AddStreamingRenderConfig(builder, StreamingRenderConfigOffset);
		AddNullMask(builder, NullMask);
		AddWellType(builder, WellType);
		AddDisabled(builder, Disabled);
		return EndIElementalWellComponent(builder);
	}

	public static void StartIElementalWellComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddWellType(FlatBufferBuilder builder, EElementalWellEntryType wellType)
	{
		builder.AddByte(1, (byte)wellType, (byte)0);
	}

	public static void AddStreamingRenderConfig(FlatBufferBuilder builder, Offset<IWellStreamingRenderConfig> streamingRenderConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, streamingRenderConfigOffset.Value, 0);
	}

	public static void AddStreamWaitConfig(FlatBufferBuilder builder, Offset<IStreamingWaitConfig> streamWaitConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, streamWaitConfigOffset.Value, 0);
	}

	public static void AddStreamingFinishedToState(FlatBufferBuilder builder, StringOffset streamingFinishedToStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, streamingFinishedToStateOffset.Value, 0);
	}

	public static void AddLeaveRangeToState(FlatBufferBuilder builder, StringOffset leaveRangeToStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, leaveRangeToStateOffset.Value, 0);
	}

	public static void AddPrefabBindPointKey(FlatBufferBuilder builder, StringOffset prefabBindPointKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, prefabBindPointKeyOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IElementalWellComponent> EndIElementalWellComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalWellComponent>(builder.EndTable());
	}

	public IElementalWellComponentT UnPack()
	{
		IElementalWellComponentT elementalWellComponentT = new IElementalWellComponentT();
		UnPackTo(elementalWellComponentT);
		return elementalWellComponentT;
	}

	public void UnPackTo(IElementalWellComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.WellType = WellType;
		_o.StreamingRenderConfig = (StreamingRenderConfig.HasValue ? StreamingRenderConfig.Value.UnPack() : null);
		_o.StreamWaitConfig = (StreamWaitConfig.HasValue ? StreamWaitConfig.Value.UnPack() : null);
		_o.StreamingFinishedToState = StreamingFinishedToState;
		_o.LeaveRangeToState = LeaveRangeToState;
		_o.PrefabBindPointKey = PrefabBindPointKey;
		_o.NullMask = NullMask;
	}

	public static Offset<IElementalWellComponent> Pack(FlatBufferBuilder builder, IElementalWellComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IWellStreamingRenderConfig> streamingRenderConfigOffset = ((_o.StreamingRenderConfig == null) ? default(Offset<IWellStreamingRenderConfig>) : IWellStreamingRenderConfig.Pack(builder, _o.StreamingRenderConfig));
		Offset<IStreamingWaitConfig> streamWaitConfigOffset = ((_o.StreamWaitConfig == null) ? default(Offset<IStreamingWaitConfig>) : IStreamingWaitConfig.Pack(builder, _o.StreamWaitConfig));
		StringOffset streamingFinishedToStateOffset = ((_o.StreamingFinishedToState == null) ? default(StringOffset) : builder.CreateString(_o.StreamingFinishedToState));
		StringOffset leaveRangeToStateOffset = ((_o.LeaveRangeToState == null) ? default(StringOffset) : builder.CreateString(_o.LeaveRangeToState));
		StringOffset prefabBindPointKeyOffset = ((_o.PrefabBindPointKey == null) ? default(StringOffset) : builder.CreateString(_o.PrefabBindPointKey));
		return CreateIElementalWellComponent(builder, _o.Disabled, _o.WellType, streamingRenderConfigOffset, streamWaitConfigOffset, streamingFinishedToStateOffset, leaveRangeToStateOffset, prefabBindPointKeyOffset, _o.NullMask);
	}
}
