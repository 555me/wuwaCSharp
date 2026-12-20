using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWalkingPatternCondition : IFlatbufferObject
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

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EndEntityId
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

	public TVarRef ScoreVarType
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

	public static IWalkingPatternCondition GetRootAsIWalkingPatternCondition(ByteBuffer _bb)
	{
		return GetRootAsIWalkingPatternCondition(_bb, default);
	}

	public static IWalkingPatternCondition GetRootAsIWalkingPatternCondition(ByteBuffer _bb, IWalkingPatternCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWalkingPatternCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ScoreVar<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConstVarRef ScoreVarAsIConstVarRef()
	{
		return this.ScoreVar<IConstVarRef>().Value;
	}

	public IGlobalVarRef ScoreVarAsIGlobalVarRef()
	{
		return this.ScoreVar<IGlobalVarRef>().Value;
	}

	public IOtherVarRef ScoreVarAsIOtherVarRef()
	{
		return this.ScoreVar<IOtherVarRef>().Value;
	}

	public ISelfVarRef ScoreVarAsISelfVarRef()
	{
		return this.ScoreVar<ISelfVarRef>().Value;
	}

	public ISystemVarRef ScoreVarAsISystemVarRef()
	{
		return this.ScoreVar<ISystemVarRef>().Value;
	}
}
