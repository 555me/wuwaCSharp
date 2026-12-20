using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableNearbyTracking : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsEnable
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TControlTrackingType ControlTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TControlTrackingType.NONE;
			}
			return (TControlTrackingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEnableNearbyTracking GetRootAsIEnableNearbyTracking(ByteBuffer _bb)
	{
		return GetRootAsIEnableNearbyTracking(_bb, default);
	}

	public static IEnableNearbyTracking GetRootAsIEnableNearbyTracking(ByteBuffer _bb, IEnableNearbyTracking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableNearbyTracking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ControlType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IControlTrackingOther ControlTypeAsIControlTrackingOther()
	{
		return this.ControlType<IControlTrackingOther>().Value;
	}

	public IControlTrackingSelf ControlTypeAsIControlTrackingSelf()
	{
		return this.ControlType<IControlTrackingSelf>().Value;
	}
}
