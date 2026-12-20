using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRewardRefreshConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TRefreshCondition RefreshConditionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TRefreshCondition.NONE;
			}
			return (TRefreshCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRefreshRule RefreshTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRefreshRule.NONE;
			}
			return (TRefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxCount
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IRewardRefreshConfig GetRootAsIRewardRefreshConfig(ByteBuffer _bb)
	{
		return GetRootAsIRewardRefreshConfig(_bb, default);
	}

	public static IRewardRefreshConfig GetRootAsIRewardRefreshConfig(ByteBuffer _bb, IRewardRefreshConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRewardRefreshConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RefreshCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRefreshOnDeath RefreshConditionAsIRefreshOnDeath()
	{
		return this.RefreshCondition<IRefreshOnDeath>().Value;
	}

	public IRefreshOnHostInteract RefreshConditionAsIRefreshOnHostInteract()
	{
		return this.RefreshCondition<IRefreshOnHostInteract>().Value;
	}

	public TTable? RefreshType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICdRefreshRule RefreshTypeAsICdRefreshRule()
	{
		return this.RefreshType<ICdRefreshRule>().Value;
	}

	public IFixedDateTimeRefreshRule RefreshTypeAsIFixedDateTimeRefreshRule()
	{
		return this.RefreshType<IFixedDateTimeRefreshRule>().Value;
	}

	public IRandomNpcRule RefreshTypeAsIRandomNpcRule()
	{
		return this.RefreshType<IRandomNpcRule>().Value;
	}
}
