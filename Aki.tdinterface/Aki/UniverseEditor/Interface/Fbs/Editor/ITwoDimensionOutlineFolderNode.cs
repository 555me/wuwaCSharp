using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct ITwoDimensionOutlineFolderNode : IFlatbufferObject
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

	public string Id
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Name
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

	public int ChildrenTypeLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ChildrenLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool _Folded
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITwoDimensionOutlineFolderNode GetRootAsITwoDimensionOutlineFolderNode(ByteBuffer _bb)
	{
		return GetRootAsITwoDimensionOutlineFolderNode(_bb, default);
	}

	public static ITwoDimensionOutlineFolderNode GetRootAsITwoDimensionOutlineFolderNode(ByteBuffer _bb, ITwoDimensionOutlineFolderNode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITwoDimensionOutlineFolderNode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTwoDimensionOutlineNode ChildrenType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TTwoDimensionOutlineNode.NONE;
		}
		return (TTwoDimensionOutlineNode)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Children<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
