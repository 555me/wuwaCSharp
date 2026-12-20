using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestScheduleRoleTowerChallengeTitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQuestScheduleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQuestScheduleType.None;
			}
			return (EQuestScheduleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRoleTowerChallengeTitleType TitleTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRoleTowerChallengeTitleType.NONE;
			}
			return (TRoleTowerChallengeTitleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IQuestScheduleRoleTowerChallengeTitle GetRootAsIQuestScheduleRoleTowerChallengeTitle(ByteBuffer _bb)
	{
		return GetRootAsIQuestScheduleRoleTowerChallengeTitle(_bb, default);
	}

	public static IQuestScheduleRoleTowerChallengeTitle GetRootAsIQuestScheduleRoleTowerChallengeTitle(ByteBuffer _bb, IQuestScheduleRoleTowerChallengeTitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestScheduleRoleTowerChallengeTitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TitleType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRoleTowerChallengeTitleCurrentFloor TitleTypeAsIRoleTowerChallengeTitleCurrentFloor()
	{
		return this.TitleType<IRoleTowerChallengeTitleCurrentFloor>().Value;
	}

	public IRoleTowerChallengeTitleKillProgress TitleTypeAsIRoleTowerChallengeTitleKillProgress()
	{
		return this.TitleType<IRoleTowerChallengeTitleKillProgress>().Value;
	}

	public IRoleTowerChallengeTitlePhantomExp TitleTypeAsIRoleTowerChallengeTitlePhantomExp()
	{
		return this.TitleType<IRoleTowerChallengeTitlePhantomExp>().Value;
	}
}
