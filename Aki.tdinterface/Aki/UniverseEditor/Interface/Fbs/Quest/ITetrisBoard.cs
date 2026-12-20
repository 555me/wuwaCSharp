using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITetrisBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GridsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IRequiredVector2? BoardSize
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IRequiredVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static ITetrisBoard GetRootAsITetrisBoard(ByteBuffer _bb)
	{
		return GetRootAsITetrisBoard(_bb, default);
	}

	public static ITetrisBoard GetRootAsITetrisBoard(ByteBuffer _bb, ITetrisBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITetrisBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITetrisSingleGrid? Grids(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ITetrisSingleGrid).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
