using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshGroupComponent : IFlatbufferObject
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

	public int EntityIdsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TRefreshContent RefreshContentType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRefreshContent.NONE;
			}
			return (TRefreshContent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRefreshRule RefreshRuleType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TRefreshRule.NONE;
			}
			return (TRefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IStateChangeConfig? StateChangeConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IStateChangeConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRefreshGroupComponent GetRootAsIRefreshGroupComponent(ByteBuffer _bb)
	{
		return GetRootAsIRefreshGroupComponent(_bb, default);
	}

	public static IRefreshGroupComponent GetRootAsIRefreshGroupComponent(ByteBuffer _bb, IRefreshGroupComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshGroupComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public TTable? RefreshContent<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAllRefreshContent RefreshContentAsIAllRefreshContent()
	{
		return this.RefreshContent<IAllRefreshContent>().Value;
	}

	public IRandomEntityRefreshContent RefreshContentAsIRandomEntityRefreshContent()
	{
		return this.RefreshContent<IRandomEntityRefreshContent>().Value;
	}

	public TTable? RefreshRule<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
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
