using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TManyChildrenBtNodeUnion
{
	public TManyChildrenBtNode Type { get; set; }

	public object Value { get; set; }

	public TManyChildrenBtNodeUnion()
	{
		Type = TManyChildrenBtNode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IParallelSelectBtNodeT AsIParallelSelectBtNode()
	{
		return As<IParallelSelectBtNodeT>();
	}

	public static TManyChildrenBtNodeUnion FromIParallelSelectBtNode(IParallelSelectBtNodeT _iparallelselectbtnode)
	{
		return new TManyChildrenBtNodeUnion
		{
			Type = TManyChildrenBtNode.IParallelSelectBtNode,
			Value = _iparallelselectbtnode
		};
	}

	public ISelectBtNodeT AsISelectBtNode()
	{
		return As<ISelectBtNodeT>();
	}

	public static TManyChildrenBtNodeUnion FromISelectBtNode(ISelectBtNodeT _iselectbtnode)
	{
		return new TManyChildrenBtNodeUnion
		{
			Type = TManyChildrenBtNode.ISelectBtNode,
			Value = _iselectbtnode
		};
	}

	public ISequenceBtNodeT AsISequenceBtNode()
	{
		return As<ISequenceBtNodeT>();
	}

	public static TManyChildrenBtNodeUnion FromISequenceBtNode(ISequenceBtNodeT _isequencebtnode)
	{
		return new TManyChildrenBtNodeUnion
		{
			Type = TManyChildrenBtNode.ISequenceBtNode,
			Value = _isequencebtnode
		};
	}

	public IConditionSelectorBtNodeT AsIConditionSelectorBtNode()
	{
		return As<IConditionSelectorBtNodeT>();
	}

	public static TManyChildrenBtNodeUnion FromIConditionSelectorBtNode(IConditionSelectorBtNodeT _iconditionselectorbtnode)
	{
		return new TManyChildrenBtNodeUnion
		{
			Type = TManyChildrenBtNode.IConditionSelectorBtNode,
			Value = _iconditionselectorbtnode
		};
	}

	public static int Pack(FlatBufferBuilder builder, TManyChildrenBtNodeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TManyChildrenBtNode.IParallelSelectBtNode => IParallelSelectBtNode.Pack(builder, _o.AsIParallelSelectBtNode()).Value, 
			TManyChildrenBtNode.ISelectBtNode => ISelectBtNode.Pack(builder, _o.AsISelectBtNode()).Value, 
			TManyChildrenBtNode.ISequenceBtNode => ISequenceBtNode.Pack(builder, _o.AsISequenceBtNode()).Value, 
			TManyChildrenBtNode.IConditionSelectorBtNode => IConditionSelectorBtNode.Pack(builder, _o.AsIConditionSelectorBtNode()).Value, 
			_ => 0, 
		};
	}
}
