using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicEntityRewardComponent : IFlatbufferObject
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

	public IDynamicTrafficReward? RewardType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicTrafficReward).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ClaimTypesLength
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

	public int RewardActionsLength
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDynamicEntityRewardComponent GetRootAsIDynamicEntityRewardComponent(ByteBuffer _bb)
	{
		return GetRootAsIDynamicEntityRewardComponent(_bb, default);
	}

	public static IDynamicEntityRewardComponent GetRootAsIDynamicEntityRewardComponent(ByteBuffer _bb, IDynamicEntityRewardComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicEntityRewardComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EClaimDynamicEntityRewardType ClaimTypes(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return EClaimDynamicEntityRewardType.Hook;
		}
		return (EClaimDynamicEntityRewardType)__p.bb.Get(__p.__vector(num) + j);
	}

	public IActionInfo? RewardActions(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
