using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct INodeRefOccupationData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNodeRefTiming NodeRefTiming
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNodeRefTiming.Enter;
			}
			return (TNodeRefTiming)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRefType RefType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRefType.Release;
			}
			return (TRefType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRefSourceData RefSourceType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRefSourceData.NONE;
			}
			return (TRefSourceData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Occupation
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static INodeRefOccupationData GetRootAsINodeRefOccupationData(ByteBuffer _bb)
	{
		return GetRootAsINodeRefOccupationData(_bb, default);
	}

	public static INodeRefOccupationData GetRootAsINodeRefOccupationData(ByteBuffer _bb, INodeRefOccupationData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INodeRefOccupationData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RefSource<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAwakeEntityRefSource RefSourceAsIAwakeEntityRefSource()
	{
		return this.RefSource<IAwakeEntityRefSource>().Value;
	}

	public IDestroyEntityRefSource RefSourceAsIDestroyEntityRefSource()
	{
		return this.RefSource<IDestroyEntityRefSource>().Value;
	}

	public IManualOccupationRefSource RefSourceAsIManualOccupationRefSource()
	{
		return this.RefSource<IManualOccupationRefSource>().Value;
	}
}
