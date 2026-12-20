using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IElementalEffectComponent : IFlatbufferObject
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

	public TElementalMatchConfig MatchConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TElementalMatchConfig.NONE;
			}
			return (TElementalMatchConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TElementalRange RangeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TElementalRange.NONE;
			}
			return (TElementalRange)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OnActiveEffectActionsLength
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

	public int OnLoseEffectActionsLength
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IElementalEffectComponent GetRootAsIElementalEffectComponent(ByteBuffer _bb)
	{
		return GetRootAsIElementalEffectComponent(_bb, default);
	}

	public static IElementalEffectComponent GetRootAsIElementalEffectComponent(ByteBuffer _bb, IElementalEffectComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalEffectComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MatchConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFireElementalMatch MatchConfigAsIFireElementalMatch()
	{
		return this.MatchConfig<IFireElementalMatch>().Value;
	}

	public IWaterElementalMatch MatchConfigAsIWaterElementalMatch()
	{
		return this.MatchConfig<IWaterElementalMatch>().Value;
	}

	public IWoodElementalMatch MatchConfigAsIWoodElementalMatch()
	{
		return this.MatchConfig<IWoodElementalMatch>().Value;
	}

	public TTable? Range<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBaseShapeElementalRange RangeAsIBaseShapeElementalRange()
	{
		return this.Range<IBaseShapeElementalRange>().Value;
	}

	public ITransportBoxElementalRange RangeAsITransportBoxElementalRange()
	{
		return this.Range<ITransportBoxElementalRange>().Value;
	}

	public IElementalMatchActions? OnActiveEffectActions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IElementalMatchActions).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IElementalMatchActions? OnLoseEffectActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IElementalMatchActions).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
