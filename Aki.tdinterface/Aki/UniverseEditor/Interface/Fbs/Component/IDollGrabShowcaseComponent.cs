using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDollGrabShowcaseComponent : IFlatbufferObject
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

	public EDollGrabShowcaseBelongType BelongType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDollGrabShowcaseBelongType.LandOfXuanfang;
			}
			return (EDollGrabShowcaseBelongType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BindInfiniteModeDollGrabEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IDollGrabShowcaseDollCameraConfig? CameraConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IDollGrabShowcaseDollCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DeliveryRewardsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDollGrabShowcaseComponent GetRootAsIDollGrabShowcaseComponent(ByteBuffer _bb)
	{
		return GetRootAsIDollGrabShowcaseComponent(_bb, default);
	}

	public static IDollGrabShowcaseComponent GetRootAsIDollGrabShowcaseComponent(ByteBuffer _bb, IDollGrabShowcaseComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDollGrabShowcaseComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IShowcaseDeliveryReward? DeliveryRewards(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IShowcaseDeliveryReward).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
