using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelAIState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StateId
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

	public string StateName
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

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLevelAIBehaviour BehaviourType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TLevelAIBehaviour.NONE;
			}
			return (TLevelAIBehaviour)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILevelAIState GetRootAsILevelAIState(ByteBuffer _bb)
	{
		return GetRootAsILevelAIState(_bb, default);
	}

	public static ILevelAIState GetRootAsILevelAIState(ByteBuffer _bb, ILevelAIState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelAIState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Behaviour<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInteractBehaviourActions BehaviourAsIInteractBehaviourActions()
	{
		return this.Behaviour<IInteractBehaviourActions>().Value;
	}

	public ILevelAIBehaviourSpline BehaviourAsILevelAIBehaviourSpline()
	{
		return this.Behaviour<ILevelAIBehaviourSpline>().Value;
	}
}
