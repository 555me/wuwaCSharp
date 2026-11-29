using System;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMatchSequence : IFlatbufferObject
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

	public IVectorInfo? MatchPoint
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string MatchSequence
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

	public static IMatchSequence GetRootAsIMatchSequence(ByteBuffer _bb)
	{
		return GetRootAsIMatchSequence(_bb, default);
	}

	public static IMatchSequence GetRootAsIMatchSequence(ByteBuffer _bb, IMatchSequence obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMatchSequence __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMatchSequenceBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMatchSequenceArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IMatchSequence> CreateIMatchSequence(FlatBufferBuilder builder, EItemFoundationMatchType FoundationType = EItemFoundationMatchType.Branch, Offset<IVectorInfo> MatchPointOffset = default(Offset<IVectorInfo>), StringOffset MatchSequenceOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMatchSequence(builder, MatchSequenceOffset);
		AddMatchPoint(builder, MatchPointOffset);
		AddFoundationType(builder, FoundationType);
		return EndIMatchSequence(builder);
	}

	public static void StartIMatchSequence(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFoundationType(FlatBufferBuilder builder, EItemFoundationMatchType foundationType)
	{
		builder.AddByte(0, (byte)foundationType, (byte)0);
	}

	public static void AddMatchPoint(FlatBufferBuilder builder, Offset<IVectorInfo> matchPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchPointOffset.Value, 0);
	}

	public static void AddMatchSequence(FlatBufferBuilder builder, StringOffset matchSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, matchSequenceOffset.Value, 0);
	}

	public static Offset<IMatchSequence> EndIMatchSequence(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMatchSequence>(builder.EndTable());
	}

	public IMatchSequenceT UnPack()
	{
		IMatchSequenceT matchSequenceT = new IMatchSequenceT();
		UnPackTo(matchSequenceT);
		return matchSequenceT;
	}

	public void UnPackTo(IMatchSequenceT _o)
	{
		_o.FoundationType = FoundationType;
		_o.MatchPoint = (MatchPoint.HasValue ? MatchPoint.Value.UnPack() : null);
		_o.MatchSequence = MatchSequence;
	}

	public static Offset<IMatchSequence> Pack(FlatBufferBuilder builder, IMatchSequenceT _o)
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
		Offset<IVectorInfo> matchPointOffset = ((_o.MatchPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.MatchPoint));
		StringOffset matchSequenceOffset = ((_o.MatchSequence == null) ? default(StringOffset) : builder.CreateString(_o.MatchSequence));
		return CreateIMatchSequence(builder, _o.FoundationType, matchPointOffset, matchSequenceOffset);
	}
}
