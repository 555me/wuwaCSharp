using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbSkipChallenge : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ChallengeId
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IBvbSkipChallenge GetRootAsIBvbSkipChallenge(ByteBuffer _bb)
	{
		return GetRootAsIBvbSkipChallenge(_bb, default);
	}

	public static IBvbSkipChallenge GetRootAsIBvbSkipChallenge(ByteBuffer _bb, IBvbSkipChallenge obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbSkipChallenge __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbSkipChallenge> CreateIBvbSkipChallenge(FlatBufferBuilder builder, int ChallengeId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddChallengeId(builder, ChallengeId);
		return EndIBvbSkipChallenge(builder);
	}

	public static void StartIBvbSkipChallenge(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddChallengeId(FlatBufferBuilder builder, int challengeId)
	{
		builder.AddInt(0, challengeId, 0);
	}

	public static Offset<IBvbSkipChallenge> EndIBvbSkipChallenge(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbSkipChallenge>(builder.EndTable());
	}

	public IBvbSkipChallengeT UnPack()
	{
		IBvbSkipChallengeT bvbSkipChallengeT = new IBvbSkipChallengeT();
		UnPackTo(bvbSkipChallengeT);
		return bvbSkipChallengeT;
	}

	public void UnPackTo(IBvbSkipChallengeT _o)
	{
		_o.ChallengeId = ChallengeId;
	}

	public static Offset<IBvbSkipChallenge> Pack(FlatBufferBuilder builder, IBvbSkipChallengeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbSkipChallenge(builder, _o.ChallengeId);
	}
}
