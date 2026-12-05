using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAstrologyTextUiConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETextUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETextUiType.Astrology;
			}
			return (ETextUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string InitTipText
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

	public string ProgressTipText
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

	public string SkipText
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

	public string FinishText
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

	public int InitDialoguesLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SkipConfirmBoxId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string LoopAudioEvent
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IAstrologyTextUiConfig GetRootAsIAstrologyTextUiConfig(ByteBuffer _bb)
	{
		return GetRootAsIAstrologyTextUiConfig(_bb, default);
	}

	public static IAstrologyTextUiConfig GetRootAsIAstrologyTextUiConfig(ByteBuffer _bb, IAstrologyTextUiConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAstrologyTextUiConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetInitTipTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetInitTipTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetProgressTipTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetProgressTipTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetSkipTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSkipTextArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetFinishTextBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetFinishTextArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public string InitDialogues(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetLoopAudioEventBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetLoopAudioEventArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<IAstrologyTextUiConfig> CreateIAstrologyTextUiConfig(FlatBufferBuilder builder, ETextUiType Type = ETextUiType.Astrology, StringOffset InitTipTextOffset = default(StringOffset), StringOffset ProgressTipTextOffset = default(StringOffset), StringOffset SkipTextOffset = default(StringOffset), StringOffset FinishTextOffset = default(StringOffset), VectorOffset InitDialoguesOffset = default(VectorOffset), int SkipConfirmBoxId = 0, StringOffset LoopAudioEventOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddLoopAudioEvent(builder, LoopAudioEventOffset);
		AddSkipConfirmBoxId(builder, SkipConfirmBoxId);
		AddInitDialogues(builder, InitDialoguesOffset);
		AddFinishText(builder, FinishTextOffset);
		AddSkipText(builder, SkipTextOffset);
		AddProgressTipText(builder, ProgressTipTextOffset);
		AddInitTipText(builder, InitTipTextOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIAstrologyTextUiConfig(builder);
	}

	public static void StartIAstrologyTextUiConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, ETextUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInitTipText(FlatBufferBuilder builder, StringOffset initTipTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, initTipTextOffset.Value, 0);
	}

	public static void AddProgressTipText(FlatBufferBuilder builder, StringOffset progressTipTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, progressTipTextOffset.Value, 0);
	}

	public static void AddSkipText(FlatBufferBuilder builder, StringOffset skipTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, skipTextOffset.Value, 0);
	}

	public static void AddFinishText(FlatBufferBuilder builder, StringOffset finishTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, finishTextOffset.Value, 0);
	}

	public static void AddInitDialogues(FlatBufferBuilder builder, VectorOffset initDialoguesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, initDialoguesOffset.Value, 0);
	}

	public static VectorOffset CreateInitDialoguesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitDialoguesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitDialoguesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitDialoguesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitDialoguesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSkipConfirmBoxId(FlatBufferBuilder builder, int skipConfirmBoxId)
	{
		builder.AddInt(6, skipConfirmBoxId, 0);
	}

	public static void AddLoopAudioEvent(FlatBufferBuilder builder, StringOffset loopAudioEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, loopAudioEventOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IAstrologyTextUiConfig> EndIAstrologyTextUiConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAstrologyTextUiConfig>(builder.EndTable());
	}

	public IAstrologyTextUiConfigT UnPack()
	{
		IAstrologyTextUiConfigT astrologyTextUiConfigT = new IAstrologyTextUiConfigT();
		UnPackTo(astrologyTextUiConfigT);
		return astrologyTextUiConfigT;
	}

	public void UnPackTo(IAstrologyTextUiConfigT _o)
	{
		_o.Type = Type;
		_o.InitTipText = InitTipText;
		_o.ProgressTipText = ProgressTipText;
		_o.SkipText = SkipText;
		_o.FinishText = FinishText;
		_o.InitDialogues = new List<string>();
		for (int i = 0; i < InitDialoguesLength; i++)
		{
			_o.InitDialogues.Add(InitDialogues(i));
		}
		_o.SkipConfirmBoxId = SkipConfirmBoxId;
		_o.LoopAudioEvent = LoopAudioEvent;
		_o.NullMask = NullMask;
	}

	public static Offset<IAstrologyTextUiConfig> Pack(FlatBufferBuilder builder, IAstrologyTextUiConfigT _o)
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
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset initTipTextOffset = ((_o.InitTipText == null) ? default(StringOffset) : builder.CreateString(_o.InitTipText));
		StringOffset progressTipTextOffset = ((_o.ProgressTipText == null) ? default(StringOffset) : builder.CreateString(_o.ProgressTipText));
		StringOffset skipTextOffset = ((_o.SkipText == null) ? default(StringOffset) : builder.CreateString(_o.SkipText));
		StringOffset finishTextOffset = ((_o.FinishText == null) ? default(StringOffset) : builder.CreateString(_o.FinishText));
		VectorOffset initDialoguesOffset = default;
		if (_o.InitDialogues != null)
		{
			StringOffset[] array = new StringOffset[_o.InitDialogues.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.InitDialogues[i]);
			}
			initDialoguesOffset = CreateInitDialoguesVector(builder, array);
		}
		StringOffset loopAudioEventOffset = ((_o.LoopAudioEvent == null) ? default(StringOffset) : builder.CreateString(_o.LoopAudioEvent));
		return CreateIAstrologyTextUiConfig(builder, _o.Type, initTipTextOffset, progressTipTextOffset, skipTextOffset, finishTextOffset, initDialoguesOffset, _o.SkipConfirmBoxId, loopAudioEventOffset, _o.NullMask);
	}
}
