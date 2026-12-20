using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRewardComponent : IFlatbufferObject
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

	public int RewardId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ERewardType RewardType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERewardType.Nearby;
			}
			return (ERewardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDropEvent DropOnEvent
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EDropEvent.All;
			}
			return (EDropEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IRewardRefreshConfig? RefreshConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IRewardRefreshConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int RewardIdListLength
	{
		get
		{
			int num = __p.__offset(14);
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
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRewardComponent GetRootAsIRewardComponent(ByteBuffer _bb)
	{
		return GetRootAsIRewardComponent(_bb, default);
	}

	public static IRewardComponent GetRootAsIRewardComponent(ByteBuffer _bb, IRewardComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRewardComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RewardIdList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
