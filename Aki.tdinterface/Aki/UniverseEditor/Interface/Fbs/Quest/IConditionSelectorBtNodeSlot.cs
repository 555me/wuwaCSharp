using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IConditionSelectorBtNodeSlot : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TBtNode NodeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TBtNode.NONE;
			}
			return (TBtNode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPerformanceSetting? PerformanceSetting
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPerformanceSetting).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IConditionSelectorBtNodeSlot GetRootAsIConditionSelectorBtNodeSlot(ByteBuffer _bb)
	{
		return GetRootAsIConditionSelectorBtNodeSlot(_bb, default);
	}

	public static IConditionSelectorBtNodeSlot GetRootAsIConditionSelectorBtNodeSlot(ByteBuffer _bb, IConditionSelectorBtNodeSlot obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionSelectorBtNodeSlot __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Node<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActionBtNode NodeAsIActionBtNode()
	{
		return this.Node<IActionBtNode>().Value;
	}

	public IActionWithResultBtNode NodeAsIActionWithResultBtNode()
	{
		return this.Node<IActionWithResultBtNode>().Value;
	}

	public IAlwaysFalseBtNode NodeAsIAlwaysFalseBtNode()
	{
		return this.Node<IAlwaysFalseBtNode>().Value;
	}

	public IAlwaysTrueBtNode NodeAsIAlwaysTrueBtNode()
	{
		return this.Node<IAlwaysTrueBtNode>().Value;
	}

	public IChildQuestBtNode NodeAsIChildQuestBtNode()
	{
		return this.Node<IChildQuestBtNode>().Value;
	}

	public IConditionBtNode NodeAsIConditionBtNode()
	{
		return this.Node<IConditionBtNode>().Value;
	}

	public IConditionSelectorBtNode NodeAsIConditionSelectorBtNode()
	{
		return this.Node<IConditionSelectorBtNode>().Value;
	}

	public IParallelSelectBtNode NodeAsIParallelSelectBtNode()
	{
		return this.Node<IParallelSelectBtNode>().Value;
	}

	public IQuestFailedBtNode NodeAsIQuestFailedBtNode()
	{
		return this.Node<IQuestFailedBtNode>().Value;
	}

	public IQuestSucceedBtNode NodeAsIQuestSucceedBtNode()
	{
		return this.Node<IQuestSucceedBtNode>().Value;
	}

	public IRepeaterBtNode NodeAsIRepeaterBtNode()
	{
		return this.Node<IRepeaterBtNode>().Value;
	}

	public ISelectBtNode NodeAsISelectBtNode()
	{
		return this.Node<ISelectBtNode>().Value;
	}

	public ISequenceBtNode NodeAsISequenceBtNode()
	{
		return this.Node<ISequenceBtNode>().Value;
	}

	public IStartBtNode NodeAsIStartBtNode()
	{
		return this.Node<IStartBtNode>().Value;
	}
}
