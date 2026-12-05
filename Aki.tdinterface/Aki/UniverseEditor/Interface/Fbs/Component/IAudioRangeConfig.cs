using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAudioRangeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string LeaveAkEvent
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

	public static IAudioRangeConfig GetRootAsIAudioRangeConfig(ByteBuffer _bb)
	{
		return GetRootAsIAudioRangeConfig(_bb, default);
	}

	public static IAudioRangeConfig GetRootAsIAudioRangeConfig(ByteBuffer _bb, IAudioRangeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAudioRangeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLeaveAkEventBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLeaveAkEventArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IAudioRangeConfig> CreateIAudioRangeConfig(FlatBufferBuilder builder, StringOffset LeaveAkEventOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddLeaveAkEvent(builder, LeaveAkEventOffset);
		return EndIAudioRangeConfig(builder);
	}

	public static void StartIAudioRangeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddLeaveAkEvent(FlatBufferBuilder builder, StringOffset leaveAkEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, leaveAkEventOffset.Value, 0);
	}

	public static Offset<IAudioRangeConfig> EndIAudioRangeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAudioRangeConfig>(builder.EndTable());
	}

	public IAudioRangeConfigT UnPack()
	{
		IAudioRangeConfigT audioRangeConfigT = new IAudioRangeConfigT();
		UnPackTo(audioRangeConfigT);
		return audioRangeConfigT;
	}

	public void UnPackTo(IAudioRangeConfigT _o)
	{
		_o.LeaveAkEvent = LeaveAkEvent;
	}

	public static Offset<IAudioRangeConfig> Pack(FlatBufferBuilder builder, IAudioRangeConfigT _o)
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
		StringOffset leaveAkEventOffset = ((_o.LeaveAkEvent == null) ? default(StringOffset) : builder.CreateString(_o.LeaveAkEvent));
		return CreateIAudioRangeConfig(builder, leaveAkEventOffset);
	}
}
