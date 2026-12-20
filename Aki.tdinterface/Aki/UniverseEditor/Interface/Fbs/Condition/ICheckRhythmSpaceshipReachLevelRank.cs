using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckRhythmSpaceshipReachLevelRank : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckSystemStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckSystemStateType.TrackMoonBuilding;
			}
			return (ECheckSystemStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RhythmSpaceshipLevelId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ERhythmSpaceshipLevelRank Rank
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERhythmSpaceshipLevelRank.None;
			}
			return (ERhythmSpaceshipLevelRank)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICheckRhythmSpaceshipReachLevelRank GetRootAsICheckRhythmSpaceshipReachLevelRank(ByteBuffer _bb)
	{
		return GetRootAsICheckRhythmSpaceshipReachLevelRank(_bb, default);
	}

	public static ICheckRhythmSpaceshipReachLevelRank GetRootAsICheckRhythmSpaceshipReachLevelRank(ByteBuffer _bb, ICheckRhythmSpaceshipReachLevelRank obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckRhythmSpaceshipReachLevelRank __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
