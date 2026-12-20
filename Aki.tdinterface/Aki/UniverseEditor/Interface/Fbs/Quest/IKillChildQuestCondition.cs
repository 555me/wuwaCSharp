using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IKillChildQuestCondition : IFlatbufferObject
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

	public int ExistTargetsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TargetsToAwakeLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TVarRef PrefabVarType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TVarRef.NONE;
			}
			return (TVarRef)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityDeadPositionsLength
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

	public int SpecificMonsterDeadPositionsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IKillChildQuestCondition GetRootAsIKillChildQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIKillChildQuestCondition(_bb, default);
	}

	public static IKillChildQuestCondition GetRootAsIKillChildQuestCondition(ByteBuffer _bb, IKillChildQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IKillChildQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ExistTargets(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public int TargetsToAwake(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public TTable? PrefabVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef PrefabVarAsIConstVarRef()
	{
		return this.PrefabVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef PrefabVarAsIGlobalVarRef()
	{
		return this.PrefabVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef PrefabVarAsIOtherVarRef()
	{
		return this.PrefabVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef PrefabVarAsISelfVarRef()
	{
		return this.PrefabVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef PrefabVarAsISystemVarRef()
	{
		return this.PrefabVar<ISystemVarRef>().Value;
	}

	public IEntityDeadPosition? EntityDeadPositions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityDeadPosition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ISpecificMonsterDeadPosition? SpecificMonsterDeadPositions(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(ISpecificMonsterDeadPosition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
