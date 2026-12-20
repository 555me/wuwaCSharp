using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ITwoDimensionOutlineItemNode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETwoDimensionOutlineNodeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETwoDimensionOutlineNodeType.Folder;
			}
			return (ETwoDimensionOutlineNodeType)__p.bb.Get(num + __p.bb_pos);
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

	public static ITwoDimensionOutlineItemNode GetRootAsITwoDimensionOutlineItemNode(ByteBuffer _bb)
	{
		return GetRootAsITwoDimensionOutlineItemNode(_bb, default);
	}

	public static ITwoDimensionOutlineItemNode GetRootAsITwoDimensionOutlineItemNode(ByteBuffer _bb, ITwoDimensionOutlineItemNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITwoDimensionOutlineItemNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
