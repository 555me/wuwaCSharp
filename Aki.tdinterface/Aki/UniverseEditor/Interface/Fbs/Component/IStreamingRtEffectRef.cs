using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStreamingRtEffectRef : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ActorRefKey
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStreamingRtEffectRef GetRootAsIStreamingRtEffectRef(ByteBuffer _bb)
	{
		return GetRootAsIStreamingRtEffectRef(_bb, default);
	}

	public static IStreamingRtEffectRef GetRootAsIStreamingRtEffectRef(ByteBuffer _bb, IStreamingRtEffectRef obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStreamingRtEffectRef __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActorRefKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetActorRefKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IStreamingRtEffectRef> CreateIStreamingRtEffectRef(FlatBufferBuilder builder, StringOffset ActorRefKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddActorRefKey(builder, ActorRefKeyOffset);
		return EndIStreamingRtEffectRef(builder);
	}

	public static void StartIStreamingRtEffectRef(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddActorRefKey(FlatBufferBuilder builder, StringOffset actorRefKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, actorRefKeyOffset.Value, 0);
	}

	public static Offset<IStreamingRtEffectRef> EndIStreamingRtEffectRef(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStreamingRtEffectRef>(builder.EndTable());
	}

	public IStreamingRtEffectRefT UnPack()
	{
		IStreamingRtEffectRefT streamingRtEffectRefT = new IStreamingRtEffectRefT();
		UnPackTo(streamingRtEffectRefT);
		return streamingRtEffectRefT;
	}

	public void UnPackTo(IStreamingRtEffectRefT _o)
	{
		_o.ActorRefKey = ActorRefKey;
	}

	public static Offset<IStreamingRtEffectRef> Pack(FlatBufferBuilder builder, IStreamingRtEffectRefT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset actorRefKeyOffset = ((_o.ActorRefKey == null) ? default(StringOffset) : builder.CreateString(_o.ActorRefKey));
		return CreateIStreamingRtEffectRef(builder, actorRefKeyOffset);
	}
}
