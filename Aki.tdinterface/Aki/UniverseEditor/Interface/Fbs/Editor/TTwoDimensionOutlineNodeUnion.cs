using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class TTwoDimensionOutlineNodeUnion
{
	public TTwoDimensionOutlineNode Type { get; set; }

	public object Value { get; set; }

	public TTwoDimensionOutlineNodeUnion()
	{
		Type = TTwoDimensionOutlineNode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITwoDimensionOutlineFolderNodeT AsITwoDimensionOutlineFolderNode()
	{
		return As<ITwoDimensionOutlineFolderNodeT>();
	}

	public static TTwoDimensionOutlineNodeUnion FromITwoDimensionOutlineFolderNode(ITwoDimensionOutlineFolderNodeT _itwodimensionoutlinefoldernode)
	{
		return new TTwoDimensionOutlineNodeUnion
		{
			Type = TTwoDimensionOutlineNode.ITwoDimensionOutlineFolderNode,
			Value = _itwodimensionoutlinefoldernode
		};
	}

	public ITwoDimensionOutlineItemNodeT AsITwoDimensionOutlineItemNode()
	{
		return As<ITwoDimensionOutlineItemNodeT>();
	}

	public static TTwoDimensionOutlineNodeUnion FromITwoDimensionOutlineItemNode(ITwoDimensionOutlineItemNodeT _itwodimensionoutlineitemnode)
	{
		return new TTwoDimensionOutlineNodeUnion
		{
			Type = TTwoDimensionOutlineNode.ITwoDimensionOutlineItemNode,
			Value = _itwodimensionoutlineitemnode
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTwoDimensionOutlineNodeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTwoDimensionOutlineNode.ITwoDimensionOutlineFolderNode => ITwoDimensionOutlineFolderNode.Pack(builder, _o.AsITwoDimensionOutlineFolderNode()).Value, 
			TTwoDimensionOutlineNode.ITwoDimensionOutlineItemNode => ITwoDimensionOutlineItemNode.Pack(builder, _o.AsITwoDimensionOutlineItemNode()).Value, 
			_ => 0, 
		};
	}
}
