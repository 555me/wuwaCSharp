using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICategoryMatchingAnimation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? MatchPos
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? MatchRot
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

	public string MatchReferenceKey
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

	public string MatchSequence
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

	public IVectorInfo? MatchSequenceOffset
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ICategoryMatchingAnimation GetRootAsICategoryMatchingAnimation(ByteBuffer _bb)
	{
		return GetRootAsICategoryMatchingAnimation(_bb, default);
	}

	public static ICategoryMatchingAnimation GetRootAsICategoryMatchingAnimation(ByteBuffer _bb, ICategoryMatchingAnimation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICategoryMatchingAnimation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMatchReferenceKeyBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMatchReferenceKeyArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetMatchSequenceBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMatchSequenceArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ICategoryMatchingAnimation> CreateICategoryMatchingAnimation(FlatBufferBuilder builder, Offset<IVectorInfo> MatchPosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> MatchRotOffset = default(Offset<IVectorInfo>), StringOffset MatchReferenceKeyOffset = default(StringOffset), StringOffset MatchSequenceOffset = default(StringOffset), Offset<IVectorInfo> MatchSequenceOffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMatchSequenceOffset(builder, MatchSequenceOffsetOffset);
		AddMatchSequence(builder, MatchSequenceOffset);
		AddMatchReferenceKey(builder, MatchReferenceKeyOffset);
		AddMatchRot(builder, MatchRotOffset);
		AddMatchPos(builder, MatchPosOffset);
		return EndICategoryMatchingAnimation(builder);
	}

	public static void StartICategoryMatchingAnimation(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMatchPos(FlatBufferBuilder builder, Offset<IVectorInfo> matchPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, matchPosOffset.Value, 0);
	}

	public static void AddMatchRot(FlatBufferBuilder builder, Offset<IVectorInfo> matchRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchRotOffset.Value, 0);
	}

	public static void AddMatchReferenceKey(FlatBufferBuilder builder, StringOffset matchReferenceKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, matchReferenceKeyOffset.Value, 0);
	}

	public static void AddMatchSequence(FlatBufferBuilder builder, StringOffset matchSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, matchSequenceOffset.Value, 0);
	}

	public static void AddMatchSequenceOffset(FlatBufferBuilder builder, Offset<IVectorInfo> matchSequenceOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, matchSequenceOffsetOffset.Value, 0);
	}

	public static Offset<ICategoryMatchingAnimation> EndICategoryMatchingAnimation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICategoryMatchingAnimation>(builder.EndTable());
	}

	public ICategoryMatchingAnimationT UnPack()
	{
		ICategoryMatchingAnimationT categoryMatchingAnimationT = new ICategoryMatchingAnimationT();
		UnPackTo(categoryMatchingAnimationT);
		return categoryMatchingAnimationT;
	}

	public void UnPackTo(ICategoryMatchingAnimationT _o)
	{
		_o.MatchPos = (MatchPos.HasValue ? MatchPos.Value.UnPack() : null);
		_o.MatchRot = (MatchRot.HasValue ? MatchRot.Value.UnPack() : null);
		_o.MatchReferenceKey = MatchReferenceKey;
		_o.MatchSequence = MatchSequence;
		_o.MatchSequenceOffset = (MatchSequenceOffset.HasValue ? MatchSequenceOffset.Value.UnPack() : null);
	}

	public static Offset<ICategoryMatchingAnimation> Pack(FlatBufferBuilder builder, ICategoryMatchingAnimationT _o)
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
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> matchPosOffset = ((_o.MatchPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.MatchPos));
		Offset<IVectorInfo> matchRotOffset = ((_o.MatchRot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.MatchRot));
		StringOffset matchReferenceKeyOffset = ((_o.MatchReferenceKey == null) ? default(StringOffset) : builder.CreateString(_o.MatchReferenceKey));
		StringOffset matchSequenceOffset = ((_o.MatchSequence == null) ? default(StringOffset) : builder.CreateString(_o.MatchSequence));
		Offset<IVectorInfo> matchSequenceOffsetOffset = ((_o.MatchSequenceOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.MatchSequenceOffset));
		return CreateICategoryMatchingAnimation(builder, matchPosOffset, matchRotOffset, matchReferenceKeyOffset, matchSequenceOffset, matchSequenceOffsetOffset);
	}
}
