using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWellStreamingRenderPointConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPortalRenderConfig? TargetConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPortalRenderConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRtSize? RtSize
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IRtSize).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsRenderStreamingPointEntity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string RtRenderRefPosActorKey
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FallbackCubeMapTexturePath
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IWellStreamingRenderPointConfig GetRootAsIWellStreamingRenderPointConfig(ByteBuffer _bb)
	{
		return GetRootAsIWellStreamingRenderPointConfig(_bb, default);
	}

	public static IWellStreamingRenderPointConfig GetRootAsIWellStreamingRenderPointConfig(ByteBuffer _bb, IWellStreamingRenderPointConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWellStreamingRenderPointConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRtRenderRefPosActorKeyBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRtRenderRefPosActorKeyArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetFallbackCubeMapTexturePathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetFallbackCubeMapTexturePathArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IWellStreamingRenderPointConfig> CreateIWellStreamingRenderPointConfig(FlatBufferBuilder builder, Offset<IPortalRenderConfig> TargetConfigOffset = default(Offset<IPortalRenderConfig>), Offset<IRtSize> RtSizeOffset = default(Offset<IRtSize>), bool IsRenderStreamingPointEntity = false, StringOffset RtRenderRefPosActorKeyOffset = default(StringOffset), StringOffset FallbackCubeMapTexturePathOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddFallbackCubeMapTexturePath(builder, FallbackCubeMapTexturePathOffset);
		AddRtRenderRefPosActorKey(builder, RtRenderRefPosActorKeyOffset);
		AddRtSize(builder, RtSizeOffset);
		AddTargetConfig(builder, TargetConfigOffset);
		AddNullMask(builder, NullMask);
		AddIsRenderStreamingPointEntity(builder, IsRenderStreamingPointEntity);
		return EndIWellStreamingRenderPointConfig(builder);
	}

	public static void StartIWellStreamingRenderPointConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddTargetConfig(FlatBufferBuilder builder, Offset<IPortalRenderConfig> targetConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, targetConfigOffset.Value, 0);
	}

	public static void AddRtSize(FlatBufferBuilder builder, Offset<IRtSize> rtSizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rtSizeOffset.Value, 0);
	}

	public static void AddIsRenderStreamingPointEntity(FlatBufferBuilder builder, bool isRenderStreamingPointEntity)
	{
		builder.AddBool(2, isRenderStreamingPointEntity, false);
	}

	public static void AddRtRenderRefPosActorKey(FlatBufferBuilder builder, StringOffset rtRenderRefPosActorKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rtRenderRefPosActorKeyOffset.Value, 0);
	}

	public static void AddFallbackCubeMapTexturePath(FlatBufferBuilder builder, StringOffset fallbackCubeMapTexturePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, fallbackCubeMapTexturePathOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IWellStreamingRenderPointConfig> EndIWellStreamingRenderPointConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWellStreamingRenderPointConfig>(builder.EndTable());
	}

	public IWellStreamingRenderPointConfigT UnPack()
	{
		IWellStreamingRenderPointConfigT wellStreamingRenderPointConfigT = new IWellStreamingRenderPointConfigT();
		UnPackTo(wellStreamingRenderPointConfigT);
		return wellStreamingRenderPointConfigT;
	}

	public void UnPackTo(IWellStreamingRenderPointConfigT _o)
	{
		_o.TargetConfig = (TargetConfig.HasValue ? TargetConfig.Value.UnPack() : null);
		_o.RtSize = (RtSize.HasValue ? RtSize.Value.UnPack() : null);
		_o.IsRenderStreamingPointEntity = IsRenderStreamingPointEntity;
		_o.RtRenderRefPosActorKey = RtRenderRefPosActorKey;
		_o.FallbackCubeMapTexturePath = FallbackCubeMapTexturePath;
		_o.NullMask = NullMask;
	}

	public static Offset<IWellStreamingRenderPointConfig> Pack(FlatBufferBuilder builder, IWellStreamingRenderPointConfigT _o)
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
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPortalRenderConfig> targetConfigOffset = ((_o.TargetConfig == null) ? default(Offset<IPortalRenderConfig>) : IPortalRenderConfig.Pack(builder, _o.TargetConfig));
		Offset<IRtSize> rtSizeOffset = ((_o.RtSize == null) ? default(Offset<IRtSize>) : IRtSize.Pack(builder, _o.RtSize));
		StringOffset rtRenderRefPosActorKeyOffset = ((_o.RtRenderRefPosActorKey == null) ? default(StringOffset) : builder.CreateString(_o.RtRenderRefPosActorKey));
		StringOffset fallbackCubeMapTexturePathOffset = ((_o.FallbackCubeMapTexturePath == null) ? default(StringOffset) : builder.CreateString(_o.FallbackCubeMapTexturePath));
		return CreateIWellStreamingRenderPointConfig(builder, targetConfigOffset, rtSizeOffset, _o.IsRenderStreamingPointEntity, rtRenderRefPosActorKeyOffset, fallbackCubeMapTexturePathOffset, _o.NullMask);
	}
}
