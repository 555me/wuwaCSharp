using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IJigsawItem : IFlatbufferObject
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

	public TFillConfig FillCfgType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFillConfig.NONE;
			}
			return (TFillConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IJigsawItem GetRootAsIJigsawItem(ByteBuffer _bb)
	{
		return GetRootAsIJigsawItem(_bb, default);
	}

	public static IJigsawItem GetRootAsIJigsawItem(ByteBuffer _bb, IJigsawItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FillCfg<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDirectionFill FillCfgAsIDirectionFill()
	{
		return this.FillCfg<IDirectionFill>().Value;
	}

	public IFixedFill FillCfgAsIFixedFill()
	{
		return this.FillCfg<IFixedFill>().Value;
	}
}
