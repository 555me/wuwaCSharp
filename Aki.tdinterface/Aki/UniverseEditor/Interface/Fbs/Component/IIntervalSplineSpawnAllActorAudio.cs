using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IIntervalSplineSpawnAllActorAudio : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EIntervalSplineSpawnAudioConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
			}
			return (EIntervalSplineSpawnAudioConfigType)__p.bb.Get(num + __p.bb_pos);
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

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IIntervalSplineSpawnAllActorAudio GetRootAsIIntervalSplineSpawnAllActorAudio(ByteBuffer _bb)
	{
		return GetRootAsIIntervalSplineSpawnAllActorAudio(_bb, default);
	}

	public static IIntervalSplineSpawnAllActorAudio GetRootAsIIntervalSplineSpawnAllActorAudio(ByteBuffer _bb, IIntervalSplineSpawnAllActorAudio obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIntervalSplineSpawnAllActorAudio __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAkEventBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetAkEventArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IIntervalSplineSpawnAllActorAudio> CreateIIntervalSplineSpawnAllActorAudio(FlatBufferBuilder builder, EIntervalSplineSpawnAudioConfigType Type = EIntervalSplineSpawnAudioConfigType.AllActorAddAudio, StringOffset AkEventOffset = default(StringOffset), Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOffset(builder, OffsetOffset);
		AddAkEvent(builder, AkEventOffset);
		AddType(builder, Type);
		return EndIIntervalSplineSpawnAllActorAudio(builder);
	}

	public static void StartIIntervalSplineSpawnAllActorAudio(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EIntervalSplineSpawnAudioConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAkEvent(FlatBufferBuilder builder, StringOffset akEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, akEventOffset.Value, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, offsetOffset.Value, 0);
	}

	public static Offset<IIntervalSplineSpawnAllActorAudio> EndIIntervalSplineSpawnAllActorAudio(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IIntervalSplineSpawnAllActorAudio>(builder.EndTable());
	}

	public IIntervalSplineSpawnAllActorAudioT UnPack()
	{
		IIntervalSplineSpawnAllActorAudioT intervalSplineSpawnAllActorAudioT = new IIntervalSplineSpawnAllActorAudioT();
		UnPackTo(intervalSplineSpawnAllActorAudioT);
		return intervalSplineSpawnAllActorAudioT;
	}

	public void UnPackTo(IIntervalSplineSpawnAllActorAudioT _o)
	{
		_o.Type = Type;
		_o.AkEvent = AkEvent;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
	}

	public static Offset<IIntervalSplineSpawnAllActorAudio> Pack(FlatBufferBuilder builder, IIntervalSplineSpawnAllActorAudioT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset akEventOffset = ((_o.AkEvent == null) ? default(StringOffset) : builder.CreateString(_o.AkEvent));
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		return CreateIIntervalSplineSpawnAllActorAudio(builder, _o.Type, akEventOffset, offsetOffset);
	}
}
