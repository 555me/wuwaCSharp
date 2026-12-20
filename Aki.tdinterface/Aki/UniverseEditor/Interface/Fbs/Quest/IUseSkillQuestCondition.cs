using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IUseSkillQuestCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ESkillType SkillType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ESkillType.NormalSkill;
			}
			return (ESkillType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SkillId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TUseSkillCheck CheckType
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IUseSkillQuestCondition GetRootAsIUseSkillQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIUseSkillQuestCondition(_bb, default);
	}

	public static IUseSkillQuestCondition GetRootAsIUseSkillQuestCondition(ByteBuffer _bb, IUseSkillQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUseSkillQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Check<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUseSkillCheckByFollowShooterSkillId CheckAsIUseSkillCheckByFollowShooterSkillId()
	{
		return this.Check<IUseSkillCheckByFollowShooterSkillId>().Value;
	}

	public IUseSkillCheckBySkillGenre CheckAsIUseSkillCheckBySkillGenre()
	{
		return this.Check<IUseSkillCheckBySkillGenre>().Value;
	}

	public IUseSkillCheckBySkillId CheckAsIUseSkillCheckBySkillId()
	{
		return this.Check<IUseSkillCheckBySkillId>().Value;
	}

	public IUseSkillCheckByVisionShowId CheckAsIUseSkillCheckByVisionShowId()
	{
		return this.Check<IUseSkillCheckByVisionShowId>().Value;
	}

	public IUseSkillCheckByVisionSummonId CheckAsIUseSkillCheckByVisionSummonId()
	{
		return this.Check<IUseSkillCheckByVisionSummonId>().Value;
	}
}
