using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckFlForestMusicBeats : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMusicEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMusicEventType.HcMusicBattle;
			}
			return (EMusicEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string BeatType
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

	public static ICheckFlForestMusicBeats GetRootAsICheckFlForestMusicBeats(ByteBuffer _bb)
	{
		return GetRootAsICheckFlForestMusicBeats(_bb, default);
	}

	public static ICheckFlForestMusicBeats GetRootAsICheckFlForestMusicBeats(ByteBuffer _bb, ICheckFlForestMusicBeats obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFlForestMusicBeats __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBeatTypeBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetBeatTypeArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICheckFlForestMusicBeats> CreateICheckFlForestMusicBeats(FlatBufferBuilder builder, EMusicEventType Type = EMusicEventType.HcMusicBattle, StringOffset BeatTypeOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBeatType(builder, BeatTypeOffset);
		AddType(builder, Type);
		return EndICheckFlForestMusicBeats(builder);
	}

	public static void StartICheckFlForestMusicBeats(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EMusicEventType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBeatType(FlatBufferBuilder builder, StringOffset beatTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, beatTypeOffset.Value, 0);
	}

	public static Offset<ICheckFlForestMusicBeats> EndICheckFlForestMusicBeats(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckFlForestMusicBeats>(builder.EndTable());
	}

	public ICheckFlForestMusicBeatsT UnPack()
	{
		ICheckFlForestMusicBeatsT checkFlForestMusicBeatsT = new ICheckFlForestMusicBeatsT();
		UnPackTo(checkFlForestMusicBeatsT);
		return checkFlForestMusicBeatsT;
	}

	public void UnPackTo(ICheckFlForestMusicBeatsT _o)
	{
		_o.Type = Type;
		_o.BeatType = BeatType;
	}

	public static Offset<ICheckFlForestMusicBeats> Pack(FlatBufferBuilder builder, ICheckFlForestMusicBeatsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset beatTypeOffset = ((_o.BeatType == null) ? default(StringOffset) : builder.CreateString(_o.BeatType));
		return CreateICheckFlForestMusicBeats(builder, _o.Type, beatTypeOffset);
	}
}
