using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkSequenceTransition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string OptionText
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

	public string OptionTextKey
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

	public int NextSequenceIndex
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

	public static ITalkSequenceTransition GetRootAsITalkSequenceTransition(ByteBuffer _bb)
	{
		return GetRootAsITalkSequenceTransition(_bb, default);
	}

	public static ITalkSequenceTransition GetRootAsITalkSequenceTransition(ByteBuffer _bb, ITalkSequenceTransition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkSequenceTransition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetOptionTextBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetOptionTextArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetOptionTextKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetOptionTextKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITalkSequenceTransition> CreateITalkSequenceTransition(FlatBufferBuilder builder, StringOffset OptionTextOffset = default(StringOffset), StringOffset OptionTextKeyOffset = default(StringOffset), int NextSequenceIndex = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNextSequenceIndex(builder, NextSequenceIndex);
		AddOptionTextKey(builder, OptionTextKeyOffset);
		AddOptionText(builder, OptionTextOffset);
		return EndITalkSequenceTransition(builder);
	}

	public static void StartITalkSequenceTransition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddOptionText(FlatBufferBuilder builder, StringOffset optionTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, optionTextOffset.Value, 0);
	}

	public static void AddOptionTextKey(FlatBufferBuilder builder, StringOffset optionTextKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionTextKeyOffset.Value, 0);
	}

	public static void AddNextSequenceIndex(FlatBufferBuilder builder, int nextSequenceIndex)
	{
		builder.AddInt(2, nextSequenceIndex, 0);
	}

	public static Offset<ITalkSequenceTransition> EndITalkSequenceTransition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkSequenceTransition>(builder.EndTable());
	}

	public ITalkSequenceTransitionT UnPack()
	{
		ITalkSequenceTransitionT talkSequenceTransitionT = new ITalkSequenceTransitionT();
		UnPackTo(talkSequenceTransitionT);
		return talkSequenceTransitionT;
	}

	public void UnPackTo(ITalkSequenceTransitionT _o)
	{
		_o.OptionText = OptionText;
		_o.OptionTextKey = OptionTextKey;
		_o.NextSequenceIndex = NextSequenceIndex;
	}

	public static Offset<ITalkSequenceTransition> Pack(FlatBufferBuilder builder, ITalkSequenceTransitionT _o)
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset optionTextOffset = ((_o.OptionText == null) ? default(StringOffset) : builder.CreateString(_o.OptionText));
		StringOffset optionTextKeyOffset = ((_o.OptionTextKey == null) ? default(StringOffset) : builder.CreateString(_o.OptionTextKey));
		return CreateITalkSequenceTransition(builder, optionTextOffset, optionTextKeyOffset, _o.NextSequenceIndex);
	}
}
