using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRoadNetworkNavigationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoadNetworkNavigationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoadNetworkNavigationType.Traffic;
			}
			return (ERoadNetworkNavigationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRoadNetworkNavigationType GetRootAsIRoadNetworkNavigationType(ByteBuffer _bb)
	{
		return GetRootAsIRoadNetworkNavigationType(_bb, default);
	}

	public static IRoadNetworkNavigationType GetRootAsIRoadNetworkNavigationType(ByteBuffer _bb, IRoadNetworkNavigationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoadNetworkNavigationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
