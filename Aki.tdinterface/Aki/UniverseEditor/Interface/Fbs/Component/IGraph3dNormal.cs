using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGraph3dNormal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGraph3dType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGraph3dType.Normal;
			}
			return (EGraph3dType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int NodesLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EdgesLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IGraph3dNormal GetRootAsIGraph3dNormal(ByteBuffer _bb)
	{
		return GetRootAsIGraph3dNormal(_bb, default);
	}

	public static IGraph3dNormal GetRootAsIGraph3dNormal(ByteBuffer _bb, IGraph3dNormal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGraph3dNormal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGraph3dNodeBase? Nodes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IGraph3dNodeBase).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IGraph3dEdgeBase? Edges(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IGraph3dEdgeBase).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
