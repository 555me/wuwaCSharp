using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRepeaterBtNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBtNode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBtNode.Start;
			}
			return (EBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public string Desc
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IFixProcessor? FixProcessor
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IFixProcessor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool _FoldedForTree
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool Disabled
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

	public TBtNode ChildType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TBtNode.NONE;
			}
			return (TBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxRepeatTimes
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IConditionGroup? ExitCondition
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRepeaterBtNode GetRootAsIRepeaterBtNode(ByteBuffer _bb)
	{
		return GetRootAsIRepeaterBtNode(_bb, default);
	}

	public static IRepeaterBtNode GetRootAsIRepeaterBtNode(ByteBuffer _bb, IRepeaterBtNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRepeaterBtNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Child<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActionBtNode ChildAsIActionBtNode()
	{
		return this.Child<IActionBtNode>().Value;
	}

	public IActionWithResultBtNode ChildAsIActionWithResultBtNode()
	{
		return this.Child<IActionWithResultBtNode>().Value;
	}

	public IAlwaysFalseBtNode ChildAsIAlwaysFalseBtNode()
	{
		return this.Child<IAlwaysFalseBtNode>().Value;
	}

	public IAlwaysTrueBtNode ChildAsIAlwaysTrueBtNode()
	{
		return this.Child<IAlwaysTrueBtNode>().Value;
	}

	public IChildQuestBtNode ChildAsIChildQuestBtNode()
	{
		return this.Child<IChildQuestBtNode>().Value;
	}

	public IConditionBtNode ChildAsIConditionBtNode()
	{
		return this.Child<IConditionBtNode>().Value;
	}

	public IConditionSelectorBtNode ChildAsIConditionSelectorBtNode()
	{
		return this.Child<IConditionSelectorBtNode>().Value;
	}

	public IParallelSelectBtNode ChildAsIParallelSelectBtNode()
	{
		return this.Child<IParallelSelectBtNode>().Value;
	}

	public IQuestFailedBtNode ChildAsIQuestFailedBtNode()
	{
		return this.Child<IQuestFailedBtNode>().Value;
	}

	public IQuestSucceedBtNode ChildAsIQuestSucceedBtNode()
	{
		return this.Child<IQuestSucceedBtNode>().Value;
	}

	public IRepeaterBtNode ChildAsIRepeaterBtNode()
	{
		return this.Child<IRepeaterBtNode>().Value;
	}

	public ISelectBtNode ChildAsISelectBtNode()
	{
		return this.Child<ISelectBtNode>().Value;
	}

	public ISequenceBtNode ChildAsISequenceBtNode()
	{
		return this.Child<ISequenceBtNode>().Value;
	}

	public IStartBtNode ChildAsIStartBtNode()
	{
		return this.Child<IStartBtNode>().Value;
	}
}
