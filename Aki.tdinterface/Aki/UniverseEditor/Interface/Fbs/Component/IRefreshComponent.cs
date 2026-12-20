using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshComponent : IFlatbufferObject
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

	public TRefreshRule RefreshRuleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRefreshRule.NONE;
			}
			return (TRefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsDisableRefreshAfterDroppingReward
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

	public bool IsResetOnDungeonRestart
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static IRefreshComponent GetRootAsIRefreshComponent(ByteBuffer _bb)
	{
		return GetRootAsIRefreshComponent(_bb, default);
	}

	public static IRefreshComponent GetRootAsIRefreshComponent(ByteBuffer _bb, IRefreshComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RefreshRule<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICdRefreshRule RefreshRuleAsICdRefreshRule()
	{
		return this.RefreshRule<ICdRefreshRule>().Value;
	}

	public IFixedDateTimeRefreshRule RefreshRuleAsIFixedDateTimeRefreshRule()
	{
		return this.RefreshRule<IFixedDateTimeRefreshRule>().Value;
	}

	public IRandomNpcRule RefreshRuleAsIRandomNpcRule()
	{
		return this.RefreshRule<IRandomNpcRule>().Value;
	}
}
