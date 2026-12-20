using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IFavoriteFlowNodeInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string HighLightPath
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

	public IFlowStateIndex? FlowStateIndex
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowStateIndex).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string Desc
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

	public static IFavoriteFlowNodeInfo GetRootAsIFavoriteFlowNodeInfo(ByteBuffer _bb)
	{
		return GetRootAsIFavoriteFlowNodeInfo(_bb, default);
	}

	public static IFavoriteFlowNodeInfo GetRootAsIFavoriteFlowNodeInfo(ByteBuffer _bb, IFavoriteFlowNodeInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFavoriteFlowNodeInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
