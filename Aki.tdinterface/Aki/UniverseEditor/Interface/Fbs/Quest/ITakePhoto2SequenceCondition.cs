using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2SequenceCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SequencePath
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

	public static ITakePhoto2SequenceCondition GetRootAsITakePhoto2SequenceCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2SequenceCondition(_bb, default);
	}

	public static ITakePhoto2SequenceCondition GetRootAsITakePhoto2SequenceCondition(ByteBuffer _bb, ITakePhoto2SequenceCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2SequenceCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSequencePathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSequencePathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITakePhoto2SequenceCondition> CreateITakePhoto2SequenceCondition(FlatBufferBuilder builder, StringOffset SequencePathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSequencePath(builder, SequencePathOffset);
		return EndITakePhoto2SequenceCondition(builder);
	}

	public static void StartITakePhoto2SequenceCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSequencePath(FlatBufferBuilder builder, StringOffset sequencePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, sequencePathOffset.Value, 0);
	}

	public static Offset<ITakePhoto2SequenceCondition> EndITakePhoto2SequenceCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2SequenceCondition>(builder.EndTable());
	}

	public ITakePhoto2SequenceConditionT UnPack()
	{
		ITakePhoto2SequenceConditionT takePhoto2SequenceConditionT = new ITakePhoto2SequenceConditionT();
		UnPackTo(takePhoto2SequenceConditionT);
		return takePhoto2SequenceConditionT;
	}

	public void UnPackTo(ITakePhoto2SequenceConditionT _o)
	{
		_o.SequencePath = SequencePath;
	}

	public static Offset<ITakePhoto2SequenceCondition> Pack(FlatBufferBuilder builder, ITakePhoto2SequenceConditionT _o)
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
		StringOffset sequencePathOffset = ((_o.SequencePath == null) ? default(StringOffset) : builder.CreateString(_o.SequencePath));
		return CreateITakePhoto2SequenceCondition(builder, sequencePathOffset);
	}
}
