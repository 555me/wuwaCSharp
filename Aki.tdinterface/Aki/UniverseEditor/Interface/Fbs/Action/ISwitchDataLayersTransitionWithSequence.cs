using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISwitchDataLayersTransitionWithSequence : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESwitchDataLayersTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESwitchDataLayersTransitionType.Sequence;
			}
			return (ESwitchDataLayersTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SequencePath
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

	public string SeqMarkBeforeModifyMat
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISwitchDataLayersTransitionWithSequence GetRootAsISwitchDataLayersTransitionWithSequence(ByteBuffer _bb)
	{
		return GetRootAsISwitchDataLayersTransitionWithSequence(_bb, default);
	}

	public static ISwitchDataLayersTransitionWithSequence GetRootAsISwitchDataLayersTransitionWithSequence(ByteBuffer _bb, ISwitchDataLayersTransitionWithSequence obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwitchDataLayersTransitionWithSequence __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSequencePathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSequencePathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetSeqMarkBeforeModifyMatBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetSeqMarkBeforeModifyMatArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<ISwitchDataLayersTransitionWithSequence> CreateISwitchDataLayersTransitionWithSequence(FlatBufferBuilder builder, ESwitchDataLayersTransitionType Type = ESwitchDataLayersTransitionType.Sequence, StringOffset SequencePathOffset = default(StringOffset), StringOffset SeqMarkBeforeModifyMatOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSeqMarkBeforeModifyMat(builder, SeqMarkBeforeModifyMatOffset);
		AddSequencePath(builder, SequencePathOffset);
		AddType(builder, Type);
		return EndISwitchDataLayersTransitionWithSequence(builder);
	}

	public static void StartISwitchDataLayersTransitionWithSequence(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESwitchDataLayersTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSequencePath(FlatBufferBuilder builder, StringOffset sequencePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sequencePathOffset.Value, 0);
	}

	public static void AddSeqMarkBeforeModifyMat(FlatBufferBuilder builder, StringOffset seqMarkBeforeModifyMatOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, seqMarkBeforeModifyMatOffset.Value, 0);
	}

	public static Offset<ISwitchDataLayersTransitionWithSequence> EndISwitchDataLayersTransitionWithSequence(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISwitchDataLayersTransitionWithSequence>(builder.EndTable());
	}

	public ISwitchDataLayersTransitionWithSequenceT UnPack()
	{
		ISwitchDataLayersTransitionWithSequenceT switchDataLayersTransitionWithSequenceT = new ISwitchDataLayersTransitionWithSequenceT();
		UnPackTo(switchDataLayersTransitionWithSequenceT);
		return switchDataLayersTransitionWithSequenceT;
	}

	public void UnPackTo(ISwitchDataLayersTransitionWithSequenceT _o)
	{
		_o.Type = Type;
		_o.SequencePath = SequencePath;
		_o.SeqMarkBeforeModifyMat = SeqMarkBeforeModifyMat;
	}

	public static Offset<ISwitchDataLayersTransitionWithSequence> Pack(FlatBufferBuilder builder, ISwitchDataLayersTransitionWithSequenceT _o)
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
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sequencePathOffset = ((_o.SequencePath == null) ? default(StringOffset) : builder.CreateString(_o.SequencePath));
		StringOffset seqMarkBeforeModifyMatOffset = ((_o.SeqMarkBeforeModifyMat == null) ? default(StringOffset) : builder.CreateString(_o.SeqMarkBeforeModifyMat));
		return CreateISwitchDataLayersTransitionWithSequence(builder, _o.Type, sequencePathOffset, seqMarkBeforeModifyMatOffset);
	}
}
