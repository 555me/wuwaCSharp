using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TLeafBtNodeUnion
{
	public TLeafBtNode Type { get; set; }

	public object Value { get; set; }

	public TLeafBtNodeUnion()
	{
		Type = TLeafBtNode.NONE;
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

	public static TLeafBtNodeUnion FromIActionBtNode(IActionBtNodeT _iactionbtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IActionBtNode,
			Value = _iactionbtnode
		};
	}

	public IActionWithResultBtNodeT AsIActionWithResultBtNode()
	{
		return As<IActionWithResultBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIActionWithResultBtNode(IActionWithResultBtNodeT _iactionwithresultbtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IActionWithResultBtNode,
			Value = _iactionwithresultbtnode
		};
	}

	public IChildQuestBtNodeT AsIChildQuestBtNode()
	{
		return As<IChildQuestBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIChildQuestBtNode(IChildQuestBtNodeT _ichildquestbtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IChildQuestBtNode,
			Value = _ichildquestbtnode
		};
	}

	public IConditionBtNodeT AsIConditionBtNode()
	{
		return As<IConditionBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIConditionBtNode(IConditionBtNodeT _iconditionbtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IConditionBtNode,
			Value = _iconditionbtnode
		};
	}

	public IQuestFailedBtNodeT AsIQuestFailedBtNode()
	{
		return As<IQuestFailedBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIQuestFailedBtNode(IQuestFailedBtNodeT _iquestfailedbtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IQuestFailedBtNode,
			Value = _iquestfailedbtnode
		};
	}

	public IQuestSucceedBtNodeT AsIQuestSucceedBtNode()
	{
		return As<IQuestSucceedBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIQuestSucceedBtNode(IQuestSucceedBtNodeT _iquestsucceedbtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IQuestSucceedBtNode,
			Value = _iquestsucceedbtnode
		};
	}

	public IStartBtNodeT AsIStartBtNode()
	{
		return As<IStartBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIStartBtNode(IStartBtNodeT _istartbtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IStartBtNode,
			Value = _istartbtnode
		};
	}

	public IAlwaysTrueBtNodeT AsIAlwaysTrueBtNode()
	{
		return As<IAlwaysTrueBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIAlwaysTrueBtNode(IAlwaysTrueBtNodeT _ialwaystruebtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IAlwaysTrueBtNode,
			Value = _ialwaystruebtnode
		};
	}

	public IAlwaysFalseBtNodeT AsIAlwaysFalseBtNode()
	{
		return As<IAlwaysFalseBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIAlwaysFalseBtNode(IAlwaysFalseBtNodeT _ialwaysfalsebtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IAlwaysFalseBtNode,
			Value = _ialwaysfalsebtnode
		};
	}

	public IRepeaterBtNodeT AsIRepeaterBtNode()
	{
		return As<IRepeaterBtNodeT>();
	}

	public static TLeafBtNodeUnion FromIRepeaterBtNode(IRepeaterBtNodeT _irepeaterbtnode)
	{
		return new TLeafBtNodeUnion
		{
			Type = TLeafBtNode.IRepeaterBtNode,
			Value = _irepeaterbtnode
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLeafBtNodeUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLeafBtNode.IActionBtNode => IActionBtNode.Pack(builder, _o.AsIActionBtNode()).Value, 
			TLeafBtNode.IActionWithResultBtNode => IActionWithResultBtNode.Pack(builder, _o.AsIActionWithResultBtNode()).Value, 
			TLeafBtNode.IChildQuestBtNode => IChildQuestBtNode.Pack(builder, _o.AsIChildQuestBtNode()).Value, 
			TLeafBtNode.IConditionBtNode => IConditionBtNode.Pack(builder, _o.AsIConditionBtNode()).Value, 
			TLeafBtNode.IQuestFailedBtNode => IQuestFailedBtNode.Pack(builder, _o.AsIQuestFailedBtNode()).Value, 
			TLeafBtNode.IQuestSucceedBtNode => IQuestSucceedBtNode.Pack(builder, _o.AsIQuestSucceedBtNode()).Value, 
			TLeafBtNode.IStartBtNode => IStartBtNode.Pack(builder, _o.AsIStartBtNode()).Value, 
			TLeafBtNode.IAlwaysTrueBtNode => IAlwaysTrueBtNode.Pack(builder, _o.AsIAlwaysTrueBtNode()).Value, 
			TLeafBtNode.IAlwaysFalseBtNode => IAlwaysFalseBtNode.Pack(builder, _o.AsIAlwaysFalseBtNode()).Value, 
			TLeafBtNode.IRepeaterBtNode => IRepeaterBtNode.Pack(builder, _o.AsIRepeaterBtNode()).Value, 
			_ => 0, 
		};
	}
}
