using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAudioEventConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CollectAkEvent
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

	public static IAudioEventConfig GetRootAsIAudioEventConfig(ByteBuffer _bb)
	{
		return GetRootAsIAudioEventConfig(_bb, default);
	}

	public static IAudioEventConfig GetRootAsIAudioEventConfig(ByteBuffer _bb, IAudioEventConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAudioEventConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCollectAkEventBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCollectAkEventArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IAudioEventConfig> CreateIAudioEventConfig(FlatBufferBuilder builder, StringOffset CollectAkEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddCollectAkEvent(builder, CollectAkEventOffset);
		return EndIAudioEventConfig(builder);
	}

	public static void StartIAudioEventConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddCollectAkEvent(FlatBufferBuilder builder, StringOffset collectAkEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, collectAkEventOffset.Value, 0);
	}

	public static Offset<IAudioEventConfig> EndIAudioEventConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAudioEventConfig>(builder.EndTable());
	}

	public IAudioEventConfigT UnPack()
	{
		IAudioEventConfigT audioEventConfigT = new IAudioEventConfigT();
		UnPackTo(audioEventConfigT);
		return audioEventConfigT;
	}

	public void UnPackTo(IAudioEventConfigT _o)
	{
		_o.CollectAkEvent = CollectAkEvent;
	}

	public static Offset<IAudioEventConfig> Pack(FlatBufferBuilder builder, IAudioEventConfigT _o)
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
		StringOffset collectAkEventOffset = ((_o.CollectAkEvent == null) ? default(StringOffset) : builder.CreateString(_o.CollectAkEvent));
		return CreateIAudioEventConfig(builder, collectAkEventOffset);
	}
}
