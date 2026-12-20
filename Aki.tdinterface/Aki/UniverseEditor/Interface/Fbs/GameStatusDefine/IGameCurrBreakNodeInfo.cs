using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IGameCurrBreakNodeInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ENodeBreakMoment BreakMoment
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ENodeBreakMoment.Null;
			}
			return (ENodeBreakMoment)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RefVarsLength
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

	public static IGameCurrBreakNodeInfo GetRootAsIGameCurrBreakNodeInfo(ByteBuffer _bb)
	{
		return GetRootAsIGameCurrBreakNodeInfo(_bb, default);
	}

	public static IGameCurrBreakNodeInfo GetRootAsIGameCurrBreakNodeInfo(ByteBuffer _bb, IGameCurrBreakNodeInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameCurrBreakNodeInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGameCurrBreakNodeInfo_RefVars? RefVars(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IGameCurrBreakNodeInfo_RefVars).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
