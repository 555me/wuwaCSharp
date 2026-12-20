using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestMonsterPoint : IFlatbufferObject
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

	public EElementCategory DamageElementType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EElementCategory.Element0;
			}
			return (EElementCategory)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ESkillCategory SkillCategory
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ESkillCategory.Normal;
			}
			return (ESkillCategory)__p.bb.GetSbyte(num + __p.bb_pos);
		}
	}

	public int KillByEntitiesLength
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

	public bool KilledByAny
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

	public int TypeConfigsLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EntityConfigsLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool OnlyCountThisTreeAwakeEntities
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IBindCrossSceneSyncKillMonster? BindCrossSceneSyncKillMonster
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IBindCrossSceneSyncKillMonster).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IQuestMonsterPoint GetRootAsIQuestMonsterPoint(ByteBuffer _bb)
	{
		return GetRootAsIQuestMonsterPoint(_bb, default);
	}

	public static IQuestMonsterPoint GetRootAsIQuestMonsterPoint(ByteBuffer _bb, IQuestMonsterPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestMonsterPoint __assign(int _i, ByteBuffer _bb)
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

	public int KillByEntities(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public IMonsterPointTypeConfig? TypeConfigs(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterPointTypeConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IMonsterPointEntityConfig? EntityConfigs(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterPointEntityConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
