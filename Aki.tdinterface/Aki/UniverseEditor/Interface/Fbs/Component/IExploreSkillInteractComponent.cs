using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillInteractComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string ExploreSkillUiResource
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

	public TExploreSkillInteractOption OptionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TExploreSkillInteractOption.NONE;
			}
			return (TExploreSkillInteractOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PlayerStateRestritionId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TExploreSkillSearchTargetCfg SearchTargetCfgType
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return TExploreSkillSearchTargetCfg.NONE;
			}
			return (TExploreSkillSearchTargetCfg)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IIgnoresCollisionCfg? IgnoresCollisionCfg
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IIgnoresCollisionCfg).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SelfInteractBlockDetectionKeysLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IExploreSkillInteractComponent GetRootAsIExploreSkillInteractComponent(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillInteractComponent(_bb, default);
	}

	public static IExploreSkillInteractComponent GetRootAsIExploreSkillInteractComponent(ByteBuffer _bb, IExploreSkillInteractComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillInteractComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IExploreSkillArrowInteractPoint OptionAsIExploreSkillArrowInteractPoint()
	{
		return this.Option<IExploreSkillArrowInteractPoint>().Value;
	}

	public IExploreSkillCustom OptionAsIExploreSkillCustom()
	{
		return this.Option<IExploreSkillCustom>().Value;
	}

	public IExploreSkillEavesdrop OptionAsIExploreSkillEavesdrop()
	{
		return this.Option<IExploreSkillEavesdrop>().Value;
	}

	public IExploreSkillGraffitiPuzzle OptionAsIExploreSkillGraffitiPuzzle()
	{
		return this.Option<IExploreSkillGraffitiPuzzle>().Value;
	}

	public IExploreSkillLonelyDollPollutant OptionAsIExploreSkillLonelyDollPollutant()
	{
		return this.Option<IExploreSkillLonelyDollPollutant>().Value;
	}

	public IExploreSkillMechaRailParkour OptionAsIExploreSkillMechaRailParkour()
	{
		return this.Option<IExploreSkillMechaRailParkour>().Value;
	}

	public IExploreSkillMechascoutDrag OptionAsIExploreSkillMechascoutDrag()
	{
		return this.Option<IExploreSkillMechascoutDrag>().Value;
	}

	public IExploreSkillPullGiant OptionAsIExploreSkillPullGiant()
	{
		return this.Option<IExploreSkillPullGiant>().Value;
	}

	public IExploreSkillPullStatue OptionAsIExploreSkillPullStatue()
	{
		return this.Option<IExploreSkillPullStatue>().Value;
	}

	public IExploreSkillQuantumDiffusion OptionAsIExploreSkillQuantumDiffusion()
	{
		return this.Option<IExploreSkillQuantumDiffusion>().Value;
	}

	public IExploreSkillRagDollCrushingRock OptionAsIExploreSkillRagDollCrushingRock()
	{
		return this.Option<IExploreSkillRagDollCrushingRock>().Value;
	}

	public IExploreSkillRagDollDestroySolidRock OptionAsIExploreSkillRagDollDestroySolidRock()
	{
		return this.Option<IExploreSkillRagDollDestroySolidRock>().Value;
	}

	public IExploreSkillStatueInteractPoint OptionAsIExploreSkillStatueInteractPoint()
	{
		return this.Option<IExploreSkillStatueInteractPoint>().Value;
	}

	public IFollowShooterInteractPoint OptionAsIFollowShooterInteractPoint()
	{
		return this.Option<IFollowShooterInteractPoint>().Value;
	}

	public IFoxJumpInteractPoint OptionAsIFoxJumpInteractPoint()
	{
		return this.Option<IFoxJumpInteractPoint>().Value;
	}

	public IMonsterSummonInteractPoint OptionAsIMonsterSummonInteractPoint()
	{
		return this.Option<IMonsterSummonInteractPoint>().Value;
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? SearchTargetCfg<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAngleWeight SearchTargetCfgAsIAngleWeight()
	{
		return this.SearchTargetCfg<IAngleWeight>().Value;
	}

	public IEnterScreenWeight SearchTargetCfgAsIEnterScreenWeight()
	{
		return this.SearchTargetCfg<IEnterScreenWeight>().Value;
	}

	public string SelfInteractBlockDetectionKeys(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}
}
