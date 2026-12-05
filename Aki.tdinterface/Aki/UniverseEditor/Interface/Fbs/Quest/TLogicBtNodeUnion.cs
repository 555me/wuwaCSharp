using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TLogicBtNodeUnion
{
	public TLogicBtNode Type { get; set; }

	public object Value { get; set; }

	public TLogicBtNodeUnion()
	{
		Type = TLogicBtNode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConditionSelectorBtNodeT AsIConditionSelectorBtNode()
	{
		return As<IConditionSelectorBtNodeT>();
	}

	public static TLogicBtNodeUnion FromIConditionSelectorBtNode(IConditionSelectorBtNodeT _iconditionselectorbtnode)
	{
		return new TLogicBtNodeUnion
		{
			Type = TLogicBtNode.IConditionSelectorBtNode,
			Value = _iconditionselectorbtnode
		};
	}

	public IParallelSelectBtNodeT AsIParallelSelectBtNode()
	{
		return As<IParallelSelectBtNodeT>();
	}

	public static TLogicBtNodeUnion FromIParallelSelectBtNode(IParallelSelectBtNodeT _iparallelselectbtnode)
	{
		return new TLogicBtNodeUnion
		{
			Type = TLogicBtNode.IParallelSelectBtNode,
			Value = _iparallelselectbtnode
		};
	}

	public ISelectBtNodeT AsISelectBtNode()
	{
		return As<ISelectBtNodeT>();
	}

	public static TLogicBtNodeUnion FromISelectBtNode(ISelectBtNodeT _iselectbtnode)
	{
		return new TLogicBtNodeUnion
		{
			Type = TLogicBtNode.ISelectBtNode,
			Value = _iselectbtnode
		};
	}

	public ISequenceBtNodeT AsISequenceBtNode()
	{
		return As<ISequenceBtNodeT>();
	}

	public static TLogicBtNodeUnion FromISequenceBtNode(ISequenceBtNodeT _isequencebtnode)
	{
		return new TLogicBtNodeUnion
		{
			Type = TLogicBtNode.ISequenceBtNode,
			Value = _isequencebtnode
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLogicBtNodeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLogicBtNode.IConditionSelectorBtNode => IConditionSelectorBtNode.Pack(builder, _o.AsIConditionSelectorBtNode()).Value, 
			TLogicBtNode.IParallelSelectBtNode => IParallelSelectBtNode.Pack(builder, _o.AsIParallelSelectBtNode()).Value, 
			TLogicBtNode.ISelectBtNode => ISelectBtNode.Pack(builder, _o.AsISelectBtNode()).Value, 
			TLogicBtNode.ISequenceBtNode => ISequenceBtNode.Pack(builder, _o.AsISequenceBtNode()).Value, 
			_ => 0, 
		};
	}
}
