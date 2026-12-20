using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INearbyTrackingComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public bool IsEnable
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsEnableWhileUnlock
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsEnbaleWhileHoming
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TNearbyTracking TrackingTypeType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TNearbyTracking.NONE;
			}
			return (TNearbyTracking)__p.bb.Get(num + __p.bb_pos);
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

	public static INearbyTrackingComponent GetRootAsINearbyTrackingComponent(ByteBuffer _bb)
	{
		return GetRootAsINearbyTrackingComponent(_bb, default);
	}

	public static INearbyTrackingComponent GetRootAsINearbyTrackingComponent(ByteBuffer _bb, INearbyTrackingComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INearbyTrackingComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TrackingType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAudioPointNearbyTracking TrackingTypeAsIAudioPointNearbyTracking()
	{
		return this.TrackingType<IAudioPointNearbyTracking>().Value;
	}

	public ICompassTracking TrackingTypeAsICompassTracking()
	{
		return this.TrackingType<ICompassTracking>().Value;
	}

	public IIconNearbyTracking TrackingTypeAsIIconNearbyTracking()
	{
		return this.TrackingType<IIconNearbyTracking>().Value;
	}

	public IMainlineGuideNearbyTracking TrackingTypeAsIMainlineGuideNearbyTracking()
	{
		return this.TrackingType<IMainlineGuideNearbyTracking>().Value;
	}

	public IStealthNearbyTracking TrackingTypeAsIStealthNearbyTracking()
	{
		return this.TrackingType<IStealthNearbyTracking>().Value;
	}
}
