using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartSkill : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDartSkillConditionGroup? ConditionGroup
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDartSkillConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TDartSkillResult ResultType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TDartSkillResult.NONE;
			}
			return (TDartSkillResult)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IBubbleIndex? Bubble
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IBubbleIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IDartSkill GetRootAsIDartSkill(ByteBuffer _bb)
	{
		return GetRootAsIDartSkill(_bb, default);
	}

	public static IDartSkill GetRootAsIDartSkill(ByteBuffer _bb, IDartSkill obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartSkill __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Result<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBlockFinishRouteResult ResultAsIBlockFinishRouteResult()
	{
		return this.Result<IBlockFinishRouteResult>().Value;
	}

	public IHitNoScoreResult ResultAsIHitNoScoreResult()
	{
		return this.Result<IHitNoScoreResult>().Value;
	}

	public IHitPlayerLastZoneResult ResultAsIHitPlayerLastZoneResult()
	{
		return this.Result<IHitPlayerLastZoneResult>().Value;
	}

	public IHitRemainScoreZoneResult ResultAsIHitRemainScoreZoneResult()
	{
		return this.Result<IHitRemainScoreZoneResult>().Value;
	}

	public IHitZoneTimesResult ResultAsIHitZoneTimesResult()
	{
		return this.Result<IHitZoneTimesResult>().Value;
	}

	public IHoldBreathResult ResultAsIHoldBreathResult()
	{
		return this.Result<IHoldBreathResult>().Value;
	}

	public INoBustResult ResultAsINoBustResult()
	{
		return this.Result<INoBustResult>().Value;
	}

	public ITripleZoneHitResult ResultAsITripleZoneHitResult()
	{
		return this.Result<ITripleZoneHitResult>().Value;
	}
}
