using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICategoryMatchingAnimationBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICategoryMatchingAnimationBase GetRootAsICategoryMatchingAnimationBase(ByteBuffer _bb)
	{
		return GetRootAsICategoryMatchingAnimationBase(_bb, default);
	}

	public static ICategoryMatchingAnimationBase GetRootAsICategoryMatchingAnimationBase(ByteBuffer _bb, ICategoryMatchingAnimationBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICategoryMatchingAnimationBase __assign(int _i, ByteBuffer _bb)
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

	public static Offset<ICategoryMatchingAnimationBase> CreateICategoryMatchingAnimationBase(FlatBufferBuilder builder, Offset<IVectorInfo> MatchPosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> MatchRotOffset = default(Offset<IVectorInfo>), StringOffset MatchReferenceKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMatchReferenceKey(builder, MatchReferenceKeyOffset);
		AddMatchRot(builder, MatchRotOffset);
		AddMatchPos(builder, MatchPosOffset);
		return EndICategoryMatchingAnimationBase(builder);
	}

	public static void StartICategoryMatchingAnimationBase(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static Offset<ICategoryMatchingAnimationBase> EndICategoryMatchingAnimationBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICategoryMatchingAnimationBase>(builder.EndTable());
	}

	public ICategoryMatchingAnimationBaseT UnPack()
	{
		ICategoryMatchingAnimationBaseT categoryMatchingAnimationBaseT = new ICategoryMatchingAnimationBaseT();
		UnPackTo(categoryMatchingAnimationBaseT);
		return categoryMatchingAnimationBaseT;
	}

	public void UnPackTo(ICategoryMatchingAnimationBaseT _o)
	{
		_o.MatchPos = (MatchPos.HasValue ? MatchPos.Value.UnPack() : null);
		_o.MatchRot = (MatchRot.HasValue ? MatchRot.Value.UnPack() : null);
		_o.MatchReferenceKey = MatchReferenceKey;
	}

	public static Offset<ICategoryMatchingAnimationBase> Pack(FlatBufferBuilder builder, ICategoryMatchingAnimationBaseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> matchPosOffset = ((_o.MatchPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.MatchPos));
		Offset<IVectorInfo> matchRotOffset = ((_o.MatchRot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.MatchRot));
		StringOffset matchReferenceKeyOffset = ((_o.MatchReferenceKey == null) ? default(StringOffset) : builder.CreateString(_o.MatchReferenceKey));
		return CreateICategoryMatchingAnimationBase(builder, matchPosOffset, matchRotOffset, matchReferenceKeyOffset);
	}
}
