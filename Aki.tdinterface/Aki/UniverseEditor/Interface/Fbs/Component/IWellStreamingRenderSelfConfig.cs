using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWellStreamingRenderSelfConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string RtActorRefKey
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FallbackCubeMapKey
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWellStreamingRenderSelfConfig GetRootAsIWellStreamingRenderSelfConfig(ByteBuffer _bb)
	{
		return GetRootAsIWellStreamingRenderSelfConfig(_bb, default);
	}

	public static IWellStreamingRenderSelfConfig GetRootAsIWellStreamingRenderSelfConfig(ByteBuffer _bb, IWellStreamingRenderSelfConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWellStreamingRenderSelfConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRtActorRefKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetRtActorRefKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetFallbackCubeMapKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetFallbackCubeMapKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IWellStreamingRenderSelfConfig> CreateIWellStreamingRenderSelfConfig(FlatBufferBuilder builder, StringOffset RtActorRefKeyOffset = default(StringOffset), StringOffset FallbackCubeMapKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFallbackCubeMapKey(builder, FallbackCubeMapKeyOffset);
		AddRtActorRefKey(builder, RtActorRefKeyOffset);
		return EndIWellStreamingRenderSelfConfig(builder);
	}

	public static void StartIWellStreamingRenderSelfConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRtActorRefKey(FlatBufferBuilder builder, StringOffset rtActorRefKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, rtActorRefKeyOffset.Value, 0);
	}

	public static void AddFallbackCubeMapKey(FlatBufferBuilder builder, StringOffset fallbackCubeMapKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, fallbackCubeMapKeyOffset.Value, 0);
	}

	public static Offset<IWellStreamingRenderSelfConfig> EndIWellStreamingRenderSelfConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWellStreamingRenderSelfConfig>(builder.EndTable());
	}

	public IWellStreamingRenderSelfConfigT UnPack()
	{
		IWellStreamingRenderSelfConfigT wellStreamingRenderSelfConfigT = new IWellStreamingRenderSelfConfigT();
		UnPackTo(wellStreamingRenderSelfConfigT);
		return wellStreamingRenderSelfConfigT;
	}

	public void UnPackTo(IWellStreamingRenderSelfConfigT _o)
	{
		_o.RtActorRefKey = RtActorRefKey;
		_o.FallbackCubeMapKey = FallbackCubeMapKey;
	}

	public static Offset<IWellStreamingRenderSelfConfig> Pack(FlatBufferBuilder builder, IWellStreamingRenderSelfConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset rtActorRefKeyOffset = ((_o.RtActorRefKey == null) ? default(StringOffset) : builder.CreateString(_o.RtActorRefKey));
		StringOffset fallbackCubeMapKeyOffset = ((_o.FallbackCubeMapKey == null) ? default(StringOffset) : builder.CreateString(_o.FallbackCubeMapKey));
		return CreateIWellStreamingRenderSelfConfig(builder, rtActorRefKeyOffset, fallbackCubeMapKeyOffset);
	}
}
