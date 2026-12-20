using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStartRoadNetworkNavigation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ISceneItemRoadNetworkNavigation? Target
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ISceneItemRoadNetworkNavigation).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISplineWayPoint? Start
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineWayPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISplineWayPoint? End
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineWayPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IStartRoadNetworkNavigation GetRootAsIStartRoadNetworkNavigation(ByteBuffer _bb)
	{
		return GetRootAsIStartRoadNetworkNavigation(_bb, default);
	}

	public static IStartRoadNetworkNavigation GetRootAsIStartRoadNetworkNavigation(ByteBuffer _bb, IStartRoadNetworkNavigation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStartRoadNetworkNavigation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
