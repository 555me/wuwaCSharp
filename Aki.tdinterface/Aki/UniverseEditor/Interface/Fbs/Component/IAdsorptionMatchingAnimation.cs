using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAdsorptionMatchingAnimation : IFlatbufferObject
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

	public string MoveCurve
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAdsorptionMatchingAnimation GetRootAsIAdsorptionMatchingAnimation(ByteBuffer _bb)
	{
		return GetRootAsIAdsorptionMatchingAnimation(_bb, default);
	}

	public static IAdsorptionMatchingAnimation GetRootAsIAdsorptionMatchingAnimation(ByteBuffer _bb, IAdsorptionMatchingAnimation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdsorptionMatchingAnimation __assign(int _i, ByteBuffer _bb)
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

	public Span<byte> GetMoveCurveBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetMoveCurveArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IAdsorptionMatchingAnimation> CreateIAdsorptionMatchingAnimation(FlatBufferBuilder builder, Offset<IVectorInfo> MatchPosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> MatchRotOffset = default(Offset<IVectorInfo>), StringOffset MatchReferenceKeyOffset = default(StringOffset), StringOffset MoveCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMoveCurve(builder, MoveCurveOffset);
		AddMatchReferenceKey(builder, MatchReferenceKeyOffset);
		AddMatchRot(builder, MatchRotOffset);
		AddMatchPos(builder, MatchPosOffset);
		return EndIAdsorptionMatchingAnimation(builder);
	}

	public static void StartIAdsorptionMatchingAnimation(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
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

	public static void AddMoveCurve(FlatBufferBuilder builder, StringOffset moveCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, moveCurveOffset.Value, 0);
	}

	public static Offset<IAdsorptionMatchingAnimation> EndIAdsorptionMatchingAnimation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdsorptionMatchingAnimation>(builder.EndTable());
	}

	public IAdsorptionMatchingAnimationT UnPack()
	{
		IAdsorptionMatchingAnimationT adsorptionMatchingAnimationT = new IAdsorptionMatchingAnimationT();
		UnPackTo(adsorptionMatchingAnimationT);
		return adsorptionMatchingAnimationT;
	}

	public void UnPackTo(IAdsorptionMatchingAnimationT _o)
	{
		_o.MatchPos = (MatchPos.HasValue ? MatchPos.Value.UnPack() : null);
		_o.MatchRot = (MatchRot.HasValue ? MatchRot.Value.UnPack() : null);
		_o.MatchReferenceKey = MatchReferenceKey;
		_o.MoveCurve = MoveCurve;
	}

	public static Offset<IAdsorptionMatchingAnimation> Pack(FlatBufferBuilder builder, IAdsorptionMatchingAnimationT _o)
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
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> matchPosOffset = ((_o.MatchPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.MatchPos));
		Offset<IVectorInfo> matchRotOffset = ((_o.MatchRot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.MatchRot));
		StringOffset matchReferenceKeyOffset = ((_o.MatchReferenceKey == null) ? default(StringOffset) : builder.CreateString(_o.MatchReferenceKey));
		StringOffset moveCurveOffset = ((_o.MoveCurve == null) ? default(StringOffset) : builder.CreateString(_o.MoveCurve));
		return CreateIAdsorptionMatchingAnimation(builder, matchPosOffset, matchRotOffset, matchReferenceKeyOffset, moveCurveOffset);
	}
}
