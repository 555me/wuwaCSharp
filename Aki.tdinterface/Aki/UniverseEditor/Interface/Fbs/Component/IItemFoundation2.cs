using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IItemFoundation2 : IFlatbufferObject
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

	public TItemFoundation ConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TItemFoundation.NONE;
			}
			return (TItemFoundation)__p.bb.Get(num + __p.bb_pos);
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

	public static IItemFoundation2 GetRootAsIItemFoundation2(ByteBuffer _bb)
	{
		return GetRootAsIItemFoundation2(_bb, default);
	}

	public static IItemFoundation2 GetRootAsIItemFoundation2(ByteBuffer _bb, IItemFoundation2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemFoundation2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Config<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBuildingBlockFoundation ConfigAsIBuildingBlockFoundation()
	{
		return this.Config<IBuildingBlockFoundation>().Value;
	}

	public ICategoryMatchingFoundation ConfigAsICategoryMatchingFoundation()
	{
		return this.Config<ICategoryMatchingFoundation>().Value;
	}

	public IPulseDeviceFoundation ConfigAsIPulseDeviceFoundation()
	{
		return this.Config<IPulseDeviceFoundation>().Value;
	}

	public IRangeAdsorptionFoundation ConfigAsIRangeAdsorptionFoundation()
	{
		return this.Config<IRangeAdsorptionFoundation>().Value;
	}

	public IThrowAreaFoundation ConfigAsIThrowAreaFoundation()
	{
		return this.Config<IThrowAreaFoundation>().Value;
	}
}
