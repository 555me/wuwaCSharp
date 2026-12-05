using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITuningStand : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETuningStandVisualType VisualType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETuningStandVisualType.Tuning;
			}
			return (ETuningStandVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BubbleConfigLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string GuidancePath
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

	public string MusicScorePath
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

	public string NoteSequence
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

	public string CompleteMusic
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

	public ITuningStandGridBoard? BoardConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ITuningStandGridBoard).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ITuningStand GetRootAsITuningStand(ByteBuffer _bb)
	{
		return GetRootAsITuningStand(_bb, default);
	}

	public static ITuningStand GetRootAsITuningStand(ByteBuffer _bb, ITuningStand obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITuningStand __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITuningStandBubbleConfig? BubbleConfig(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ITuningStandBubbleConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetGuidancePathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetGuidancePathArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetMusicScorePathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetMusicScorePathArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetNoteSequenceBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetNoteSequenceArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetCompleteMusicBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetCompleteMusicArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<ITuningStand> CreateITuningStand(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, ETuningStandVisualType VisualType = ETuningStandVisualType.Tuning, VectorOffset BubbleConfigOffset = default(VectorOffset), StringOffset GuidancePathOffset = default(StringOffset), StringOffset MusicScorePathOffset = default(StringOffset), StringOffset NoteSequenceOffset = default(StringOffset), StringOffset CompleteMusicOffset = default(StringOffset), Offset<ITuningStandGridBoard> BoardConfigOffset = default(Offset<ITuningStandGridBoard>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddBoardConfig(builder, BoardConfigOffset);
		AddCompleteMusic(builder, CompleteMusicOffset);
		AddNoteSequence(builder, NoteSequenceOffset);
		AddMusicScorePath(builder, MusicScorePathOffset);
		AddGuidancePath(builder, GuidancePathOffset);
		AddBubbleConfig(builder, BubbleConfigOffset);
		AddNullMask(builder, NullMask);
		AddVisualType(builder, VisualType);
		AddType(builder, Type);
		return EndITuningStand(builder);
	}

	public static void StartITuningStand(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVisualType(FlatBufferBuilder builder, ETuningStandVisualType visualType)
	{
		builder.AddByte(1, (byte)visualType, (byte)0);
	}

	public static void AddBubbleConfig(FlatBufferBuilder builder, VectorOffset bubbleConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, bubbleConfigOffset.Value, 0);
	}

	public static VectorOffset CreateBubbleConfigVector(FlatBufferBuilder builder, Offset<ITuningStandBubbleConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBubbleConfigVectorBlock(FlatBufferBuilder builder, Offset<ITuningStandBubbleConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITuningStandBubbleConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBubbleConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITuningStandBubbleConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITuningStandBubbleConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBubbleConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITuningStandBubbleConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBubbleConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddGuidancePath(FlatBufferBuilder builder, StringOffset guidancePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, guidancePathOffset.Value, 0);
	}

	public static void AddMusicScorePath(FlatBufferBuilder builder, StringOffset musicScorePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, musicScorePathOffset.Value, 0);
	}

	public static void AddNoteSequence(FlatBufferBuilder builder, StringOffset noteSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, noteSequenceOffset.Value, 0);
	}

	public static void AddCompleteMusic(FlatBufferBuilder builder, StringOffset completeMusicOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, completeMusicOffset.Value, 0);
	}

	public static void AddBoardConfig(FlatBufferBuilder builder, Offset<ITuningStandGridBoard> boardConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, boardConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ITuningStand> EndITuningStand(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITuningStand>(builder.EndTable());
	}

	public ITuningStandT UnPack()
	{
		ITuningStandT tuningStandT = new ITuningStandT();
		UnPackTo(tuningStandT);
		return tuningStandT;
	}

	public void UnPackTo(ITuningStandT _o)
	{
		_o.Type = Type;
		_o.VisualType = VisualType;
		_o.BubbleConfig = new List<ITuningStandBubbleConfigT>();
		for (int i = 0; i < BubbleConfigLength; i++)
		{
			_o.BubbleConfig.Add(BubbleConfig(i).HasValue ? BubbleConfig(i).Value.UnPack() : null);
		}
		_o.GuidancePath = GuidancePath;
		_o.MusicScorePath = MusicScorePath;
		_o.NoteSequence = NoteSequence;
		_o.CompleteMusic = CompleteMusic;
		_o.BoardConfig = (BoardConfig.HasValue ? BoardConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITuningStand> Pack(FlatBufferBuilder builder, ITuningStandT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset bubbleConfigOffset = default;
		if (_o.BubbleConfig != null)
		{
			Offset<ITuningStandBubbleConfig>[] array = new Offset<ITuningStandBubbleConfig>[_o.BubbleConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITuningStandBubbleConfig.Pack(builder, _o.BubbleConfig[i]);
			}
			bubbleConfigOffset = CreateBubbleConfigVector(builder, array);
		}
		StringOffset guidancePathOffset = ((_o.GuidancePath == null) ? default(StringOffset) : builder.CreateString(_o.GuidancePath));
		StringOffset musicScorePathOffset = ((_o.MusicScorePath == null) ? default(StringOffset) : builder.CreateString(_o.MusicScorePath));
		StringOffset noteSequenceOffset = ((_o.NoteSequence == null) ? default(StringOffset) : builder.CreateString(_o.NoteSequence));
		StringOffset completeMusicOffset = ((_o.CompleteMusic == null) ? default(StringOffset) : builder.CreateString(_o.CompleteMusic));
		Offset<ITuningStandGridBoard> boardConfigOffset = ((_o.BoardConfig == null) ? default(Offset<ITuningStandGridBoard>) : ITuningStandGridBoard.Pack(builder, _o.BoardConfig));
		return CreateITuningStand(builder, _o.Type, _o.VisualType, bubbleConfigOffset, guidancePathOffset, musicScorePathOffset, noteSequenceOffset, completeMusicOffset, boardConfigOffset, _o.NullMask);
	}
}
