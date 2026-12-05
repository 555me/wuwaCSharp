using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TBtNodeUnion
{
	public TBtNode Type { get; set; }

	public object Value { get; set; }

	public TBtNodeUnion()
	{
		Type = TBtNode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IActionBtNodeT AsIActionBtNode()
	{
		return As<IActionBtNodeT>();
	}

	public static TBtNodeUnion FromIActionBtNode(IActionBtNodeT _iactionbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IActionBtNode,
			Value = _iactionbtnode
		};
	}

	public IActionWithResultBtNodeT AsIActionWithResultBtNode()
	{
		return As<IActionWithResultBtNodeT>();
	}

	public static TBtNodeUnion FromIActionWithResultBtNode(IActionWithResultBtNodeT _iactionwithresultbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IActionWithResultBtNode,
			Value = _iactionwithresultbtnode
		};
	}

	public IAlwaysFalseBtNodeT AsIAlwaysFalseBtNode()
	{
		return As<IAlwaysFalseBtNodeT>();
	}

	public static TBtNodeUnion FromIAlwaysFalseBtNode(IAlwaysFalseBtNodeT _ialwaysfalsebtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IAlwaysFalseBtNode,
			Value = _ialwaysfalsebtnode
		};
	}

	public IAlwaysTrueBtNodeT AsIAlwaysTrueBtNode()
	{
		return As<IAlwaysTrueBtNodeT>();
	}

	public static TBtNodeUnion FromIAlwaysTrueBtNode(IAlwaysTrueBtNodeT _ialwaystruebtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IAlwaysTrueBtNode,
			Value = _ialwaystruebtnode
		};
	}

	public IChildQuestBtNodeT AsIChildQuestBtNode()
	{
		return As<IChildQuestBtNodeT>();
	}

	public static TBtNodeUnion FromIChildQuestBtNode(IChildQuestBtNodeT _ichildquestbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IChildQuestBtNode,
			Value = _ichildquestbtnode
		};
	}

	public IConditionBtNodeT AsIConditionBtNode()
	{
		return As<IConditionBtNodeT>();
	}

	public static TBtNodeUnion FromIConditionBtNode(IConditionBtNodeT _iconditionbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IConditionBtNode,
			Value = _iconditionbtnode
		};
	}

	public IConditionSelectorBtNodeT AsIConditionSelectorBtNode()
	{
		return As<IConditionSelectorBtNodeT>();
	}

	public static TBtNodeUnion FromIConditionSelectorBtNode(IConditionSelectorBtNodeT _iconditionselectorbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IConditionSelectorBtNode,
			Value = _iconditionselectorbtnode
		};
	}

	public IParallelSelectBtNodeT AsIParallelSelectBtNode()
	{
		return As<IParallelSelectBtNodeT>();
	}

	public static TBtNodeUnion FromIParallelSelectBtNode(IParallelSelectBtNodeT _iparallelselectbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IParallelSelectBtNode,
			Value = _iparallelselectbtnode
		};
	}

	public IQuestFailedBtNodeT AsIQuestFailedBtNode()
	{
		return As<IQuestFailedBtNodeT>();
	}

	public static TBtNodeUnion FromIQuestFailedBtNode(IQuestFailedBtNodeT _iquestfailedbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IQuestFailedBtNode,
			Value = _iquestfailedbtnode
		};
	}

	public IQuestSucceedBtNodeT AsIQuestSucceedBtNode()
	{
		return As<IQuestSucceedBtNodeT>();
	}

	public static TBtNodeUnion FromIQuestSucceedBtNode(IQuestSucceedBtNodeT _iquestsucceedbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IQuestSucceedBtNode,
			Value = _iquestsucceedbtnode
		};
	}

	public IRepeaterBtNodeT AsIRepeaterBtNode()
	{
		return As<IRepeaterBtNodeT>();
	}

	public static TBtNodeUnion FromIRepeaterBtNode(IRepeaterBtNodeT _irepeaterbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IRepeaterBtNode,
			Value = _irepeaterbtnode
		};
	}

	public ISelectBtNodeT AsISelectBtNode()
	{
		return As<ISelectBtNodeT>();
	}

	public static TBtNodeUnion FromISelectBtNode(ISelectBtNodeT _iselectbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.ISelectBtNode,
			Value = _iselectbtnode
		};
	}

	public ISequenceBtNodeT AsISequenceBtNode()
	{
		return As<ISequenceBtNodeT>();
	}

	public static TBtNodeUnion FromISequenceBtNode(ISequenceBtNodeT _isequencebtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.ISequenceBtNode,
			Value = _isequencebtnode
		};
	}

	public IStartBtNodeT AsIStartBtNode()
	{
		return As<IStartBtNodeT>();
	}

	public static TBtNodeUnion FromIStartBtNode(IStartBtNodeT _istartbtnode)
	{
		return new TBtNodeUnion
		{
			Type = TBtNode.IStartBtNode,
			Value = _istartbtnode
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBtNodeUnion _o)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBtNode.IActionBtNode => IActionBtNode.Pack(builder, _o.AsIActionBtNode()).Value, 
			TBtNode.IActionWithResultBtNode => IActionWithResultBtNode.Pack(builder, _o.AsIActionWithResultBtNode()).Value, 
			TBtNode.IAlwaysFalseBtNode => IAlwaysFalseBtNode.Pack(builder, _o.AsIAlwaysFalseBtNode()).Value, 
			TBtNode.IAlwaysTrueBtNode => IAlwaysTrueBtNode.Pack(builder, _o.AsIAlwaysTrueBtNode()).Value, 
			TBtNode.IChildQuestBtNode => IChildQuestBtNode.Pack(builder, _o.AsIChildQuestBtNode()).Value, 
			TBtNode.IConditionBtNode => IConditionBtNode.Pack(builder, _o.AsIConditionBtNode()).Value, 
			TBtNode.IConditionSelectorBtNode => IConditionSelectorBtNode.Pack(builder, _o.AsIConditionSelectorBtNode()).Value, 
			TBtNode.IParallelSelectBtNode => IParallelSelectBtNode.Pack(builder, _o.AsIParallelSelectBtNode()).Value, 
			TBtNode.IQuestFailedBtNode => IQuestFailedBtNode.Pack(builder, _o.AsIQuestFailedBtNode()).Value, 
			TBtNode.IQuestSucceedBtNode => IQuestSucceedBtNode.Pack(builder, _o.AsIQuestSucceedBtNode()).Value, 
			TBtNode.IRepeaterBtNode => IRepeaterBtNode.Pack(builder, _o.AsIRepeaterBtNode()).Value, 
			TBtNode.ISelectBtNode => ISelectBtNode.Pack(builder, _o.AsISelectBtNode()).Value, 
			TBtNode.ISequenceBtNode => ISequenceBtNode.Pack(builder, _o.AsISequenceBtNode()).Value, 
			TBtNode.IStartBtNode => IStartBtNode.Pack(builder, _o.AsIStartBtNode()).Value, 
			_ => 0, 
		};
	}
}
