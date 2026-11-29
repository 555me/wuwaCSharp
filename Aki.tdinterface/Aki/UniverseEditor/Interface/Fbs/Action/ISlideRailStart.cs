using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlideRailStart : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RailEntityId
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

	public string SlidePerformDaPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ISlideRailFollowConfig? SlideRailFollowConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISlideRailFollowConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISlideRailRTPCParams? RTPCParams
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISlideRailRTPCParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISlideRailStart GetRootAsISlideRailStart(ByteBuffer _bb)
	{
		return GetRootAsISlideRailStart(_bb, default);
	}

	public static ISlideRailStart GetRootAsISlideRailStart(ByteBuffer _bb, ISlideRailStart obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlideRailStart __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSlidePerformDaPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSlidePerformDaPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISlideRailStart> CreateISlideRailStart(FlatBufferBuilder builder, int RailEntityId = 0, StringOffset SlidePerformDaPathOffset = default(StringOffset), Offset<ISlideRailFollowConfig> SlideRailFollowConfigOffset = default(Offset<ISlideRailFollowConfig>), Offset<ISlideRailRTPCParams> RTPCParamsOffset = default(Offset<ISlideRailRTPCParams>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddRTPCParams(builder, RTPCParamsOffset);
		AddSlideRailFollowConfig(builder, SlideRailFollowConfigOffset);
		AddSlidePerformDaPath(builder, SlidePerformDaPathOffset);
		AddRailEntityId(builder, RailEntityId);
		return EndISlideRailStart(builder);
	}

	public static void StartISlideRailStart(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRailEntityId(FlatBufferBuilder builder, int railEntityId)
	{
		builder.AddInt(0, railEntityId, 0);
	}

	public static void AddSlidePerformDaPath(FlatBufferBuilder builder, StringOffset slidePerformDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, slidePerformDaPathOffset.Value, 0);
	}

	public static void AddSlideRailFollowConfig(FlatBufferBuilder builder, Offset<ISlideRailFollowConfig> slideRailFollowConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, slideRailFollowConfigOffset.Value, 0);
	}

	public static void AddRTPCParams(FlatBufferBuilder builder, Offset<ISlideRailRTPCParams> rTPCParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rTPCParamsOffset.Value, 0);
	}

	public static Offset<ISlideRailStart> EndISlideRailStart(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlideRailStart>(builder.EndTable());
	}

	public ISlideRailStartT UnPack()
	{
		ISlideRailStartT slideRailStartT = new ISlideRailStartT();
		UnPackTo(slideRailStartT);
		return slideRailStartT;
	}

	public void UnPackTo(ISlideRailStartT _o)
	{
		_o.RailEntityId = RailEntityId;
		_o.SlidePerformDaPath = SlidePerformDaPath;
		_o.SlideRailFollowConfig = (SlideRailFollowConfig.HasValue ? SlideRailFollowConfig.Value.UnPack() : null);
		_o.RTPCParams = (RTPCParams.HasValue ? RTPCParams.Value.UnPack() : null);
	}

	public static Offset<ISlideRailStart> Pack(FlatBufferBuilder builder, ISlideRailStartT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset slidePerformDaPathOffset = ((_o.SlidePerformDaPath == null) ? default(StringOffset) : builder.CreateString(_o.SlidePerformDaPath));
		Offset<ISlideRailFollowConfig> slideRailFollowConfigOffset = ((_o.SlideRailFollowConfig == null) ? default(Offset<ISlideRailFollowConfig>) : ISlideRailFollowConfig.Pack(builder, _o.SlideRailFollowConfig));
		Offset<ISlideRailRTPCParams> rTPCParamsOffset = ((_o.RTPCParams == null) ? default(Offset<ISlideRailRTPCParams>) : ISlideRailRTPCParams.Pack(builder, _o.RTPCParams));
		return CreateISlideRailStart(builder, _o.RailEntityId, slidePerformDaPathOffset, slideRailFollowConfigOffset, rTPCParamsOffset);
	}
}
