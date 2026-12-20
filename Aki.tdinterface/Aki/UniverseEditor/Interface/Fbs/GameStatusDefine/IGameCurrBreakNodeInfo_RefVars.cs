using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IGameCurrBreakNodeInfo_RefVars : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Item1
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Item2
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

	public static IGameCurrBreakNodeInfo_RefVars GetRootAsIGameCurrBreakNodeInfo_RefVars(ByteBuffer _bb)
	{
		return GetRootAsIGameCurrBreakNodeInfo_RefVars(_bb, default);
	}

	public static IGameCurrBreakNodeInfo_RefVars GetRootAsIGameCurrBreakNodeInfo_RefVars(ByteBuffer _bb, IGameCurrBreakNodeInfo_RefVars obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGameCurrBreakNodeInfo_RefVars __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
