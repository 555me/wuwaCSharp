using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestStatisticsUseSkillNew : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStatisticsEventType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStatisticsEventType.Collect;
			}
			return (EStatisticsEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVarRef VarType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TUseSkillCheck SkillCheckType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TUseSkillCheck.NONE;
			}
			return (TUseSkillCheck)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsWaitFinish
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IQuestStatisticsUseSkillNew GetRootAsIQuestStatisticsUseSkillNew(ByteBuffer _bb)
	{
		return GetRootAsIQuestStatisticsUseSkillNew(_bb, default);
	}

	public static IQuestStatisticsUseSkillNew GetRootAsIQuestStatisticsUseSkillNew(ByteBuffer _bb, IQuestStatisticsUseSkillNew obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestStatisticsUseSkillNew __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef VarAsIConstVarRef()
	{
		return this.Var<IConstVarRef>().Value;
	}

	public IGlobalVarRef VarAsIGlobalVarRef()
	{
		return this.Var<IGlobalVarRef>().Value;
	}

	public IOtherVarRef VarAsIOtherVarRef()
	{
		return this.Var<IOtherVarRef>().Value;
	}

	public ISelfVarRef VarAsISelfVarRef()
	{
		return this.Var<ISelfVarRef>().Value;
	}

	public ISystemVarRef VarAsISystemVarRef()
	{
		return this.Var<ISystemVarRef>().Value;
	}

	public TTable? SkillCheck<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUseSkillCheckByFollowShooterSkillId SkillCheckAsIUseSkillCheckByFollowShooterSkillId()
	{
		return this.SkillCheck<IUseSkillCheckByFollowShooterSkillId>().Value;
	}

	public IUseSkillCheckBySkillGenre SkillCheckAsIUseSkillCheckBySkillGenre()
	{
		return this.SkillCheck<IUseSkillCheckBySkillGenre>().Value;
	}

	public IUseSkillCheckBySkillId SkillCheckAsIUseSkillCheckBySkillId()
	{
		return this.SkillCheck<IUseSkillCheckBySkillId>().Value;
	}

	public IUseSkillCheckByVisionShowId SkillCheckAsIUseSkillCheckByVisionShowId()
	{
		return this.SkillCheck<IUseSkillCheckByVisionShowId>().Value;
	}

	public IUseSkillCheckByVisionSummonId SkillCheckAsIUseSkillCheckByVisionSummonId()
	{
		return this.SkillCheck<IUseSkillCheckByVisionSummonId>().Value;
	}
}
