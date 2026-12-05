using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IBtNode_UnionUnion
{
	public IBtNode_Union Type { get; set; }

	public object Value { get; set; }

	public IBtNode_UnionUnion()
	{
		Type = IBtNode_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBtNodeT AsIBtNode()
	{
		return As<IBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIBtNode(IBtNodeT _ibtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IBtNode,
			Value = _ibtnode
		};
	}

	public IStartBtNodeT AsIStartBtNode()
	{
		return As<IStartBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIStartBtNode(IStartBtNodeT _istartbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IStartBtNode,
			Value = _istartbtnode
		};
	}

	public IQuestSucceedBtNodeT AsIQuestSucceedBtNode()
	{
		return As<IQuestSucceedBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIQuestSucceedBtNode(IQuestSucceedBtNodeT _iquestsucceedbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IQuestSucceedBtNode,
			Value = _iquestsucceedbtnode
		};
	}

	public IQuestFailedBtNodeT AsIQuestFailedBtNode()
	{
		return As<IQuestFailedBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIQuestFailedBtNode(IQuestFailedBtNodeT _iquestfailedbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IQuestFailedBtNode,
			Value = _iquestfailedbtnode
		};
	}

	public IAlwaysTrueBtNodeT AsIAlwaysTrueBtNode()
	{
		return As<IAlwaysTrueBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIAlwaysTrueBtNode(IAlwaysTrueBtNodeT _ialwaystruebtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IAlwaysTrueBtNode,
			Value = _ialwaystruebtnode
		};
	}

	public IAlwaysFalseBtNodeT AsIAlwaysFalseBtNode()
	{
		return As<IAlwaysFalseBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIAlwaysFalseBtNode(IAlwaysFalseBtNodeT _ialwaysfalsebtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IAlwaysFalseBtNode,
			Value = _ialwaysfalsebtnode
		};
	}

	public IRepeaterBtNodeT AsIRepeaterBtNode()
	{
		return As<IRepeaterBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIRepeaterBtNode(IRepeaterBtNodeT _irepeaterbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IRepeaterBtNode,
			Value = _irepeaterbtnode
		};
	}

	public ILogicBtNodeT AsILogicBtNode()
	{
		return As<ILogicBtNodeT>();
	}

	public static IBtNode_UnionUnion FromILogicBtNode(ILogicBtNodeT _ilogicbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.ILogicBtNode,
			Value = _ilogicbtnode
		};
	}

	public ISequenceBtNodeT AsISequenceBtNode()
	{
		return As<ISequenceBtNodeT>();
	}

	public static IBtNode_UnionUnion FromISequenceBtNode(ISequenceBtNodeT _isequencebtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.ISequenceBtNode,
			Value = _isequencebtnode
		};
	}

	public ISelectBtNodeT AsISelectBtNode()
	{
		return As<ISelectBtNodeT>();
	}

	public static IBtNode_UnionUnion FromISelectBtNode(ISelectBtNodeT _iselectbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.ISelectBtNode,
			Value = _iselectbtnode
		};
	}

	public IParallelSelectBtNodeT AsIParallelSelectBtNode()
	{
		return As<IParallelSelectBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIParallelSelectBtNode(IParallelSelectBtNodeT _iparallelselectbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IParallelSelectBtNode,
			Value = _iparallelselectbtnode
		};
	}

	public IConditionSelectorBtNodeT AsIConditionSelectorBtNode()
	{
		return As<IConditionSelectorBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIConditionSelectorBtNode(IConditionSelectorBtNodeT _iconditionselectorbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IConditionSelectorBtNode,
			Value = _iconditionselectorbtnode
		};
	}

	public IConditionBtNodeT AsIConditionBtNode()
	{
		return As<IConditionBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIConditionBtNode(IConditionBtNodeT _iconditionbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IConditionBtNode,
			Value = _iconditionbtnode
		};
	}

	public IChildQuestBtNodeT AsIChildQuestBtNode()
	{
		return As<IChildQuestBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIChildQuestBtNode(IChildQuestBtNodeT _ichildquestbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IChildQuestBtNode,
			Value = _ichildquestbtnode
		};
	}

	public IActionBtNodeT AsIActionBtNode()
	{
		return As<IActionBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIActionBtNode(IActionBtNodeT _iactionbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IActionBtNode,
			Value = _iactionbtnode
		};
	}

	public IActionWithResultBtNodeT AsIActionWithResultBtNode()
	{
		return As<IActionWithResultBtNodeT>();
	}

	public static IBtNode_UnionUnion FromIActionWithResultBtNode(IActionWithResultBtNodeT _iactionwithresultbtnode)
	{
		return new IBtNode_UnionUnion
		{
			Type = IBtNode_Union.IActionWithResultBtNode,
			Value = _iactionwithresultbtnode
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBtNode_UnionUnion _o)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBtNode_Union.IBtNode => IBtNode.Pack(builder, _o.AsIBtNode()).Value, 
			IBtNode_Union.IStartBtNode => IStartBtNode.Pack(builder, _o.AsIStartBtNode()).Value, 
			IBtNode_Union.IQuestSucceedBtNode => IQuestSucceedBtNode.Pack(builder, _o.AsIQuestSucceedBtNode()).Value, 
			IBtNode_Union.IQuestFailedBtNode => IQuestFailedBtNode.Pack(builder, _o.AsIQuestFailedBtNode()).Value, 
			IBtNode_Union.IAlwaysTrueBtNode => IAlwaysTrueBtNode.Pack(builder, _o.AsIAlwaysTrueBtNode()).Value, 
			IBtNode_Union.IAlwaysFalseBtNode => IAlwaysFalseBtNode.Pack(builder, _o.AsIAlwaysFalseBtNode()).Value, 
			IBtNode_Union.IRepeaterBtNode => IRepeaterBtNode.Pack(builder, _o.AsIRepeaterBtNode()).Value, 
			IBtNode_Union.ILogicBtNode => ILogicBtNode.Pack(builder, _o.AsILogicBtNode()).Value, 
			IBtNode_Union.ISequenceBtNode => ISequenceBtNode.Pack(builder, _o.AsISequenceBtNode()).Value, 
			IBtNode_Union.ISelectBtNode => ISelectBtNode.Pack(builder, _o.AsISelectBtNode()).Value, 
			IBtNode_Union.IParallelSelectBtNode => IParallelSelectBtNode.Pack(builder, _o.AsIParallelSelectBtNode()).Value, 
			IBtNode_Union.IConditionSelectorBtNode => IConditionSelectorBtNode.Pack(builder, _o.AsIConditionSelectorBtNode()).Value, 
			IBtNode_Union.IConditionBtNode => IConditionBtNode.Pack(builder, _o.AsIConditionBtNode()).Value, 
			IBtNode_Union.IChildQuestBtNode => IChildQuestBtNode.Pack(builder, _o.AsIChildQuestBtNode()).Value, 
			IBtNode_Union.IActionBtNode => IActionBtNode.Pack(builder, _o.AsIActionBtNode()).Value, 
			IBtNode_Union.IActionWithResultBtNode => IActionWithResultBtNode.Pack(builder, _o.AsIActionWithResultBtNode()).Value, 
			_ => 0, 
		};
	}
}
