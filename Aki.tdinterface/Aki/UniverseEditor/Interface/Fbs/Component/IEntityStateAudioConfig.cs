using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityStateAudioConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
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

	public string AkEvent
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

	public string LeaveAkEvent
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IAudioFade? AudioFade
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IAudioFade).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsBanVehicleRadio
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IEntityStateAudioConfig GetRootAsIEntityStateAudioConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityStateAudioConfig(_bb, default);
	}

	public static IEntityStateAudioConfig GetRootAsIEntityStateAudioConfig(ByteBuffer _bb, IEntityStateAudioConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityStateAudioConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetAkEventBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAkEventArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetLeaveAkEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetLeaveAkEventArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IEntityStateAudioConfig> CreateIEntityStateAudioConfig(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), StringOffset AkEventOffset = default(StringOffset), StringOffset LeaveAkEventOffset = default(StringOffset), Offset<IAudioFade> AudioFadeOffset = default(Offset<IAudioFade>), bool IsBanVehicleRadio = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddAudioFade(builder, AudioFadeOffset);
		AddLeaveAkEvent(builder, LeaveAkEventOffset);
		AddAkEvent(builder, AkEventOffset);
		AddState(builder, StateOffset);
		AddNullMask(builder, NullMask);
		AddIsBanVehicleRadio(builder, IsBanVehicleRadio);
		return EndIEntityStateAudioConfig(builder);
	}

	public static void StartIEntityStateAudioConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddAkEvent(FlatBufferBuilder builder, StringOffset akEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, akEventOffset.Value, 0);
	}

	public static void AddLeaveAkEvent(FlatBufferBuilder builder, StringOffset leaveAkEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, leaveAkEventOffset.Value, 0);
	}

	public static void AddAudioFade(FlatBufferBuilder builder, Offset<IAudioFade> audioFadeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, audioFadeOffset.Value, 0);
	}

	public static void AddIsBanVehicleRadio(FlatBufferBuilder builder, bool isBanVehicleRadio)
	{
		builder.AddBool(4, isBanVehicleRadio, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IEntityStateAudioConfig> EndIEntityStateAudioConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityStateAudioConfig>(builder.EndTable());
	}

	public IEntityStateAudioConfigT UnPack()
	{
		IEntityStateAudioConfigT entityStateAudioConfigT = new IEntityStateAudioConfigT();
		UnPackTo(entityStateAudioConfigT);
		return entityStateAudioConfigT;
	}

	public void UnPackTo(IEntityStateAudioConfigT _o)
	{
		_o.State = State;
		_o.AkEvent = AkEvent;
		_o.LeaveAkEvent = LeaveAkEvent;
		_o.AudioFade = (AudioFade.HasValue ? AudioFade.Value.UnPack() : null);
		_o.IsBanVehicleRadio = IsBanVehicleRadio;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityStateAudioConfig> Pack(FlatBufferBuilder builder, IEntityStateAudioConfigT _o)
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
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		StringOffset akEventOffset = ((_o.AkEvent == null) ? default(StringOffset) : builder.CreateString(_o.AkEvent));
		StringOffset leaveAkEventOffset = ((_o.LeaveAkEvent == null) ? default(StringOffset) : builder.CreateString(_o.LeaveAkEvent));
		Offset<IAudioFade> audioFadeOffset = ((_o.AudioFade == null) ? default(Offset<IAudioFade>) : IAudioFade.Pack(builder, _o.AudioFade));
		return CreateIEntityStateAudioConfig(builder, stateOffset, akEventOffset, leaveAkEventOffset, audioFadeOffset, _o.IsBanVehicleRadio, _o.NullMask);
	}
}
