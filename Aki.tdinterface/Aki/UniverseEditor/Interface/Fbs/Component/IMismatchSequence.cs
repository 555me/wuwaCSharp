using System;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMismatchSequence : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemFoundationMatchType FoundationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemFoundationMatchType.Branch;
			}
			return (EItemFoundationMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string MatchSequence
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

	public static IMismatchSequence GetRootAsIMismatchSequence(ByteBuffer _bb)
	{
		return GetRootAsIMismatchSequence(_bb, default);
	}

	public static IMismatchSequence GetRootAsIMismatchSequence(ByteBuffer _bb, IMismatchSequence obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMismatchSequence __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMatchSequenceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMatchSequenceArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMismatchSequence> CreateIMismatchSequence(FlatBufferBuilder builder, EItemFoundationMatchType FoundationType = EItemFoundationMatchType.Branch, StringOffset MatchSequenceOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMatchSequence(builder, MatchSequenceOffset);
		AddFoundationType(builder, FoundationType);
		return EndIMismatchSequence(builder);
	}

	public static void StartIMismatchSequence(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFoundationType(FlatBufferBuilder builder, EItemFoundationMatchType foundationType)
	{
		builder.AddByte(0, (byte)foundationType, (byte)0);
	}

	public static void AddMatchSequence(FlatBufferBuilder builder, StringOffset matchSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchSequenceOffset.Value, 0);
	}

	public static Offset<IMismatchSequence> EndIMismatchSequence(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMismatchSequence>(builder.EndTable());
	}

	public IMismatchSequenceT UnPack()
	{
		IMismatchSequenceT mismatchSequenceT = new IMismatchSequenceT();
		UnPackTo(mismatchSequenceT);
		return mismatchSequenceT;
	}

	public void UnPackTo(IMismatchSequenceT _o)
	{
		_o.FoundationType = FoundationType;
		_o.MatchSequence = MatchSequence;
	}

	public static Offset<IMismatchSequence> Pack(FlatBufferBuilder builder, IMismatchSequenceT _o)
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
		StringOffset matchSequenceOffset = ((_o.MatchSequence == null) ? default(StringOffset) : builder.CreateString(_o.MatchSequence));
		return CreateIMismatchSequence(builder, _o.FoundationType, matchSequenceOffset);
	}
}
