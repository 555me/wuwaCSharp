using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TOneChildBtNodeUnion
{
	public TOneChildBtNode Type { get; set; }

	public object Value { get; set; }

	public TOneChildBtNodeUnion()
	{
		Type = TOneChildBtNode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAlwaysFalseBtNodeT AsIAlwaysFalseBtNode()
	{
		return As<IAlwaysFalseBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIAlwaysFalseBtNode(IAlwaysFalseBtNodeT _ialwaysfalsebtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IAlwaysFalseBtNode,
			Value = _ialwaysfalsebtnode
		};
	}

	public IAlwaysTrueBtNodeT AsIAlwaysTrueBtNode()
	{
		return As<IAlwaysTrueBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIAlwaysTrueBtNode(IAlwaysTrueBtNodeT _ialwaystruebtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IAlwaysTrueBtNode,
			Value = _ialwaystruebtnode
		};
	}

	public IRepeaterBtNodeT AsIRepeaterBtNode()
	{
		return As<IRepeaterBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIRepeaterBtNode(IRepeaterBtNodeT _irepeaterbtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IRepeaterBtNode,
			Value = _irepeaterbtnode
		};
	}

	public IStartBtNodeT AsIStartBtNode()
	{
		return As<IStartBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIStartBtNode(IStartBtNodeT _istartbtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IStartBtNode,
			Value = _istartbtnode
		};
	}

	public IQuestSucceedBtNodeT AsIQuestSucceedBtNode()
	{
		return As<IQuestSucceedBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIQuestSucceedBtNode(IQuestSucceedBtNodeT _iquestsucceedbtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IQuestSucceedBtNode,
			Value = _iquestsucceedbtnode
		};
	}

	public IQuestFailedBtNodeT AsIQuestFailedBtNode()
	{
		return As<IQuestFailedBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIQuestFailedBtNode(IQuestFailedBtNodeT _iquestfailedbtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IQuestFailedBtNode,
			Value = _iquestfailedbtnode
		};
	}

	public IConditionBtNodeT AsIConditionBtNode()
	{
		return As<IConditionBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIConditionBtNode(IConditionBtNodeT _iconditionbtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IConditionBtNode,
			Value = _iconditionbtnode
		};
	}

	public IChildQuestBtNodeT AsIChildQuestBtNode()
	{
		return As<IChildQuestBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIChildQuestBtNode(IChildQuestBtNodeT _ichildquestbtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IChildQuestBtNode,
			Value = _ichildquestbtnode
		};
	}

	public IActionBtNodeT AsIActionBtNode()
	{
		return As<IActionBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIActionBtNode(IActionBtNodeT _iactionbtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IActionBtNode,
			Value = _iactionbtnode
		};
	}

	public IActionWithResultBtNodeT AsIActionWithResultBtNode()
	{
		return As<IActionWithResultBtNodeT>();
	}

	public static TOneChildBtNodeUnion FromIActionWithResultBtNode(IActionWithResultBtNodeT _iactionwithresultbtnode)
	{
		return new TOneChildBtNodeUnion
		{
			Type = TOneChildBtNode.IActionWithResultBtNode,
			Value = _iactionwithresultbtnode
		};
	}

	public static int Pack(FlatBufferBuilder builder, TOneChildBtNodeUnion _o)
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
			TOneChildBtNode.IAlwaysFalseBtNode => IAlwaysFalseBtNode.Pack(builder, _o.AsIAlwaysFalseBtNode()).Value, 
			TOneChildBtNode.IAlwaysTrueBtNode => IAlwaysTrueBtNode.Pack(builder, _o.AsIAlwaysTrueBtNode()).Value, 
			TOneChildBtNode.IRepeaterBtNode => IRepeaterBtNode.Pack(builder, _o.AsIRepeaterBtNode()).Value, 
			TOneChildBtNode.IStartBtNode => IStartBtNode.Pack(builder, _o.AsIStartBtNode()).Value, 
			TOneChildBtNode.IQuestSucceedBtNode => IQuestSucceedBtNode.Pack(builder, _o.AsIQuestSucceedBtNode()).Value, 
			TOneChildBtNode.IQuestFailedBtNode => IQuestFailedBtNode.Pack(builder, _o.AsIQuestFailedBtNode()).Value, 
			TOneChildBtNode.IConditionBtNode => IConditionBtNode.Pack(builder, _o.AsIConditionBtNode()).Value, 
			TOneChildBtNode.IChildQuestBtNode => IChildQuestBtNode.Pack(builder, _o.AsIChildQuestBtNode()).Value, 
			TOneChildBtNode.IActionBtNode => IActionBtNode.Pack(builder, _o.AsIActionBtNode()).Value, 
			TOneChildBtNode.IActionWithResultBtNode => IActionWithResultBtNode.Pack(builder, _o.AsIActionWithResultBtNode()).Value, 
			_ => 0, 
		};
	}
}
