using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAutoGenSequenceConfig : IFlatbufferObject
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

	public IPlayLevelSequence? SequenceConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayLevelSequence).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Count
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAutoGenSequenceConfig GetRootAsIAutoGenSequenceConfig(ByteBuffer _bb)
	{
		return GetRootAsIAutoGenSequenceConfig(_bb, default);
	}

	public static IAutoGenSequenceConfig GetRootAsIAutoGenSequenceConfig(ByteBuffer _bb, IAutoGenSequenceConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAutoGenSequenceConfig __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IAutoGenSequenceConfig> CreateIAutoGenSequenceConfig(FlatBufferBuilder builder, StringOffset SequencePathOffset = default(StringOffset), Offset<IPlayLevelSequence> SequenceConfigOffset = default(Offset<IPlayLevelSequence>), int Count = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCount(builder, Count);
		AddSequenceConfig(builder, SequenceConfigOffset);
		AddSequencePath(builder, SequencePathOffset);
		return EndIAutoGenSequenceConfig(builder);
	}

	public static void StartIAutoGenSequenceConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSequencePath(FlatBufferBuilder builder, StringOffset sequencePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, sequencePathOffset.Value, 0);
	}

	public static void AddSequenceConfig(FlatBufferBuilder builder, Offset<IPlayLevelSequence> sequenceConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sequenceConfigOffset.Value, 0);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(2, count, 0);
	}

	public static Offset<IAutoGenSequenceConfig> EndIAutoGenSequenceConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAutoGenSequenceConfig>(builder.EndTable());
	}

	public IAutoGenSequenceConfigT UnPack()
	{
		IAutoGenSequenceConfigT autoGenSequenceConfigT = new IAutoGenSequenceConfigT();
		UnPackTo(autoGenSequenceConfigT);
		return autoGenSequenceConfigT;
	}

	public void UnPackTo(IAutoGenSequenceConfigT _o)
	{
		_o.SequencePath = SequencePath;
		_o.SequenceConfig = (SequenceConfig.HasValue ? SequenceConfig.Value.UnPack() : null);
		_o.Count = Count;
	}

	public static Offset<IAutoGenSequenceConfig> Pack(FlatBufferBuilder builder, IAutoGenSequenceConfigT _o)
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
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sequencePathOffset = ((_o.SequencePath == null) ? default(StringOffset) : builder.CreateString(_o.SequencePath));
		Offset<IPlayLevelSequence> sequenceConfigOffset = ((_o.SequenceConfig == null) ? default(Offset<IPlayLevelSequence>) : IPlayLevelSequence.Pack(builder, _o.SequenceConfig));
		return CreateIAutoGenSequenceConfig(builder, sequencePathOffset, sequenceConfigOffset, _o.Count);
	}
}
